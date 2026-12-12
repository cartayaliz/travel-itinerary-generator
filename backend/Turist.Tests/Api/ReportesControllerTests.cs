using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Services.DTOs.Reporte;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class ReportesControllerTests
{
    private static ReportesController CrearControlador(IReporteService service) =>
        new ReportesController(service).ConUsuario(2, "JefeOperaciones");

    [Fact]
    public async Task GetItinerariosAutomaticosPorPaquete_RetornaElReporte()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        var reporte = new[]
        {
            new ReporteItinerariosAutomaticosPorPaqueteDto(
                1, "Ruta 1", new DateTime(2026, 1, 1), "Guía 1", 2, 1, 1, 0, 2)
        };
        service.GetItinerariosAutomaticosPorPaqueteAsync(1).Returns(
            Task.FromResult<IEnumerable<ReporteItinerariosAutomaticosPorPaqueteDto>>(reporte));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetItinerariosAutomaticosPorPaquete(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(reporte, ok.Value);
        await service.Received(1).GetItinerariosAutomaticosPorPaqueteAsync(1);
    }

    [Fact]
    public async Task GetItinerariosAutomaticosPorPaquete_CuandoFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        service.GetItinerariosAutomaticosPorPaqueteAsync(Arg.Any<int>()).Returns(
            Task.FromException<IEnumerable<ReporteItinerariosAutomaticosPorPaqueteDto>>(
                new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetItinerariosAutomaticosPorPaquete(1);

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public async Task GetActividadesMasUsadas_RetornaElReporte()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        var reporte = new[]
        {
            new ReporteActividadesUsadasDto("Tour Catedral", "Cultural", "Medio", 5)
        };
        service.GetActividadesMasUsadasAsync().Returns(
            Task.FromResult<IEnumerable<ReporteActividadesUsadasDto>>(reporte));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetActividadesMasUsadas();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(reporte, ok.Value);
    }

    [Fact]
    public async Task GetActividadesMasUsadas_CuandoFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        service.GetActividadesMasUsadasAsync().Returns(
            Task.FromException<IEnumerable<ReporteActividadesUsadasDto>>(
                new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetActividadesMasUsadas();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public async Task GetItinerariosValidadosPorJefe_RetornaElReporte()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        var reporte = new[]
        {
            new ReporteItinerariosPorRevisorDto(
                1, "Ruta 1", new DateTime(2026, 1, 1), new DateTime(2026, 1, 10),
                "Todo correcto", "Aprobado")
        };
        service.GetItinerariosValidadosPorJefeAsync(2).Returns(
            Task.FromResult<IEnumerable<ReporteItinerariosPorRevisorDto>>(reporte));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetItinerariosValidadosPorJefe(2);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(reporte, ok.Value);
        await service.Received(1).GetItinerariosValidadosPorJefeAsync(2);
    }

    [Fact]
    public async Task GetItinerariosValidadosPorJefe_CuandoFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        service.GetItinerariosValidadosPorJefeAsync(Arg.Any<int>()).Returns(
            Task.FromException<IEnumerable<ReporteItinerariosPorRevisorDto>>(
                new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetItinerariosValidadosPorJefe(2);

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public async Task GetSatisfaccionEsfuerzo_RetornaElReporte()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        var reporte = new[]
        {
            new ReporteSatisfaccionEsfuerzoDto("Tour Catedral", "Medio", 4.5, 10)
        };
        service.GetSatisfaccionPorEsfuerzoAsync().Returns(
            Task.FromResult<IEnumerable<ReporteSatisfaccionEsfuerzoDto>>(reporte));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetSatisfaccionEsfuerzo();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(reporte, ok.Value);
    }

    [Fact]
    public async Task GetSatisfaccionEsfuerzo_CuandoFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        service.GetSatisfaccionPorEsfuerzoAsync().Returns(
            Task.FromException<IEnumerable<ReporteSatisfaccionEsfuerzoDto>>(
                new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetSatisfaccionEsfuerzo();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public async Task GetComparacionPaquetes_RetornaElReporte()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        var reporte = new[]
        {
            new ReporteComparacionPaquetesDto(
                "Pack 1", 2, 5,
                new Dictionary<string, int> { ["Cultural"] = 2 },
                new Dictionary<string, int> { ["Medio"] = 2 })
        };
        service.GetComparacionPaquetesAsync().Returns(
            Task.FromResult<IEnumerable<ReporteComparacionPaquetesDto>>(reporte));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetComparacionPaquetes();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(reporte, ok.Value);
    }

    [Fact]
    public async Task GetComparacionPaquetes_CuandoFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        service.GetComparacionPaquetesAsync().Returns(
            Task.FromException<IEnumerable<ReporteComparacionPaquetesDto>>(
                new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetComparacionPaquetes();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public async Task GetCorrelacionEsfuerzoValoracion_RetornaElReporte()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        var reporte = new[]
        {
            new ReporteCorrelacionEsfuerzoValoracionDto("Pack 1", "Medio", 4.2, 8)
        };
        service.GetCorrelacionEsfuerzoValoracionAsync().Returns(
            Task.FromResult<IEnumerable<ReporteCorrelacionEsfuerzoValoracionDto>>(reporte));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetCorrelacionEsfuerzoValoracion();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(reporte, ok.Value);
    }

    [Fact]
    public async Task GetCorrelacionEsfuerzoValoracion_CuandoFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        service.GetCorrelacionEsfuerzoValoracionAsync().Returns(
            Task.FromException<IEnumerable<ReporteCorrelacionEsfuerzoValoracionDto>>(
                new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetCorrelacionEsfuerzoValoracion();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public async Task GetTop10ActividadesAbandono_RetornaElReporte()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        var reporte = new[]
        {
            new ReporteActividadAbandonoDto(
                "Escalada", "Guía 1", "Pack 1", 0.25, 4, 1)
        };
        service.GetTop10ActividadesAbandonoAsync().Returns(
            Task.FromResult<IEnumerable<ReporteActividadAbandonoDto>>(reporte));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetTop10ActividadesAbandono();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(reporte, ok.Value);
    }

    [Fact]
    public async Task GetTop10ActividadesAbandono_CuandoFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        service.GetTop10ActividadesAbandonoAsync().Returns(
            Task.FromException<IEnumerable<ReporteActividadAbandonoDto>>(
                new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetTop10ActividadesAbandono();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public async Task GetComparacionModificacionesGrupo_RetornaElReporte()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        var reporte = new[]
        {
            new ReporteComparacionModificacionDto(10, "Ana", "Pack 1", 3.5, 4.0)
        };
        service.GetComparacionModificacionesGrupoAsync().Returns(
            Task.FromResult<IEnumerable<ReporteComparacionModificacionDto>>(reporte));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetComparacionModificacionesGrupo();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(reporte, ok.Value);
    }

    [Fact]
    public async Task GetComparacionModificacionesGrupo_CuandoFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IReporteService>();
        service.GetComparacionModificacionesGrupoAsync().Returns(
            Task.FromException<IEnumerable<ReporteComparacionModificacionDto>>(
                new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetComparacionModificacionesGrupo();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
    }
}
