using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Graph;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Interfaces;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Services.Itinerarios;
using Xunit;
using static Turist.Tests.Common.ItinerarioTestData;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging.Abstractions;
using Turist.Services.Exceptions;
using System.Threading;

namespace Turist.Tests.Services;

/// <summary>
/// Tests de <see cref="ItinerarioReemplazoService"/>: sustitución de paradas canceladas.
/// </summary>
public class ItinerarioReemplazoServiceTests
{
    private sealed record Servicio(
        IItinerarioParadasRepository Itinerarios,
        IParadaRepository Paradas,
        ITransportWebService Transporte,
        IGuiaRepository Guias,
        IItinerarioValidacionRepository ItinerarioValidaciones,
        IDistributedCache Cache,
        ItinerarioReemplazoService Service);

    private static Servicio CrearServicio()
    {
        var itinerarios = Substitute.For<IItinerarioParadasRepository>();
        var paradas = Substitute.For<IParadaRepository>();
        var transporte = Substitute.For<ITransportWebService>();
        var guias = Substitute.For<IGuiaRepository>();
        var itinerarioValidaciones = Substitute.For<IItinerarioValidacionRepository>();
        var cache = Substitute.For<IDistributedCache>();

        var service = new ItinerarioReemplazoService(
            itinerarios,
            paradas,
            transporte,
            guias,
            itinerarioValidaciones,
            cache,
            NullLogger<ItinerarioReemplazoService>.Instance);

        return new Servicio(
            itinerarios,
            paradas,
            transporte,
            guias,
            itinerarioValidaciones,
            cache,
            service);
    }

