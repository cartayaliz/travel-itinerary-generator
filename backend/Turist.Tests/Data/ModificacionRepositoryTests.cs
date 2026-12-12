using Microsoft.EntityFrameworkCore;
using Turist.Data.Repositories;
using Turist.Domain.Enums;
using Turist.Domain.Models;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Data;

public class ModificacionRepositoryTests
{
    private static Modificacion CrearModificacion(
        int id,
        int turistaId = 10,
        int itinerarioId = 1,
        DateTime? fechaSolicitud = null,
        EstadoModificacion estado = EstadoModificacion.Pendiente) =>
        new()
        {
            ModificacionID = id,
            TuristaID = turistaId,
            ItinerarioID = itinerarioId,
            FechaSolicitud = fechaSolicitud ?? new DateTime(2026, 1, 13),
            Estado = estado,
            Resultado = "Cambio solicitado"
        };

    // ==========================================
    // CRUD
    // ==========================================

    [Fact]
    public async Task GetAllAsync_DevuelveTodasLasModificaciones()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ModificacionRepository(context);

        // Act
        var resultado = (await repositorio.GetAllAsync()).ToList();

        // Assert
        var unica = Assert.Single(resultado);
        Assert.Equal(1, unica.ModificacionID);
        Assert.Equal(EstadoModificacion.Pendiente, unica.Estado);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveLaModificacion()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ModificacionRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(1);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(10, resultado.TuristaID);
        Assert.Equal(1, resultado.ItinerarioID);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ModificacionRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(99);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task AddAsync_PersisteLaModificacion()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ModificacionRepository(context);
        var nueva = CrearModificacion(100, turistaId: 11);

        // Act
        await repositorio.AddAsync(nueva);

        // Assert
        var guardada = await context.Modificaciones.FindAsync(100);
        Assert.NotNull(guardada);
        Assert.Equal(11, guardada.TuristaID);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ModificacionRepository(context);
        var modificacion = await repositorio.GetByIdAsync(1);

        // Act
        modificacion!.Estado = EstadoModificacion.Aprobada;
        modificacion.FechaRespuesta = new DateTime(2026, 1, 14);
        await repositorio.UpdateAsync(modificacion);

        // Assert
        context.ChangeTracker.Clear();
        var recargada = await context.Modificaciones.FindAsync(1);
        Assert.Equal(EstadoModificacion.Aprobada, recargada!.Estado);
        Assert.Equal(new DateTime(2026, 1, 14), recargada.FechaRespuesta);
    }

    [Fact]
    public async Task DeleteAsync_EliminaLaModificacion()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ModificacionRepository(context);
        var modificacion = CrearModificacion(100);
        context.Modificaciones.Add(modificacion);
        await context.SaveChangesAsync();

        // Act
        await repositorio.DeleteAsync(modificacion);

        // Assert
        Assert.Null(await context.Modificaciones.FindAsync(100));
        Assert.Equal(1, await context.Modificaciones.CountAsync());
    }

    // ==========================================
    // Consultas por turista y guía
    // ==========================================

    [Fact]
    public async Task GetByTuristaIdAsync_DevuelveSusSolicitudesOrdenadasPorFechaDescendente()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        context.Modificaciones.Add(CrearModificacion(
            2,
            turistaId: 10,
            fechaSolicitud: new DateTime(2026, 2, 1)));
        await context.SaveChangesAsync();
        var repositorio = new ModificacionRepository(context);

        // Act
        var resultado = (await repositorio.GetByTuristaIdAsync(10)).ToList();

        // Assert
        Assert.Equal([2, 1], resultado.Select(m => m.ModificacionID));
        Assert.All(resultado, m => Assert.Equal(10, m.TuristaID));
    }

    [Fact]
    public async Task GetByTuristaIdAsync_CuandoNoTieneSolicitudes_DevuelveVacio()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ModificacionRepository(context);

        // Act
        var resultado = await repositorio.GetByTuristaIdAsync(99);

        // Assert
        Assert.Empty(resultado);
    }

    [Fact]
    public async Task GetByGuiaIdAsync_DevuelveLasSolicitudesDeSusItinerarios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        context.Modificaciones.Add(CrearModificacion(
            2,
            turistaId: 11,
            fechaSolicitud: new DateTime(2026, 2, 1)));
        await context.SaveChangesAsync();
        var repositorio = new ModificacionRepository(context);

        // Act
        var resultado = (await repositorio.GetByGuiaIdAsync(1)).ToList();

        // Assert
        Assert.Equal([2, 1], resultado.Select(m => m.ModificacionID));
        Assert.All(resultado, m =>
        {
            Assert.NotNull(m.Itinerario);
            Assert.Equal(1, m.Itinerario.GuiaID);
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
        context.Modificaciones.Add(CrearModificacion(
            100,
            turistaId: 10,
            itinerarioId: 4));
        await context.SaveChangesAsync();
        var repositorio = new ModificacionRepository(context);

        // Act
        var delGuia1 = (await repositorio.GetByGuiaIdAsync(1)).ToList();
        var delGuia2 = (await repositorio.GetByGuiaIdAsync(20)).ToList();

        // Assert
        var unica = Assert.Single(delGuia1);
        Assert.Equal(1, unica.ModificacionID);

        var ajena = Assert.Single(delGuia2);
        Assert.Equal(100, ajena.ModificacionID);
        Assert.Equal(4, ajena.ItinerarioID);
    }
}
