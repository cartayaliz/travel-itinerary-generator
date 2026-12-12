using Turist.Data.Repositories;
using Turist.Domain.Models;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Data;

public class ReporteRepositoryTests
{
    [Fact]
    public async Task GetAutomaticosByPaqueteIdAsync_DevuelveSoloAutomaticosDelPaquete()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ReporteRepository(context);

        // Act
        var resultado = (await repositorio.GetAutomaticosByPaqueteIdAsync(1)).ToList();

        // Assert
        var unico = Assert.Single(resultado);
        Assert.Equal(1, unico.ItinerarioID);
        Assert.Equal("Ruta Automática 1", unico.Nombre);
        Assert.Equal("Guía 1", unico.NombreCreador);
        Assert.Equal(2, unico.CantidadActividades);
        Assert.Equal(50, unico.ProporcionVisitas);
        Assert.Equal(50, unico.ProporcionExcursiones);
        Assert.Equal(0, unico.ProporcionTalleres);
        Assert.Equal(100, unico.CoberturaCategorias);
    }

    [Fact]
    public async Task GetAutomaticosByPaqueteIdAsync_CuandoNoHayDatos_DevuelveColeccionVacia()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ReporteRepository(context);

        // Act
        var resultado = await repositorio.GetAutomaticosByPaqueteIdAsync(99);

        // Assert
        Assert.Empty(resultado);
    }

    [Fact]
    public async Task GetActividadesMasUsadasAsync_CuentaActividadesEIgnoraAtracciones()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ReporteRepository(context);

        // Act
        var resultado = (await repositorio.GetActividadesMasUsadasAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);

        var catedral = Assert.Single(resultado, r => r.Nombre == "Tour Catedral");
        Assert.Equal("Cultural", catedral.Categoria);
        Assert.Equal("Medio", catedral.Esfuerzo);
        Assert.Equal(3, catedral.Cantidad); // itin 1, 2 y 3

        var escalada = Assert.Single(resultado, r => r.Nombre == "Escalada");
        Assert.Equal("Aventura", escalada.Categoria);
        Assert.Equal("Alto", escalada.Esfuerzo);
        Assert.Equal(1, escalada.Cantidad); // solo itin 1

        Assert.DoesNotContain(resultado, r => r.Nombre == "Estatua");
    }

    [Fact]
    public async Task GetItinerariosValidadosByJefeIdAsync_DevuelveLasValidacionesDelJefe()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ReporteRepository(context);

        // Act
        var resultado = (await repositorio.GetItinerariosValidadosByJefeIdAsync(2)).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);

        var aprobado = Assert.Single(resultado, r => r.ItinerarioID == 1);
        Assert.Equal("Ruta Automática 1", aprobado.NombreItinerario);
        Assert.Equal(new DateTime(2026, 1, 10), aprobado.FechaValidacion);
        Assert.Equal("Todo correcto", aprobado.Observaciones);
        Assert.Equal("Aprobado", aprobado.EstadoValidacion);

        var rechazado = Assert.Single(resultado, r => r.ItinerarioID == 2);
        Assert.Equal("Rechazado", rechazado.EstadoValidacion);
    }

    [Fact]
    public async Task GetSatisfaccionPorEsfuerzoAsync_AgrupaPorActividadYCalculaPromedios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ReporteRepository(context);

        // Act
        var resultado = (await repositorio.GetSatisfaccionPorEsfuerzoAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);

        var medio = Assert.Single(resultado, r => r.NombreActividad == "Tour Catedral");
        Assert.Equal("Medio", medio.Esfuerzo);
        Assert.Equal(4.5, medio.Promedio); // (5 + 4) / 2
        Assert.Equal(2, medio.Total);

        var alto = Assert.Single(resultado, r => r.NombreActividad == "Escalada");
        Assert.Equal("Alto", alto.Esfuerzo);
        Assert.Equal(3.0, alto.Promedio);
        Assert.Equal(1, alto.Total);
    }

    [Fact]
    public async Task GetComparacionPaquetesAsync_AgrupaPorPaqueteYCalculaDistribuciones()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ReporteRepository(context);

        // Act
        var resultado = (await repositorio.GetComparacionPaquetesAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);

        var pack1 = Assert.Single(resultado, r => r.Paquete == "Pack 1");
        Assert.Equal(2, pack1.TotalItinerarios);
        Assert.Equal(4, pack1.TotalParadas);
        Assert.Equal(3, pack1.DistribucionCategorias["Cultural"]);
        Assert.Equal(1, pack1.DistribucionCategorias["Aventura"]);
        Assert.Equal(2, pack1.DistribucionEsfuerzo["Medio"]);
        Assert.Equal(1, pack1.DistribucionEsfuerzo["Alto"]);

        var pack2 = Assert.Single(resultado, r => r.Paquete == "Pack 2");
        Assert.Equal(1, pack2.TotalItinerarios);
        Assert.Equal(1, pack2.TotalParadas);
        Assert.Equal(1, pack2.DistribucionCategorias["Cultural"]);
        Assert.Equal(1, pack2.DistribucionEsfuerzo["Medio"]);
    }

    [Fact]
    public async Task GetComparacionPaquetesAsync_ConPaqueteSinItinerarios_DevuelveCeros()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        context.PaquetesTuristicos.Add(new PaqueteTuristico
        {
            PaqueteID = 3,
            Nombre = "Pack Vacío",
            Destino = "Ninguno"
        });
        await context.SaveChangesAsync();
        var repositorio = new ReporteRepository(context);

        // Act
        var resultado = (await repositorio.GetComparacionPaquetesAsync())
            .Single(r => r.Paquete == "Pack Vacío");

        // Assert
        Assert.Equal(0, resultado.TotalItinerarios);
        Assert.Equal(0, resultado.TotalParadas);
        Assert.Empty(resultado.DistribucionCategorias);
        Assert.Empty(resultado.DistribucionEsfuerzo);
    }

    [Fact]
    public async Task GetCorrelacionEsfuerzoValoracionAsync_CalculaElPromedioPorPaqueteYEsfuerzo()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ReporteRepository(context);

        // Act
        var resultado = (await repositorio.GetCorrelacionEsfuerzoValoracionAsync()).ToList();

        // Assert
        Assert.NotEmpty(resultado);
        // Las tres valoraciones del itinerario 1 puntúan 5, 3 y 4.
        Assert.All(resultado, r =>
        {
            Assert.Equal(4.0, r.PromedioValoracion);
            Assert.True(r.TotalValoraciones > 0);
            Assert.False(string.IsNullOrWhiteSpace(r.NombrePaquete));
            Assert.False(string.IsNullOrWhiteSpace(r.NivelEsfuerzo));
        });
    }

    [Fact]
    public async Task GetTop10ActividadesAbandonoAsync_OrdenaPorTasaDeAbandono()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ReporteRepository(context);

        // Act
        var resultado = (await repositorio.GetTop10ActividadesAbandonoAsync()).ToList();

        // Assert
        Assert.NotEmpty(resultado);
        Assert.True(resultado.Count <= 10);

        var escalada = resultado[0];
        Assert.Equal("Escalada", escalada.NombreActividad);
        Assert.Equal("Guía 1", escalada.NombreGuia);
        Assert.Equal(100.0, escalada.TasaAbandono);
        Assert.Equal(1, escalada.TotalVisitas);
        Assert.Equal(1, escalada.VisitasAbandonadas);
    }

    [Fact]
    public async Task GetComparacionModificacionesGrupoAsync_ComparaAlTuristaConSuGrupo()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ReporteRepository(context);

        // Act
        var resultado = (await repositorio.GetComparacionModificacionesGrupoAsync()).ToList();

        // Assert
        var unico = Assert.Single(resultado);
        Assert.Equal(10, unico.TuristaID);
        Assert.Equal("Ana", unico.TuristaNombre);
        Assert.Equal("Pack 1", unico.PaqueteNombre);
        Assert.Equal(5.0, unico.PromedioTuristaModificado);
        Assert.Equal(4.0, unico.PromedioGrupo); // solo Luis puntuó con 4
    }
}
