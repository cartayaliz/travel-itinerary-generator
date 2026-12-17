using Microsoft.EntityFrameworkCore;
using Turist.Data.Repositories;
using Turist.Domain.Enums;
using Turist.Domain.Models;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Data;

public class VisitaRepositoryTests
{
    private static Visita CrearVisita(
        int id,
        int turistaId,
        int itinerarioId = 1,
        int paradaId = 1,
        DateTime? fecha = null,
        EstadoVisita estado = EstadoVisita.Completada) =>
        new()
        {
            VisitaID = id,
            TuristaID = turistaId,
            ItinerarioID = itinerarioId,
            ParadaID = paradaId,
            Fecha = fecha ?? new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc),
            Estado = estado
        };

    // ==========================================
    // CRUD
    // ==========================================

    [Fact]
    public async Task GetAllAsync_DevuelveTodasLasVisitas()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new VisitaRepository(context);

        // Act
        var resultado = (await repositorio.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(3, resultado.Count);
        Assert.Contains(resultado, v => v.VisitaID == 1 && v.Estado == EstadoVisita.Completada);
        Assert.Contains(resultado, v => v.VisitaID == 2 && v.Estado == EstadoVisita.Abandonada);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveLaVisita()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new VisitaRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(3);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(11, resultado.TuristaID);
        Assert.Equal(1, resultado.ParadaID);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new VisitaRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(99);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task AddAsync_PersisteLaVisita()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new VisitaRepository(context);
        var nueva = CrearVisita(100, turistaId: 10, paradaId: 3);

        // Act
        await repositorio.AddAsync(nueva);

        // Assert
        var guardada = await context.Visitas.FindAsync(100);
        Assert.NotNull(guardada);
        Assert.Equal(10, guardada.TuristaID);
        Assert.Equal(3, guardada.ParadaID);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new VisitaRepository(context);
        var visita = await repositorio.GetByIdAsync(1);

        // Act
        visita!.Estado = EstadoVisita.Abandonada;
        await repositorio.UpdateAsync(visita);

        // Assert
        context.ChangeTracker.Clear();
        var recargada = await context.Visitas.FindAsync(1);
        Assert.Equal(EstadoVisita.Abandonada, recargada!.Estado);
    }

    [Fact]
    public async Task DeleteAsync_EliminaLaVisita()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new VisitaRepository(context);
        var visita = CrearVisita(100, turistaId: 10);
        context.Visitas.Add(visita);
        await context.SaveChangesAsync();

        // Act
        await repositorio.DeleteAsync(visita);

        // Assert
        Assert.Null(await context.Visitas.FindAsync(100));
        Assert.Equal(3, await context.Visitas.CountAsync());
    }

    // ==========================================
    // Consultas
    // ==========================================

    [Theory]
    [InlineData(1, 10, 1, true)]
    [InlineData(1, 10, 2, true)]
    [InlineData(1, 10, 3, false)]
    [InlineData(1, 99, 1, false)]
    public async Task ExisteVisitaAsync_CompruebaLaCombinacionCompleta(
        int itinerarioId,
        int turistaId,
        int paradaId,
        bool esperado)
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new VisitaRepository(context);

        // Act
        var resultado = await repositorio.ExisteVisitaAsync(itinerarioId, turistaId, paradaId);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public async Task GetByTuristaIdAsync_DevuelveSusVisitasOrdenadasPorFechaDescendente()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new VisitaRepository(context);

        // Act
        var resultado = (await repositorio.GetByTuristaIdAsync(10)).ToList();

        // Assert
        Assert.Equal([2, 1], resultado.Select(v => v.VisitaID));
    }

    [Fact]
    public async Task GetByTuristaIdAsync_CuandoNoTieneVisitas_DevuelveVacio()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new VisitaRepository(context);

        // Act
        var resultado = await repositorio.GetByTuristaIdAsync(99);

        // Assert
        Assert.Empty(resultado);
    }

    [Fact]
    public async Task GetByGuiaIdAsync_DevuelveLasVisitasDeSusItinerarios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new VisitaRepository(context);

        // Act
        var resultado = (await repositorio.GetByGuiaIdAsync(1)).ToList();

        // Assert
        Assert.Equal([2, 3, 1], resultado.Select(v => v.VisitaID));
        Assert.All(resultado, v =>
        {
            Assert.NotNull(v.Itinerario);
            Assert.Equal(1, v.Itinerario.GuiaID);
        });
    }

    [Fact]
    public async Task GetByGuiaIdAsync_ExcluyeLosItinerariosDeOtrosGuias()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var otroGuia = new GuiaTuristico { UsuarioID = 20, Nombre = "Guía 2", UserName = "guia2" };
        var otroItinerario = new Itinerario
        {
            ItinerarioID = 4,
            Nombre = "Ruta de otro guía",
            GuiaID = 20,
            Guia = otroGuia,
            FechaCreacion = new DateTime(2026, 1, 1)
        };
        context.Usuarios.Add(otroGuia);
        context.Itinerarios.Add(otroItinerario);
        context.Visitas.Add(CrearVisita(100, turistaId: 10, itinerarioId: 4, fecha: new DateTime(2026, 1, 2, 8, 0, 0, DateTimeKind.Utc)));
        await context.SaveChangesAsync();
        var repositorio = new VisitaRepository(context);

        // Act
        var delGuia1 = (await repositorio.GetByGuiaIdAsync(1)).ToList();
        var delGuia2 = (await repositorio.GetByGuiaIdAsync(20)).ToList();

        // Assert
        Assert.Equal(3, delGuia1.Count);
        var unica = Assert.Single(delGuia2);
        Assert.Equal(100, unica.VisitaID);
        Assert.Equal(4, unica.ItinerarioID);
    }
}
