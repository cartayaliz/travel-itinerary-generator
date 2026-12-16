using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Validacion;
using Turist.Services.Services;
using Microsoft.Extensions.Caching.Distributed;
using Xunit;
using Turist.Services.Exceptions;
using StackExchange.Redis;

namespace Turist.Tests.Services;

public class ValidacionServiceTests
{
    private static Validacion CrearValidacion(
        int id = 1,
        EstadoValidacion estado = EstadoValidacion.Aprobado,
        int itinerarioId = 1,
        int jefeId = 2,
        DateTime? fecha = null) =>
        new()
        {
            ValidacionID = id,
            Estado = estado,
            FechaValidacion = fecha ?? new DateTime(2026, 1, 10),
            Observaciones = "Observación original",
            ItinerarioID = itinerarioId,
            JefeID = jefeId
        };

    private static (
        IValidacionRepository validaciones,
        IItinerarioValidacionRepository itinerarioValidaciones,
        ValidacionService service)
        CrearServicio()
    {
        var (validaciones, itinerarioValidaciones, service, _) =
            CrearServicioConCache();

        return (validaciones, itinerarioValidaciones, service);
    }

    private static (
        IValidacionRepository validaciones,
        IItinerarioValidacionRepository itinerarioValidaciones,
        ValidacionService service,
        IDistributedCache cache)
        CrearServicioConCache()
    {
        var validaciones = Substitute.For<IValidacionRepository>();
        var itinerarios = Substitute.For<IItinerarioRepository>();
        var itinerarioValidaciones = Substitute.For<IItinerarioValidacionRepository>();
        var cache = Substitute.For<IDistributedCache>();

        var service = new ValidacionService(
            validaciones,
            itinerarios,
            itinerarioValidaciones,
            cache
        );

        return (validaciones, itinerarioValidaciones, service, cache);
    }

    private static void ConfigurarUsuarioJefe(
        IValidacionRepository repository,
        int jefeId,
        string userName)
    {
        repository.ObtenerUserNameJefeAsync(jefeId)
            .Returns(Task.FromResult<string?>(userName));
    }

