using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Validacion;
using Turist.Services.Services;
using Microsoft.Extensions.Caching.Distributed;
using Xunit;

using Turist.Services.Exceptions;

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

    private static (IValidacionRepository validaciones, IItinerarioValidacionRepository itinerarioValidaciones, ValidacionService service) CrearServicio()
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

        return (validaciones, itinerarioValidaciones, service);
    }

    [Fact]
    public async Task GetAllAsync_ConValidaciones_DevuelveTodosLosDtos()
    {
        // Arrange
        var (validaciones, _, service) = CrearServicio();
        validaciones.GetAllAsync().Returns(Task.FromResult<IEnumerable<Validacion>>(
        [
            CrearValidacion(1, EstadoValidacion.Aprobado),
            CrearValidacion(2, EstadoValidacion.Rechazado, itinerarioId: 2)
        ]));

        // Act
        var resultado = (await service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, v => v.ValidacionID == 1 && v.Estado == EstadoValidacion.Aprobado);
        Assert.Contains(resultado, v => v.ValidacionID == 2 && v.ItinerarioID == 2);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDtoMapeado()
    {
        // Arrange
        var (validaciones, _, service) = CrearServicio();
        validaciones.GetByIdAsync(3).Returns(Task.FromResult<Validacion?>(
            CrearValidacion(3, EstadoValidacion.RequiereAjustes, 4, 5)));

        // Act
        var resultado = await service.GetByIdAsync(3);

        // Assert
        Assert.Equal(3, resultado.ValidacionID);
        Assert.Equal(EstadoValidacion.RequiereAjustes, resultado.Estado);
        Assert.Equal(4, resultado.ItinerarioID);
        Assert.Equal(5, resultado.JefeID);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, _, service) = CrearServicio();

        // Act
        var accion = () => service.GetByIdAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Validación no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaLaValidacion()
    {
        // Arrange
        var (validaciones, _, service) = CrearServicio();
        var fecha = new DateTime(2026, 2, 1, 9, 0, 0, DateTimeKind.Utc);

        // Act
        await service.CreateAsync(new ValidacionCreateDto(
            EstadoValidacion.Aprobado, fecha, "Todo correcto", 4, 2));

        // Assert
        await validaciones.Received(1).AddAsync(Arg.Is<Validacion>(v =>
            v.Estado == EstadoValidacion.Aprobado &&
            v.FechaValidacion == fecha &&
            v.Observaciones == "Todo correcto" &&
            v.ItinerarioID == 4 &&
            v.JefeID == 2));
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaTodosLosCampos()
    {
        // Arrange
        var (validaciones, _, service) = CrearServicio();
        var existente = CrearValidacion(1);
        validaciones.GetByIdAsync(1).Returns(Task.FromResult<Validacion?>(existente));
        var fecha = new DateTime(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);

        // Act
        await service.UpdateAsync(1, new ValidacionCreateDto(
            EstadoValidacion.Rechazado, fecha, "Falta detalle", 8, 3));

        // Assert
        Assert.Equal(EstadoValidacion.Rechazado, existente.Estado);
        Assert.Equal(fecha, existente.FechaValidacion);
        Assert.Equal("Falta detalle", existente.Observaciones);
        Assert.Equal(8, existente.ItinerarioID);
        Assert.Equal(3, existente.JefeID);
        await validaciones.Received(1).UpdateAsync(existente);
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, _, service) = CrearServicio();

        // Act
        var accion = () => service.UpdateAsync(99, new ValidacionCreateDto(
            EstadoValidacion.Aprobado, DateTime.UtcNow, "", 1, 1));

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Validación no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaLaValidacion()
    {
        // Arrange
        var (validaciones, _, service) = CrearServicio();
        var existente = CrearValidacion(1);
        validaciones.GetByIdAsync(1).Returns(Task.FromResult<Validacion?>(existente));

        // Act
        await service.DeleteAsync(1);

        // Assert
        await validaciones.Received(1).DeleteAsync(existente);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, _, service) = CrearServicio();

        // Act
        var accion = () => service.DeleteAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Validación no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task ValidacionJefeDeOperaciones_CuandoNoExisteElItinerario_LanzaExcepcion()
    {
        // Arrange
        var (_, itinerarioValidaciones, service) = CrearServicio();
        itinerarioValidaciones.GetByIdWithValidacionesAsync(5).Returns(Task.FromResult<Itinerario?>(null));

        // Act
        var accion = () => service.ValidacionJefeDeOperaciones(2, new ValidacionItinerarioDto(
            EstadoValidacion.Aprobado, DateTime.UtcNow, "OK", 5));

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("El itinerario especificado no existe.", excepcion.Message);
    }

    [Fact]
    public async Task ValidacionJefeDeOperaciones_CuandoLaUltimaEstaAprobada_LanzaExcepcion()
    {
        // Arrange
        var (_, itinerarioValidaciones, service) = CrearServicio();
        itinerarioValidaciones.GetByIdWithValidacionesAsync(5).Returns(Task.FromResult<Itinerario?>(
            new Itinerario
            {
                ItinerarioID = 5,
                Validaciones =
                [
                    CrearValidacion(1, EstadoValidacion.RequiereAjustes, 5, 2, new DateTime(2026, 1, 1)),
                    CrearValidacion(2, EstadoValidacion.Aprobado, 5, 2, new DateTime(2026, 1, 10))
                ]
            }));

        // Act
        var accion = () => service.ValidacionJefeDeOperaciones(2, new ValidacionItinerarioDto(
            EstadoValidacion.Rechazado, DateTime.UtcNow, "Cambio", 5));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal(
            "El itinerario ya se encuentra en estado 'Aprobado' y no puede ser modificado.",
            excepcion.Message);
    }

    [Fact]
    public async Task ValidacionJefeDeOperaciones_CuandoLaUltimaEstaRechazada_LanzaExcepcion()
    {
        // Arrange
        var (_, itinerarioValidaciones, service) = CrearServicio();
        itinerarioValidaciones.GetByIdWithValidacionesAsync(5).Returns(Task.FromResult<Itinerario?>(
            new Itinerario
            {
                ItinerarioID = 5,
                Validaciones = [CrearValidacion(1, EstadoValidacion.Rechazado, 5)]
            }));

        // Act
        var accion = () => service.ValidacionJefeDeOperaciones(2, new ValidacionItinerarioDto(
            EstadoValidacion.Aprobado, DateTime.UtcNow, "OK", 5));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal(
            "El itinerario ya se encuentra en estado 'Rechazado' y no puede ser modificado.",
            excepcion.Message);
    }

    [Fact]
    public async Task ValidacionJefeDeOperaciones_CuandoLaUltimaRequiereAjustes_AgregaLaValidacion()
    {
        // Arrange
        var (validaciones, itinerarioValidaciones, service) = CrearServicio();
        itinerarioValidaciones.GetByIdWithValidacionesAsync(5).Returns(Task.FromResult<Itinerario?>(
            new Itinerario
            {
                ItinerarioID = 5,
                Validaciones = [CrearValidacion(1, EstadoValidacion.RequiereAjustes, 5)]
            }));
        var antes = DateTime.UtcNow;

        // Act
        await service.ValidacionJefeDeOperaciones(2, new ValidacionItinerarioDto(
            EstadoValidacion.Aprobado, DateTime.UtcNow, "Corregido", 5));

        // Assert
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
        // Arrange
        var (validaciones, itinerarioValidaciones, service) = CrearServicio();
        itinerarioValidaciones.GetByIdWithValidacionesAsync(5).Returns(Task.FromResult<Itinerario?>(
            new Itinerario { ItinerarioID = 5 }));

        // Act
        await service.ValidacionJefeDeOperaciones(9, new ValidacionItinerarioDto(
            EstadoValidacion.RequiereAjustes, DateTime.UtcNow, "Revisar", 5));

        // Assert
        await validaciones.Received(1).AddAsync(Arg.Is<Validacion>(v =>
            v.Estado == EstadoValidacion.RequiereAjustes &&
            v.ItinerarioID == 5 &&
            v.JefeID == 9));
    }

    [Fact]
    public async Task ValidacionJefeDeOperaciones_CuandoElItinerarioFueEditadoPorElGuia_LimpiaLaMarca()
    {
        // Arrange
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

        // Act
        await service.ValidacionJefeDeOperaciones(2, new ValidacionItinerarioDto(
            EstadoValidacion.Aprobado, DateTime.UtcNow, "Revisado", 5));

        // Assert
        Assert.False(itinerario.FueEditadoPorGuia);
        await validaciones.Received(1).AddAsync(Arg.Is<Validacion>(v =>
            v.ItinerarioID == 5 && v.Estado == EstadoValidacion.Aprobado));
        await itinerarios.Received(1).UpdateAsync(itinerario);
    }

    [Fact]
    public async Task ObtenerItinerariosParaValidarAsync_MapeaYOrdenaPorFechaDescendente()
    {
        // Arrange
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
        itinerarioValidaciones.GetAllWithUltimaValidacionAsync().Returns(
            Task.FromResult<IEnumerable<Itinerario>>([antiguo, reciente, sinValidacion]));

        // Act
        var resultado = (await service.ObtenerItinerariosParaValidarAsync()).ToList();

        // Assert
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
        // Arrange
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
        itinerarios.GetAllWithUltimaValidacionAsync().Returns(
            Task.FromResult<IEnumerable<Itinerario>>([editado, sinEditar]));

        // Act
        var resultado = (await service.ObtenerItinerariosParaValidarAsync()).ToList();

        // Assert
        Assert.True(resultado.Single(i => i.ItinerarioID == 1).FueEditadoPorGuia);
        Assert.False(resultado.Single(i => i.ItinerarioID == 2).FueEditadoPorGuia);
    }
}
