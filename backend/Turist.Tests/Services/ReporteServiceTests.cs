using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using NSubstitute;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Reportes;
using Turist.Services.Services;
using Xunit;

namespace Turist.Tests.Services;

public class ReporteServiceTests
{
    private static IDistributedCache CrearCache() =>
        new MemoryDistributedCache(
            Options.Create(new MemoryDistributedCacheOptions()));

    private static IOptions<ReporteCacheOptions> CrearCacheOptions() =>
        Options.Create(new ReporteCacheOptions());

    private static ReporteService CrearServicio(
        IReporteRepository repositorio) =>
        new ReporteService(
            repositorio,
            CrearCache(),
            CrearCacheOptions());

    [Fact]
    public async Task GetItinerariosAutomaticosPorPaqueteAsync_MapeaTodosLosCampos()
    {
        // Arrange
        var repositorio = Substitute.For<IReporteRepository>();
        var fecha = new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc);
        repositorio.GetAutomaticosByPaqueteIdAsync(7).Returns(
            Task.FromResult<IEnumerable<ReporteItinerario>>(
            [
                new ReporteItinerario
                {
                    ItinerarioID = 5,
                    Nombre = "Ruta 5",
                    FechaCreacion = fecha,
                    NombreCreador = "Guía 1",
                    CantidadActividades = 9,
                    ProporcionVisitas = 3,
                    ProporcionExcursiones = 4,
                    ProporcionTalleres = 2,
                    CoberturaCategorias = 1
                }
            ]));

        var servicio = CrearServicio(repositorio);

        // Act
        var resultado = Assert.Single(
            await servicio.GetItinerariosAutomaticosPorPaqueteAsync(7));