    private static void ConfigurarValidaciones(
        Servicio s,
        Itinerario itinerario,
        params EstadoValidacion[] estados)
    {
        itinerario.Validaciones = estados
            .Select((estado, index) => new Validacion
            {
                ValidacionID = index + 1,
                Estado = estado,
                FechaValidacion = DateTime.UtcNow.AddDays(index),
                ItinerarioID = itinerario.ItinerarioID,
                JefeID = 1,
                Itinerario = itinerario
            })
            .ToList();

        s.ItinerarioValidaciones
            .GetByIdWithValidacionesAsync(itinerario.ItinerarioID)
            .Returns(Task.FromResult<Itinerario?>(itinerario));
    }

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_CuandoNoExisteElItinerario_LanzaKeyNotFoundException()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.ReemplazarParadaCanceladaAsync(
            new CancelarParadaItinerarioDto(99, 1));

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("No se encontró el itinerario 99.", excepcion.Message);
    }

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_CuandoLaParadaNoPertenece_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1);
        var act1 = CrearActividad(1, "Primera");

        itinerario.ItinerarioParadas = [CrearParadaEnItinerario(itinerario, act1, 1)];

        s.Itinerarios.GetByIdWithParadasAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        ConfigurarValidaciones(s, itinerario);

        // Act
        var accion = () => s.Service.ReemplazarParadaCanceladaAsync(
            new CancelarParadaItinerarioDto(1, 99));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("La parada indicada no pertenece al itinerario.", excepcion.Message);
    }

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_ConAlternativas_UsaLaUltimaPropuesta()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta", 1);

        var act1 = CrearActividad(1, "Primera", categoriaId: 1);
        var cancelada = CrearActividad(2, "Cancelada", TipoActividad.Excursion, categoriaId: 2);
        var act3 = CrearActividad(3, "Tercera", TipoActividad.Taller, categoriaId: 1);
        var reemplazo = CrearActividad(21, "Reemplazo", TipoActividad.Visita, categoriaId: 3);

        var ip1 = CrearParadaEnItinerario(itinerario, act1, 1);
        var ip2 = CrearParadaEnItinerario(itinerario, cancelada, 2);
        var ip3 = CrearParadaEnItinerario(itinerario, act3, 3);

        itinerario.ItinerarioParadas = [ip1, ip2, ip3];

        s.Itinerarios.GetByIdWithParadasAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        // El itinerario está aprobado, por lo que debe invalidarse RF-02.
        ConfigurarValidaciones(s, itinerario, EstadoValidacion.Aprobado);

        s.Transporte.ProposeAlternatives(
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<Weight>(),
                Arg.Any<Func<Parada, bool>>())
            .Returns([20, 21]);

        s.Paradas.GetByIdAsync(1).Returns(Task.FromResult<Parada?>(act1));
        s.Paradas.GetByIdAsync(21).Returns(Task.FromResult<Parada?>(reemplazo));
        s.Paradas.GetByIdAsync(3).Returns(Task.FromResult<Parada?>(act3));

        s.Guias.GetByIdAsync(1)
            .Returns(Task.FromResult<Usuario?>(CrearGuia(1, "Guía 1")));

        // Act
        var resultado = await s.Service.ReemplazarParadaCanceladaAsync(
            new CancelarParadaItinerarioDto(1, 2, MaxDistanciaKm: 10, MaxAlternativas: 2));

        // Assert
        Assert.Equal(2, resultado.ParadaCanceladaId);
        Assert.Equal(21, resultado.NuevaParadaId);
        Assert.Equal("Guía 1", resultado.Itinerario.NombreGuia);

        Assert.Equal(3, itinerario.CantidadActividades);
        Assert.Equal(2, itinerario.ProporcionVisitas);
        Assert.Equal(0, itinerario.ProporcionExcursiones);
        Assert.Equal(1, itinerario.ProporcionTalleres);
        Assert.Equal(2, itinerario.CoberturaCategorias);

        await s.Transporte.Received(1).LoadAsync();

        await s.Itinerarios.Received(1).ReemplazarParadaAsync(
            itinerario,
            ip2,
            Arg.Is<Itinerario_Parada>(p => p.ParadaID == 21 && p.Orden == 2));

        // Verificar que se invalida la caché de RF-02.
        await s.Cache.Received(1).RemoveAsync(
            "reportes:actividades-mas-usadas",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_ConItinerarioRechazado_NoInvalidaCache()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta", 1);

        var act1 = CrearActividad(1, "Primera", categoriaId: 1);
        var cancelada = CrearActividad(2, "Cancelada", TipoActividad.Excursion, categoriaId: 2);
        var act3 = CrearActividad(3, "Tercera", TipoActividad.Taller, categoriaId: 1);
        var reemplazo = CrearActividad(21, "Reemplazo", TipoActividad.Visita, categoriaId: 3);

        var ip1 = CrearParadaEnItinerario(itinerario, act1, 1);
        var ip2 = CrearParadaEnItinerario(itinerario, cancelada, 2);
        var ip3 = CrearParadaEnItinerario(itinerario, act3, 3);

        itinerario.ItinerarioParadas = [ip1, ip2, ip3];

        s.Itinerarios.GetByIdWithParadasAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        // El itinerario está rechazado, por lo que no debe invalidarse RF-02.
        ConfigurarValidaciones(s, itinerario, EstadoValidacion.Rechazado);

        s.Transporte.ProposeAlternatives(
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<Weight>(),
                Arg.Any<Func<Parada, bool>>())
            .Returns([21]);

        s.Paradas.GetByIdAsync(1).Returns(Task.FromResult<Parada?>(act1));
        s.Paradas.GetByIdAsync(21).Returns(Task.FromResult<Parada?>(reemplazo));
        s.Paradas.GetByIdAsync(3).Returns(Task.FromResult<Parada?>(act3));

        s.Guias.GetByIdAsync(1)
            .Returns(Task.FromResult<Usuario?>(CrearGuia(1)));

        // Act
        await s.Service.ReemplazarParadaCanceladaAsync(
            new CancelarParadaItinerarioDto(1, 2));

        // Assert
        await s.Cache.DidNotReceive().RemoveAsync(
            "reportes:actividades-mas-usadas",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_SinAlternativas_UsaLaParadaMasCercana()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta", 1);

        var act1 = CrearActividad(1, "Primera", latitud: 0, longitud: 0);
        var cancelada = CrearActividad(2, "Cancelada", latitud: 0, longitud: 0);
        var act3 = CrearActividad(3, "Tercera", latitud: 0, longitud: 0);
        var cercana = CrearActividad(30, "Cercana", latitud: 0, longitud: 0.001);
        var lejana = CrearActividad(31, "Lejana", latitud: 10, longitud: 10);

        var ip1 = CrearParadaEnItinerario(itinerario, act1, 1);
        var ip2 = CrearParadaEnItinerario(itinerario, cancelada, 2);
        var ip3 = CrearParadaEnItinerario(itinerario, act3, 3);

        itinerario.ItinerarioParadas = [ip1, ip2, ip3];

        s.Itinerarios.GetByIdWithParadasAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        ConfigurarValidaciones(s, itinerario);

        s.Transporte.ProposeAlternatives(
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<Weight>(),
                Arg.Any<Func<Parada, bool>>())
            .Returns([]);

        s.Paradas.GetAllAsync()
            .Returns(Task.FromResult<IEnumerable<Parada>>(
                [cercana, lejana, act1, cancelada]));

        s.Paradas.GetByIdAsync(1).Returns(Task.FromResult<Parada?>(act1));
        s.Paradas.GetByIdAsync(30).Returns(Task.FromResult<Parada?>(cercana));
        s.Paradas.GetByIdAsync(3).Returns(Task.FromResult<Parada?>(act3));

        s.Guias.GetByIdAsync(1)
            .Returns(Task.FromResult<Usuario?>(CrearGuia(1)));

        // Act
        var resultado = await s.Service.ReemplazarParadaCanceladaAsync(
            new CancelarParadaItinerarioDto(1, 2));

        // Assert
        Assert.Equal(30, resultado.NuevaParadaId);

        await s.Itinerarios.Received(1).ReemplazarParadaAsync(
            itinerario,
            ip2,
            Arg.Is<Itinerario_Parada>(p => p.ParadaID == 30 && p.Orden == 2));
    }

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_ConParadasEnTransporte_RecalculaSinConsultarElRepositorio()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta", 1);

        var act1 = CrearActividad(1, "Primera", categoriaId: 1);
        var cancelada = CrearActividad(2, "Cancelada", TipoActividad.Excursion, categoriaId: 2);
        var act3 = CrearActividad(3, "Tercera", TipoActividad.Taller, categoriaId: 1);

        itinerario.ItinerarioParadas =
        [
            CrearParadaEnItinerario(itinerario, act1, 1),
            CrearParadaEnItinerario(itinerario, cancelada, 2),
            CrearParadaEnItinerario(itinerario, act3, 3)
        ];

        s.Itinerarios.GetByIdWithParadasAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        ConfigurarValidaciones(s, itinerario);

        s.Transporte.ProposeAlternatives(
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<Weight>(),
                Arg.Any<Func<Parada, bool>>())
            .Returns([21]);

        s.Transporte.TryGetParada(Arg.Any<int>(), out Arg.Any<Parada>())
            .Returns(call =>
            {
                call[1] = act1;
                return true;
            });

        s.Guias.GetByIdAsync(1)
            .Returns(Task.FromResult<Usuario?>(CrearGuia(1, "Guía 1")));

        // Act
        var resultado = await s.Service.ReemplazarParadaCanceladaAsync(
            new CancelarParadaItinerarioDto(1, 2));

        // Assert
        Assert.Equal(21, resultado.NuevaParadaId);
        Assert.Equal(3, itinerario.CantidadActividades);
        Assert.Equal(3, itinerario.ProporcionVisitas);
        Assert.Equal(0, itinerario.ProporcionExcursiones);
        Assert.Equal(0, itinerario.ProporcionTalleres);
        Assert.Equal(1, itinerario.CoberturaCategorias);

        await s.Paradas.DidNotReceive().GetByIdAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_SinCandidatas_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1);

        var act1 = CrearActividad(1, "Primera");
        var cancelada = CrearActividad(2, "Cancelada");
        var act3 = CrearActividad(3, "Tercera");

        itinerario.ItinerarioParadas =
        [
            CrearParadaEnItinerario(itinerario, act1, 1),
            CrearParadaEnItinerario(itinerario, cancelada, 2),
            CrearParadaEnItinerario(itinerario, act3, 3)
        ];

        s.Itinerarios.GetByIdWithParadasAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        ConfigurarValidaciones(s, itinerario);

        s.Transporte.ProposeAlternatives(
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<Weight>(),
                Arg.Any<Func<Parada, bool>>())
            .Returns([]);

        s.Paradas.GetAllAsync()
            .Returns(Task.FromResult<IEnumerable<Parada>>(
                [act1, cancelada, act3]));

        // Act
        var accion = () => s.Service.ReemplazarParadaCanceladaAsync(
            new CancelarParadaItinerarioDto(1, 2));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);

        Assert.Equal(
            "No se encontró ninguna parada alternativa disponible para reemplazar la cancelada.",
            excepcion.Message);
    }
}
