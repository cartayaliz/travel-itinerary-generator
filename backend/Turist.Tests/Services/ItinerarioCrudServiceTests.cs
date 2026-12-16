using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Services.Itinerarios;
using Turist.Tests.Common;
using Microsoft.Extensions.Caching.Distributed;
using Xunit;
using static Turist.Tests.Common.ItinerarioTestData;
using Turist.Services.Exceptions;
using System.Threading;

namespace Turist.Tests.Services;

/// <summary>
/// Tests de <see cref="ItinerarioCrudService"/>: CRUD de itinerarios.
/// </summary>
public class ItinerarioCrudServiceTests
{
    private sealed record Servicio(
        IItinerarioRepository Itinerarios,
        IItinerarioValidacionRepository ItinerarioValidaciones,
        IGuiaRepository Guias,
        IValidacionRepository Validaciones,
        IDistributedCache Cache,
        ItinerarioCrudService Service);

    private static Servicio CrearServicio()
    {
        var itinerarios = Substitute.For<IItinerarioRepository>();
        var itinerarioValidaciones = Substitute.For<IItinerarioValidacionRepository>();
        var guias = Substitute.For<IGuiaRepository>();
        var validaciones = Substitute.For<IValidacionRepository>();
        var cache = Substitute.For<IDistributedCache>();

        validaciones.ObtenerUserNameJefeAsync(Arg.Any<int>())
            .Returns(callInfo =>
                Task.FromResult<string?>($"jefe{callInfo.Arg<int>()}"));

        return new Servicio(
            itinerarios,
            itinerarioValidaciones,
            guias,
            validaciones,
            cache,
            new ItinerarioCrudService(
                itinerarios,
                itinerarioValidaciones,
                guias,
                validaciones,
                cache));
    }

    private static Validacion CrearValidacion(
        int id,
        int jefeId,
        EstadoValidacion estado = EstadoValidacion.RequiereAjustes)
    {
        return new Validacion
        {
            ValidacionID = id,
            JefeID = jefeId,
            Estado = estado,
            FechaValidacion = new DateTime(2026, 1, id),
            Observaciones = $"Observación {id}"
        };
    }

    private static async Task VerificarInvalidacionRF03(
        Servicio s,
        int jefeId)
    {
        await s.Cache.Received(1).RemoveAsync(
            $"reportes:validados:{jefeId}",
            Arg.Any<CancellationToken>());

        await s.Cache.Received(1).RemoveAsync(
            $"reportes:validados-usuario:jefe{jefeId}",
            Arg.Any<CancellationToken>());
    }

    // ==========================================
    // Consulta general
    // ==========================================