    private static async Task VerificarInvalidacionRF03(
        IDistributedCache cache,
        int jefeId,
        string userName)
    {
        await cache.Received(1).RemoveAsync(
            $"reportes:validados:{jefeId}",
            Arg.Any<CancellationToken>());

        await cache.Received(1).RemoveAsync(
            $"reportes:validados-usuario:{userName.Trim().ToLowerInvariant()}",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetAllAsync_ConValidaciones_DevuelveTodosLosDtos()
    {
        var (validaciones, _, service) = CrearServicio();

        validaciones.GetAllAsync().Returns(Task.FromResult<IEnumerable<Validacion>>(
        [
            CrearValidacion(1, EstadoValidacion.Aprobado),
            CrearValidacion(2, EstadoValidacion.Rechazado, itinerarioId: 2)
        ]));

        var resultado = (await service.GetAllAsync()).ToList();

        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, v => v.ValidacionID == 1 && v.Estado == EstadoValidacion.Aprobado);
        Assert.Contains(resultado, v => v.ValidacionID == 2 && v.ItinerarioID == 2);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDtoMapeado()
    {
        var (validaciones, _, service) = CrearServicio();

        validaciones.GetByIdAsync(3).Returns(Task.FromResult<Validacion?>(
            CrearValidacion(3, EstadoValidacion.RequiereAjustes, 4, 5)));

        var resultado = await service.GetByIdAsync(3);

        Assert.Equal(3, resultado.ValidacionID);
        Assert.Equal(EstadoValidacion.RequiereAjustes, resultado.Estado);
        Assert.Equal(4, resultado.ItinerarioID);
        Assert.Equal(5, resultado.JefeID);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        var (_, _, service) = CrearServicio();

        var accion = () => service.GetByIdAsync(99);

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Validación no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaLaValidacion()
    {
        var (validaciones, _, service) = CrearServicio();
        var fecha = new DateTime(2026, 2, 1, 9, 0, 0, DateTimeKind.Utc);

        await service.CreateAsync(new ValidacionCreateDto(
            EstadoValidacion.Aprobado, fecha, "Todo correcto", 4, 2));

        await validaciones.Received(1).AddAsync(Arg.Is<Validacion>(v =>
            v.Estado == EstadoValidacion.Aprobado &&
            v.FechaValidacion == fecha &&
            v.Observaciones == "Todo correcto" &&
            v.ItinerarioID == 4 &&
            v.JefeID == 2));
    }

    [Fact]
    public async Task CreateAsync_ConDatosValidos_InvalidaRF03DelJefe()
    {
        var (validaciones, _, service, cache) = CrearServicioConCache();

        ConfigurarUsuarioJefe(validaciones, 2, "Jefe.Dos");

        await service.CreateAsync(new ValidacionCreateDto(
            EstadoValidacion.Aprobado,
            DateTime.UtcNow,
            "Todo correcto",
            4,
            2));

        await VerificarInvalidacionRF03(cache, 2, "Jefe.Dos");
    }

    [Fact]
    public async Task CreateAsync_CuandoRedisFalla_NoInterrumpeLaCreacion()
    {
        var (validaciones, _, service, cache) = CrearServicioConCache();

        ConfigurarUsuarioJefe(validaciones, 2, "jefe2");

        cache.RemoveAsync(
                "reportes:validados:2",
                Arg.Any<CancellationToken>())
            .Returns(Task.FromException(
                new RedisException("Redis no disponible")));

        var accion = () => service.CreateAsync(new ValidacionCreateDto(
            EstadoValidacion.Aprobado,
            DateTime.UtcNow,
            "Todo correcto",
            4,
            2));

        await accion();

        await validaciones.Received(1).AddAsync(
            Arg.Is<Validacion>(v => v.JefeID == 2));
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaTodosLosCampos()
    {
        var (validaciones, _, service) = CrearServicio();
        var existente = CrearValidacion(1);

        validaciones.GetByIdAsync(1).Returns(Task.FromResult<Validacion?>(existente));

        var fecha = new DateTime(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);

        await service.UpdateAsync(1, new ValidacionCreateDto(
            EstadoValidacion.Rechazado, fecha, "Falta detalle", 8, 3));

        Assert.Equal(EstadoValidacion.Rechazado, existente.Estado);
        Assert.Equal(fecha, existente.FechaValidacion);
        Assert.Equal("Falta detalle", existente.Observaciones);
        Assert.Equal(8, existente.ItinerarioID);
        Assert.Equal(3, existente.JefeID);

        await validaciones.Received(1).UpdateAsync(existente);
    }

    [Fact]
    public async Task UpdateAsync_CuandoCambiaElJefe_InvalidaAlJefeAnteriorYAlNuevo()
    {
        var (validaciones, _, service, cache) = CrearServicioConCache();

        var existente = CrearValidacion(1, jefeId: 2);

        validaciones.GetByIdAsync(1).Returns(Task.FromResult<Validacion?>(existente));

        ConfigurarUsuarioJefe(validaciones, 2, "Jefe.Anterior");
        ConfigurarUsuarioJefe(validaciones, 3, "Jefe.Nuevo");

        await service.UpdateAsync(1, new ValidacionCreateDto(
            EstadoValidacion.Rechazado,
            DateTime.UtcNow,
            "Nueva observación",
            8,
            3));

        Assert.Equal(3, existente.JefeID);

        await VerificarInvalidacionRF03(cache, 2, "Jefe.Anterior");
        await VerificarInvalidacionRF03(cache, 3, "Jefe.Nuevo");
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoCambiaElJefe_InvalidaSoloAlJefeExistente()
    {
        var (validaciones, _, service, cache) = CrearServicioConCache();

        var existente = CrearValidacion(1, jefeId: 2);

        validaciones.GetByIdAsync(1).Returns(Task.FromResult<Validacion?>(existente));

        ConfigurarUsuarioJefe(validaciones, 2, "Jefe.Dos");

        await service.UpdateAsync(1, new ValidacionCreateDto(
            EstadoValidacion.Rechazado,
            DateTime.UtcNow,
            "Nueva observación",
            8,
            2));

        await VerificarInvalidacionRF03(cache, 2, "Jefe.Dos");

        await cache.DidNotReceive().RemoveAsync(
            "reportes:validados:3",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcion()
    {
        var (_, _, service) = CrearServicio();

        var accion = () => service.UpdateAsync(99, new ValidacionCreateDto(
            EstadoValidacion.Aprobado, DateTime.UtcNow, "", 1, 1));

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Validación no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaLaValidacion()
    {
        var (validaciones, _, service) = CrearServicio();

        var existente = CrearValidacion(1);

        validaciones.GetByIdAsync(1).Returns(Task.FromResult<Validacion?>(existente));

        await service.DeleteAsync(1);

        await validaciones.Received(1).DeleteAsync(existente);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_InvalidaRF03DelJefe()
    {
        var (validaciones, _, service, cache) = CrearServicioConCache();

        var existente = CrearValidacion(1, jefeId: 2);

        validaciones.GetByIdAsync(1).Returns(Task.FromResult<Validacion?>(existente));

        ConfigurarUsuarioJefe(validaciones, 2, "Jefe.Dos");

        await service.DeleteAsync(1);

        await validaciones.Received(1).DeleteAsync(existente);

        await VerificarInvalidacionRF03(cache, 2, "Jefe.Dos");
    }

    [Fact]
    public async Task DeleteAsync_CuandoRedisFalla_NoInterrumpeLaEliminacion()
    {
        var (validaciones, _, service, cache) = CrearServicioConCache();

        var existente = CrearValidacion(1, jefeId: 2);

        validaciones.GetByIdAsync(1).Returns(Task.FromResult<Validacion?>(existente));

        cache.RemoveAsync(
                "reportes:validados:2",
                Arg.Any<CancellationToken>())
            .Returns(Task.FromException(
                new RedisException("Redis no disponible")));

        ConfigurarUsuarioJefe(validaciones, 2, "jefe2");

        await service.DeleteAsync(1);

        await validaciones.Received(1).DeleteAsync(existente);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        var (_, _, service) = CrearServicio();

        var accion = () => service.DeleteAsync(99);

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Validación no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task ValidacionJefeDeOperaciones_CuandoNoExisteElItinerario_LanzaExcepcion()
    {
        var (_, itinerarioValidaciones, service) = CrearServicio();

        itinerarioValidaciones.GetByIdWithValidacionesAsync(5)
            .Returns(Task.FromResult<Itinerario?>(null));

        var accion = () => service.ValidacionJefeDeOperaciones(2,
            new ValidacionItinerarioDto(
                EstadoValidacion.Aprobado, DateTime.UtcNow, "OK", 5));

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("El itinerario especificado no existe.", excepcion.Message);
    }

    [Fact]
    public async Task ValidacionJefeDeOperaciones_CuandoLaUltimaEstaAprobada_LanzaExcepcion()
    {
        var (_, itinerarioValidaciones, service) = CrearServicio();

        itinerarioValidaciones.GetByIdWithValidacionesAsync(5)
            .Returns(Task.FromResult<Itinerario?>(
                new Itinerario
                {
                    ItinerarioID = 5,
                    Validaciones =
                    [
                        CrearValidacion(1, EstadoValidacion.RequiereAjustes, 5, 2, new DateTime(2026, 1, 1)),
                        CrearValidacion(2, EstadoValidacion.Aprobado, 5, 2, new DateTime(2026, 1, 10))
                    ]
                }));

        var accion = () => service.ValidacionJefeDeOperaciones(2,
            new ValidacionItinerarioDto(
                EstadoValidacion.Rechazado, DateTime.UtcNow, "Cambio", 5));

        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);

        Assert.Equal(
            "El itinerario ya se encuentra en estado 'Aprobado' y no puede ser modificado.",
            excepcion.Message);
    }

    [Fact]
    public async Task ValidacionJefeDeOperaciones_CuandoLaUltimaEstaRechazada_LanzaExcepcion()
    {
        var (_, itinerarioValidaciones, service) = CrearServicio();

        itinerarioValidaciones.GetByIdWithValidacionesAsync(5)
            .Returns(Task.FromResult<Itinerario?>(
                new Itinerario
                {
                    ItinerarioID = 5,
                    Validaciones = [CrearValidacion(1, EstadoValidacion.Rechazado, 5)]
                }));

        var accion = () => service.ValidacionJefeDeOperaciones(2,
            new ValidacionItinerarioDto(
                EstadoValidacion.Aprobado, DateTime.UtcNow, "OK", 5));

        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);

        Assert.Equal(
            "El itinerario ya se encuentra en estado 'Rechazado' y no puede ser modificado.",
            excepcion.Message);
    }

    [Fact]
    public async Task ValidacionJefeDeOperaciones_CuandoLaUltimaRequiereAjustes_AgregaLaValidacion()
    {
        var (validaciones, itinerarioValidaciones, service) = CrearServicio();

        itinerarioValidaciones.GetByIdWithValidacionesAsync(5)
            .Returns(Task.FromResult<Itinerario?>(
                new Itinerario
                {
                    ItinerarioID = 5,
                    Validaciones = [CrearValidacion(1, EstadoValidacion.RequiereAjustes, 5)]
                }));

        var antes = DateTime.UtcNow;

        await service.ValidacionJefeDeOperaciones(2,
            new ValidacionItinerarioDto(
                EstadoValidacion.Aprobado, DateTime.UtcNow, "Corregido", 5));

        await validaciones.Received(1).AddAsync(Arg.Is<Validacion>(v =>
            v.Estado == EstadoValidacion.Aprobado &&
            v.Observaciones == "Corregido" &&
            v.ItinerarioID == 5 &&
            v.JefeID == 2 &&
            v.FechaValidacion >= antes && v.FechaValidacion <= DateTime.UtcNow));
    }

    [Fact]
    public async Task ValidacionJefeDeOperaciones_SinValidacionesPrevias_AgregaLaValidacion()
    {
        var (validaciones, itinerarioValidaciones, service) = CrearServicio();

        itinerarioValidaciones.GetByIdWithValidacionesAsync(5)
            .Returns(Task.FromResult<Itinerario?>(
                new Itinerario { ItinerarioID = 5 }));

        await service.ValidacionJefeDeOperaciones(9,
            new ValidacionItinerarioDto(
                EstadoValidacion.RequiereAjustes, DateTime.UtcNow, "Revisar", 5));

        await validaciones.Received(1).AddAsync(Arg.Is<Validacion>(v =>
            v.Estado == EstadoValidacion.RequiereAjustes &&
            v.ItinerarioID == 5 &&
            v.JefeID == 9));
    }

    [Theory]
    [InlineData(EstadoValidacion.Aprobado)]
    [InlineData(EstadoValidacion.Rechazado)]
    [InlineData(EstadoValidacion.RequiereAjustes)]
    public async Task ValidacionJefeDeOperaciones_ConCualquierEstado_InvalidaRF03(
        EstadoValidacion estado)
    {
        var (validaciones, itinerarioValidaciones, service, cache) =
            CrearServicioConCache();

        ConfigurarUsuarioJefe(validaciones, 2, "Jefe.Dos");

        itinerarioValidaciones.GetByIdWithValidacionesAsync(5)
            .Returns(Task.FromResult<Itinerario?>(
                new Itinerario { ItinerarioID = 5 }));

        await service.ValidacionJefeDeOperaciones(2,
            new ValidacionItinerarioDto(
                estado, DateTime.UtcNow, "Observación", 5));

        await VerificarInvalidacionRF03(cache, 2, "Jefe.Dos");
    }

    [Fact]
    public async Task ValidacionJefeDeOperaciones_CuandoRedisFalla_NoInterrumpeLaValidacion()
    {
        var (validaciones, itinerarioValidaciones, service, cache) =
            CrearServicioConCache();

        ConfigurarUsuarioJefe(validaciones, 2, "jefe2");

        itinerarioValidaciones.GetByIdWithValidacionesAsync(5)
            .Returns(Task.FromResult<Itinerario?>(
                new Itinerario { ItinerarioID = 5 }));

        cache.RemoveAsync(
                "reportes:validados:2",
                Arg.Any<CancellationToken>())
            .Returns(Task.FromException(
                new RedisException("Redis no disponible")));

        await service.ValidacionJefeDeOperaciones(2,
            new ValidacionItinerarioDto(
                EstadoValidacion.Rechazado, DateTime.UtcNow, "Revisado", 5));

        await validaciones.Received(1).AddAsync(
            Arg.Is<Validacion>(v =>
                v.ItinerarioID == 5 &&
                v.JefeID == 2 &&
                v.Estado == EstadoValidacion.Rechazado));
    }

    [Fact]
    public async Task ValidacionJefeDeOperaciones_CuandoElItinerarioFueEditadoPorElGuia_LimpiaLaMarca()
    {
        var validaciones = Substitute.For<IValidacionRepository>();
        var itinerarios = Substitute.For<IItinerarioRepository>();
        var itinerarioValidaciones = Substitute.For<IItinerarioValidacionRepository>();
        var cache = Substitute.For<IDistributedCache>();

        var service = new ValidacionService(
            validaciones,
            itinerarios,
            itinerarioValidaciones,
            cache
        );

        var itinerario = new Itinerario
        {
            ItinerarioID = 5,
            FueEditadoPorGuia = true,
            Validaciones = []
        };

        itinerarioValidaciones.GetByIdWithValidacionesAsync(5)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        await service.ValidacionJefeDeOperaciones(2,
            new ValidacionItinerarioDto(
                EstadoValidacion.Aprobado, DateTime.UtcNow, "Revisado", 5));

        Assert.False(itinerario.FueEditadoPorGuia);

        await validaciones.Received(1).AddAsync(Arg.Is<Validacion>(v =>
            v.ItinerarioID == 5 && v.Estado == EstadoValidacion.Aprobado));

        await itinerarios.Received(1).UpdateAsync(itinerario);
    }

    [Fact]
    public async Task ObtenerItinerariosParaValidarAsync_MapeaYOrdenaPorFechaDescendente()
    {
        var (_, itinerarioValidaciones, service) = CrearServicio();

        var guia = new GuiaTuristico { UsuarioID = 1, Nombre = "Guía 1" };

        var antiguo = new Itinerario
        {
            ItinerarioID = 1,
            Nombre = "Antiguo",
            GuiaID = 1,
            Guia = guia,
            FechaCreacion = new DateTime(2026, 1, 1),
            Validaciones = [CrearValidacion(1, EstadoValidacion.Aprobado, 1)]
        };

        var reciente = new Itinerario
        {
            ItinerarioID = 2,
            Nombre = "Reciente",
            GuiaID = 1,
            Guia = guia,
            FechaCreacion = new DateTime(2026, 2, 1),
            Validaciones = [CrearValidacion(2, EstadoValidacion.Rechazado, 2)]
        };

        var sinValidacion = new Itinerario
        {
            ItinerarioID = 3,
            Nombre = "Sin validación",
            GuiaID = 1,
            FechaCreacion = new DateTime(2026, 1, 15),
            Validaciones = []
        };

        itinerarioValidaciones.GetAllWithUltimaValidacionAsync()
            .Returns(Task.FromResult<IEnumerable<Itinerario>>(
                [antiguo, reciente, sinValidacion]));

        var resultado = (await service.ObtenerItinerariosParaValidarAsync()).ToList();

        Assert.Equal(3, resultado.Count);
        Assert.Equal([2, 3, 1], resultado.Select(i => i.ItinerarioID));

        Assert.Equal("Rechazado", resultado[0].Estado);
        Assert.Equal("Guía 1", resultado[0].NombreGuia);

        Assert.Equal("EnRevision", resultado[1].Estado);
        Assert.Equal(string.Empty, resultado[1].Observaciones);
        Assert.Null(resultado[1].NombreGuia);
    }

    [Fact]
    public async Task ObtenerItinerariosParaValidarAsync_MapeaLaMarcaDeEditadoPorGuia()
    {
        var (_, itinerarios, service) = CrearServicio();

        var editado = new Itinerario
        {
            ItinerarioID = 1,
            Nombre = "Editado",
            GuiaID = 1,
            FechaCreacion = new DateTime(2026, 1, 1),
            FueEditadoPorGuia = true,
            Validaciones = []
        };

        var sinEditar = new Itinerario
        {
            ItinerarioID = 2,
            Nombre = "Sin editar",
            GuiaID = 1,
            FechaCreacion = new DateTime(2026, 1, 2),
            FueEditadoPorGuia = false,
            Validaciones = []
        };

        itinerarios.GetAllWithUltimaValidacionAsync()
            .Returns(Task.FromResult<IEnumerable<Itinerario>>(
                [editado, sinEditar]));

        var resultado = (await service.ObtenerItinerariosParaValidarAsync()).ToList();

        Assert.True(resultado.Single(i => i.ItinerarioID == 1).FueEditadoPorGuia);
        Assert.False(resultado.Single(i => i.ItinerarioID == 2).FueEditadoPorGuia);
    }
}