        // Assert
        Assert.Equal(5, resultado.ItinerarioID);
        Assert.Equal("Ruta 5", resultado.NombreItinerario);
        Assert.Equal(fecha, resultado.FechaCreacion);
        Assert.Equal("Guía 1", resultado.NombreCreador);
        Assert.Equal(9, resultado.CantidadActividades);
        Assert.Equal(3, resultado.ProporcionVisitas);
        Assert.Equal(4, resultado.ProporcionExcursiones);
        Assert.Equal(2, resultado.ProporcionTalleres);
        Assert.Equal(1, resultado.CoberturaCategorias);
        await repositorio.Received(1).GetAutomaticosByPaqueteIdAsync(7);
    }

    [Fact]
    public async Task GetItinerariosValidadosPorJefeAsync_MapeaTodosLosCampos()
    {
        // Arrange
        var repositorio = Substitute.For<IReporteRepository>();
        var creacion = new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc);
        var validacion = new DateTime(2026, 1, 10, 9, 30, 0, DateTimeKind.Utc);

        repositorio.GetItinerariosValidadosByJefeIdAsync(2).Returns(
            Task.FromResult<IEnumerable<ReporteItinerarioRevisor>>(
            [
                new ReporteItinerarioRevisor
                {
                    ItinerarioID = 5,
                    NombreItinerario = "Ruta 5",
                    FechaCreacion = creacion,
                    FechaValidacion = validacion,
                    Observaciones = "Todo correcto",
                    EstadoValidacion = "Aprobado"
                }
            ]));

        var servicio = CrearServicio(repositorio);

        // Act
        var resultado = Assert.Single(
            await servicio.GetItinerariosValidadosPorJefeAsync(2));

        // Assert
        Assert.Equal(5, resultado.ItinerarioID);
        Assert.Equal("Ruta 5", resultado.NombreItinerario);
        Assert.Equal(creacion, resultado.FechaCreacion);
        Assert.Equal(validacion, resultado.FechaValidacion);
        Assert.Equal("Todo correcto", resultado.Observaciones);
        Assert.Equal("Aprobado", resultado.EstadoValidacion);
    }

    [Fact]
    public async Task GetCorrelacionEsfuerzoValoracionAsync_RedondeaElPromedioADosDecimales()
    {
        // Arrange
        var repositorio = Substitute.For<IReporteRepository>();

        repositorio.GetCorrelacionEsfuerzoValoracionAsync().Returns(
            Task.FromResult<IEnumerable<ReporteCorrelacionEsfuerzoValoracion>>(
            [
                new ReporteCorrelacionEsfuerzoValoracion
                {
                    NombrePaquete = "Pack 1",
                    NivelEsfuerzo = "Medio",
                    PromedioValoracion = 4.2666,
                    TotalValoraciones = 8
                }
            ]));

        var servicio = CrearServicio(repositorio);

        // Act
        var resultado = Assert.Single(
            await servicio.GetCorrelacionEsfuerzoValoracionAsync());

        // Assert
        Assert.Equal("Pack 1", resultado.NombrePaquete);
        Assert.Equal("Medio", resultado.NivelEsfuerzo);
        Assert.Equal(4.27, resultado.PromedioValoracion);
        Assert.Equal(8, resultado.TotalValoraciones);
    }

    [Fact]
    public async Task GetTop10ActividadesAbandonoAsync_RedondeaLaTasaADosDecimales()
    {
        // Arrange
        var repositorio = Substitute.For<IReporteRepository>();

        repositorio.GetTop10ActividadesAbandonoAsync().Returns(
            Task.FromResult<IEnumerable<ReporteActividadAbandono>>(
            [
                new ReporteActividadAbandono
                {
                    NombreActividad = "Escalada",
                    NombreGuia = "Guía 1",
                    NombrePaquete = "Pack 1",
                    TasaAbandono = 0.2566,
                    TotalVisitas = 4,
                    VisitasAbandonadas = 1
                }
            ]));

        var servicio = CrearServicio(repositorio);

        // Act
        var resultado = Assert.Single(
            await servicio.GetTop10ActividadesAbandonoAsync());

        // Assert
        Assert.Equal("Escalada", resultado.NombreActividad);
        Assert.Equal("Guía 1", resultado.NombreGuia);
        Assert.Equal("Pack 1", resultado.NombrePaquete);
        Assert.Equal(0.26, resultado.TasaAbandono);
        Assert.Equal(4, resultado.TotalVisitas);
        Assert.Equal(1, resultado.VisitasAbandonadas);
    }

    [Fact]
    public async Task GetComparacionModificacionesGrupoAsync_MapeaTodosLosCampos()
    {
        // Arrange
        var repositorio = Substitute.For<IReporteRepository>();

        repositorio.GetComparacionModificacionesGrupoAsync().Returns(
            Task.FromResult<IEnumerable<ReporteComparacionModificacion>>(
            [
                new ReporteComparacionModificacion
                {
                    TuristaID = 10,
                    TuristaNombre = "Ana",
                    PaqueteNombre = "Pack 1",
                    PromedioTuristaModificado = 3.5,
                    PromedioGrupo = 4.0
                }
            ]));

        var servicio = CrearServicio(repositorio);

        // Act
        var resultado = Assert.Single(
            await servicio.GetComparacionModificacionesGrupoAsync());

        // Assert
        Assert.Equal(10, resultado.TuristaID);
        Assert.Equal("Ana", resultado.TuristaNombre);
        Assert.Equal("Pack 1", resultado.PaqueteNombre);
        Assert.Equal(3.5, resultado.PromedioTuristaModificado);
        Assert.Equal(4.0, resultado.PromedioGrupo);
    }

    [Fact]
    public async Task GetActividadesMasUsadasAsync_EnLlamadasSeguidas_ReutilizaLaCache()
    {
        // Arrange
        var repositorio = Substitute.For<IReporteRepository>();

        repositorio.GetActividadesMasUsadasAsync().Returns(
            Task.FromResult<IEnumerable<ReporteActividad>>(
            [
                new ReporteActividad
                {
                    Nombre = "Tour Catedral",
                    Categoria = "Cultural",
                    Esfuerzo = "Medio",
                    Cantidad = 5
                }
            ]));

        var servicio = CrearServicio(repositorio);

        // Act
        var primero = Assert.Single(
            await servicio.GetActividadesMasUsadasAsync());

        var segundo = Assert.Single(
            await servicio.GetActividadesMasUsadasAsync());

        // Assert
        Assert.Equal(primero, segundo);
        Assert.Equal("Tour Catedral", segundo.NombreActividad);
        Assert.Equal(5, segundo.CantidadUsos);
        await repositorio.Received(1).GetActividadesMasUsadasAsync();
    }

    [Fact]
    public async Task GetItinerariosAutomaticosPorPaqueteAsync_UsaUnaClavePorPaquete()
    {
        // Arrange
        var repositorio = Substitute.For<IReporteRepository>();

        repositorio.GetAutomaticosByPaqueteIdAsync(Arg.Any<int>()).Returns(
            Task.FromResult<IEnumerable<ReporteItinerario>>([]));

        var servicio = CrearServicio(repositorio);

        // Act
        await servicio.GetItinerariosAutomaticosPorPaqueteAsync(1);
        await servicio.GetItinerariosAutomaticosPorPaqueteAsync(2);

        // Assert
        await repositorio.Received(1).GetAutomaticosByPaqueteIdAsync(1);
        await repositorio.Received(1).GetAutomaticosByPaqueteIdAsync(2);
    }
}