    [Fact]
    public async Task GetAllAsync_MapeaElNombreDelGuiaYEstadoPorDefecto()
    {
        var s = CrearServicio();

        s.Itinerarios.GetAllAsync().Returns(Task.FromResult<IEnumerable<Itinerario>>(
        [
            CrearItinerario(1, "Ruta 1", 1),
            CrearItinerario(2, "Ruta 2", 2)
        ]));

        s.Guias.GetAllAsync().Returns(Task.FromResult<IEnumerable<Usuario>>(
        [
            CrearGuia(1, "Guía 1")
        ]));

        var resultado = (await s.Service.GetAllAsync()).ToList();

        Assert.Equal(2, resultado.Count);
        Assert.Equal("Guía 1", resultado[0].NombreGuia);

        Assert.All(resultado, i =>
        {
            Assert.Equal("EnRevision", i.Estado);
            Assert.Equal(string.Empty, i.Observaciones);
        });

        Assert.Null(resultado[1].NombreGuia);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_UsaLaUltimaValidacion()
    {
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta 1", 1);

        itinerario.Validaciones =
        [
            new Validacion
            {
                ValidacionID = 1,
                Estado = EstadoValidacion.Rechazado,
                FechaValidacion = new DateTime(2026, 1, 1),
                Observaciones = "Antigua"
            },
            new Validacion
            {
                ValidacionID = 2,
                Estado = EstadoValidacion.Aprobado,
                FechaValidacion = new DateTime(2026, 2, 1),
                Observaciones = "Reciente"
            }
        ];

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.Guias.GetByIdAsync(1)
            .Returns(Task.FromResult<Usuario?>(CrearGuia(1, "Guía 1")));

        var resultado = await s.Service.GetByIdAsync(1);

        Assert.Equal("Aprobado", resultado.Estado);
        Assert.Equal("Reciente", resultado.Observaciones);
        Assert.Equal("Guía 1", resultado.NombreGuia);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaKeyNotFoundException()
    {
        var s = CrearServicio();

        var accion = () => s.Service.GetByIdAsync(99);

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);

        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }

    // ==========================================
    // Alta
    // ==========================================

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaElItinerario()
    {
        var s = CrearServicio();
        var antes = DateTime.UtcNow;

        await s.Service.CreateAsync(Dto("Nueva Ruta", 4));

        await s.Itinerarios.Received(1).AddAsync(Arg.Is<Itinerario>(i =>
            i.Nombre == "Nueva Ruta" &&
            i.Origen == OrigenItinerario.Automatico &&
            i.GuiaID == 4 &&
            i.CantidadActividades == 5 &&
            i.ProporcionVisitas == 2 &&
            i.ProporcionExcursiones == 2 &&
            i.ProporcionTalleres == 1 &&
            i.CoberturaCategorias == 3 &&
            i.FechaCreacion >= antes && i.FechaCreacion <= DateTime.UtcNow));
    }

    // ==========================================
    // Actualización
    // ==========================================

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaTodosLosCampos()
    {
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Antigua", 1);

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        await s.Service.UpdateAsync(1, Dto("Nueva", 7));

        Assert.Equal("Nueva", itinerario.Nombre);
        Assert.Equal(OrigenItinerario.Automatico, itinerario.Origen);
        Assert.Equal(7, itinerario.GuiaID);
        Assert.Equal(5, itinerario.CantidadActividades);
        Assert.Equal(3, itinerario.CoberturaCategorias);
        Assert.True(itinerario.FueEditadoPorGuia);

        await s.Itinerarios.Received(1).UpdateAsync(itinerario);
        await s.Validaciones.Received(1).EliminarValidacionesPorItinerarioIdAsync(1);
    }

    [Fact]
    public async Task UpdateAsync_CuandoExistenVariosJefes_InvalidaRF03DeTodos()
    {
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta", 1);

        itinerario.Validaciones =
        [
            CrearValidacion(1, 10),
            CrearValidacion(2, 20),
            CrearValidacion(3, 10)
        ];

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        await s.Service.UpdateAsync(1, Dto("Ruta modificada", 7));

        await VerificarInvalidacionRF03(s, 10);
        await VerificarInvalidacionRF03(s, 20);

        await s.Cache.DidNotReceive().RemoveAsync(
            "reportes:validados:0",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoHayValidaciones_NoInvalidaRF03()
    {
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta", 1);

        itinerario.Validaciones = [];

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        await s.Service.UpdateAsync(1, Dto("Ruta modificada", 7));

        // RF-05 sí debe invalidarse.
        await s.Cache.Received(1).RemoveAsync(
            "reportes:comparacion-paquetes",
            Arg.Any<CancellationToken>());

        // RF-03 no debe invalidarse porque no hay validaciones.
        await s.Cache.DidNotReceive().RemoveAsync(
            Arg.Is<string>(key => key.StartsWith("reportes:validados:")),
            Arg.Any<CancellationToken>());

        await s.Cache.DidNotReceive().RemoveAsync(
            Arg.Is<string>(key => key.StartsWith("reportes:validados-usuario:")),
            Arg.Any<CancellationToken>());

        await s.Validaciones.DidNotReceive()
            .ObtenerUserNameJefeAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoEstabaAprobado_InvalidaRF02()
    {
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta", 1);

        itinerario.Validaciones =
        [
            CrearValidacion(1, 10, EstadoValidacion.Aprobado)
        ];

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        await s.Service.UpdateAsync(1, Dto("Ruta modificada", 7));

        await s.Cache.Received(1).RemoveAsync(
            "reportes:actividades-mas-usadas",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoEstabaAprobado_NoInvalidaRF02()
    {
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta", 1);

        itinerario.Validaciones =
        [
            CrearValidacion(1, 10, EstadoValidacion.RequiereAjustes)
        ];

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        await s.Service.UpdateAsync(1, Dto("Ruta modificada", 7));

        await s.Cache.DidNotReceive().RemoveAsync(
            "reportes:actividades-mas-usadas",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaKeyNotFoundException()
    {
        var s = CrearServicio();

        var accion = () => s.Service.UpdateAsync(99, Dto());

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);

        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }

    // ==========================================
    // Baja
    // ==========================================

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaElItinerario()
    {
        var s = CrearServicio();
        var itinerario = CrearItinerario(1);

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        await s.Service.DeleteAsync(1);

        await s.Itinerarios.Received(1).DeleteAsync(itinerario);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExistenVariosJefes_InvalidaRF03DeTodos()
    {
        var s = CrearServicio();
        var itinerario = CrearItinerario(1);

        itinerario.Validaciones =
        [
            CrearValidacion(1, 10),
            CrearValidacion(2, 20),
            CrearValidacion(3, 10)
        ];

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        await s.Service.DeleteAsync(1);

        await VerificarInvalidacionRF03(s, 10);
        await VerificarInvalidacionRF03(s, 20);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoHayValidaciones_NoInvalidaRF03()
    {
        var s = CrearServicio();
        var itinerario = CrearItinerario(1);

        itinerario.Validaciones = [];

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        await s.Service.DeleteAsync(1);

        // RF-05 sí debe invalidarse.
        await s.Cache.Received(1).RemoveAsync(
            "reportes:comparacion-paquetes",
            Arg.Any<CancellationToken>());

        // RF-03 no debe invalidarse porque no hay validaciones.
        await s.Cache.DidNotReceive().RemoveAsync(
            Arg.Is<string>(key => key.StartsWith("reportes:validados:")),
            Arg.Any<CancellationToken>());

        await s.Cache.DidNotReceive().RemoveAsync(
            Arg.Is<string>(key => key.StartsWith("reportes:validados-usuario:")),
            Arg.Any<CancellationToken>());

        await s.Validaciones.DidNotReceive()
            .ObtenerUserNameJefeAsync(Arg.Any<int>());
    }
    [Fact]
    public async Task DeleteAsync_CuandoUltimaValidacionEsAprobada_InvalidaRF02()
    {
        var s = CrearServicio();
        var itinerario = CrearItinerario(1);

        itinerario.Validaciones =
        [
            CrearValidacion(1, 10, EstadoValidacion.Aprobado)
        ];

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        await s.Service.DeleteAsync(1);

        await s.Cache.Received(1).RemoveAsync(
            "reportes:actividades-mas-usadas",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_CuandoUltimaValidacionNoEsAprobada_NoInvalidaRF02()
    {
        var s = CrearServicio();
        var itinerario = CrearItinerario(1);

        itinerario.Validaciones =
        [
            CrearValidacion(1, 10, EstadoValidacion.RequiereAjustes)
        ];

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        await s.Service.DeleteAsync(1);

        await s.Cache.DidNotReceive().RemoveAsync(
            "reportes:actividades-mas-usadas",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaKeyNotFoundException()
    {
        var s = CrearServicio();

        var accion = () => s.Service.DeleteAsync(99);

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);

        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }
}
