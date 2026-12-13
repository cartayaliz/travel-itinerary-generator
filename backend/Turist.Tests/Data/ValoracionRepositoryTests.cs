using Microsoft.EntityFrameworkCore;
using Turist.Data.Repositories;
using Turist.Domain.Models;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Data;

public class ValoracionRepositoryTests
{
    private static Valoracion CrearValoracion(
        int id,
        int turistaId,
        int? itinerarioId = 1,
        int? visitaId = null,
        int puntuacion = 5,
        DateTime? fecha = null) =>
        new()
        {
            ValoracionID = id,
            Puntuacion = puntuacion,
            TuristaID = turistaId,
            ItinerarioID = itinerarioId,
            VisitaID = visitaId,
            Fecha = fecha ?? new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc),
            Comentario = $"Valoración {id}"
        };

    // ==========================================
    // CRUD
    // ==========================================

    [Fact]
    public async Task GetAllAsync_DevuelveTodasLasValoraciones()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);

        // Act
        var resultado = (await repositorio.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(3, resultado.Count);
        Assert.Contains(resultado, v => v.ValoracionID == 1 && v.Puntuacion == 5);
        Assert.Contains(resultado, v => v.ValoracionID == 3 && v.TuristaID == 11);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveLaValoracion()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(2);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(3, resultado.Puntuacion);
        Assert.Equal(2, resultado.VisitaID);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(99);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task AddAsync_PersisteLaValoracion()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);
        var nueva = CrearValoracion(100, turistaId: 11, itinerarioId: null, visitaId: 3, puntuacion: 4);

        // Act
        await repositorio.AddAsync(nueva);

        // Assert
        var guardada = await context.Valoraciones.FindAsync(100);
        Assert.NotNull(guardada);
        Assert.Equal(4, guardada.Puntuacion);
        Assert.Equal(3, guardada.VisitaID);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);
        var valoracion = await repositorio.GetByIdAsync(1);

        // Act
        valoracion!.Comentario = "Actualizado";
        valoracion.Puntuacion = 2;
        await repositorio.UpdateAsync(valoracion);

        // Assert
        context.ChangeTracker.Clear();
        var recargada = await context.Valoraciones.FindAsync(1);
        Assert.Equal("Actualizado", recargada!.Comentario);
        Assert.Equal(2, recargada.Puntuacion);
    }

    [Fact]
    public async Task DeleteAsync_EliminaLaValoracion()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);
        var valoracion = CrearValoracion(100, turistaId: 11);
        context.Valoraciones.Add(valoracion);
        await context.SaveChangesAsync();

        // Act
        await repositorio.DeleteAsync(valoracion);

        // Assert
        Assert.Null(await context.Valoraciones.FindAsync(100));
        Assert.Equal(3, await context.Valoraciones.CountAsync());
    }

    // ==========================================
    // Consultas por visita e itinerario
    // ==========================================

    [Theory]
    [InlineData(10, 1, true)]
    [InlineData(10, 2, true)]
    [InlineData(10, 3, false)]
    [InlineData(99, 1, false)]
    public async Task ExisteValoracionDeVisitaAsync_CompruebaTuristaYVisita(
        int turistaId,
        int visitaId,
        bool esperado)
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);

        // Act
        var resultado = await repositorio.ExisteValoracionDeVisitaAsync(turistaId, visitaId);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Theory]
    [InlineData(10, 1, true)]
    [InlineData(11, 1, true)]
    [InlineData(10, 2, false)]
    [InlineData(99, 1, false)]
    public async Task ExisteValoracionDeItinerarioAsync_CompruebaTuristaEItinerario(
        int turistaId,
        int itinerarioId,
        bool esperado)
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);

        // Act
        var resultado = await repositorio.ExisteValoracionDeItinerarioAsync(turistaId, itinerarioId);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public async Task GetByVisitaAndTuristaAsync_CuandoExiste_DevuelveLaValoracion()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);

        // Act
        var resultado = await repositorio.GetByVisitaAndTuristaAsync(10, 2);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.ValoracionID);
        Assert.Equal(3, resultado.Puntuacion);
    }

    [Fact]
    public async Task GetByVisitaAndTuristaAsync_CuandoNoExiste_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);

        // Act
        var resultado = await repositorio.GetByVisitaAndTuristaAsync(11, 1);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task GetByItinerarioAndTuristaAsync_CuandoExiste_DevuelveLaValoracion()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);

        // Act
        var resultado = await repositorio.GetByItinerarioAndTuristaAsync(10, 1);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(10, resultado.TuristaID);
        Assert.Equal(1, resultado.ItinerarioID);
    }

    [Fact]
    public async Task GetByItinerarioAndTuristaAsync_CuandoNoExiste_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);

        // Act
        var resultado = await repositorio.GetByItinerarioAndTuristaAsync(10, 99);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task GetByTuristaIdAsync_DevuelveSusValoracionesOrdenadasPorFechaDescendente()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);

        // Act
        var resultado = (await repositorio.GetByTuristaIdAsync(10)).ToList();

        // Assert
        Assert.Equal([2, 1], resultado.Select(v => v.ValoracionID));
        Assert.All(resultado, v => Assert.Equal(10, v.TuristaID));
    }

    [Fact]
    public async Task GetByTuristaIdAsync_CuandoNoTieneValoraciones_DevuelveVacio()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValoracionRepository(context);

        // Act
        var resultado = await repositorio.GetByTuristaIdAsync(99);

        // Assert
        Assert.Empty(resultado);
    }
}
