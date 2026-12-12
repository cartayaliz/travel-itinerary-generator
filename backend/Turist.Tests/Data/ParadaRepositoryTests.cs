using Microsoft.EntityFrameworkCore;
using Turist.Data.Repositories;
using Turist.Domain.Enums;
using Turist.Domain.Models;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Data;

public class ParadaRepositoryTests
{
    private static Actividad CrearActividad(int id, string nombre, int categoriaId = 1) =>
        new()
        {
            ParadaID = id,
            Nombre = nombre,
            CategoriaID = categoriaId,
            GuiaID = 1,
            Tipo = TipoActividad.Visita,
            NivelEsfuerzo = NivelEsfuerzo.Bajo,
            HoraInicio = new TimeOnly(9, 0),
            DuracionMinutos = 60
        };

    [Fact]
    public async Task GetAllAsync_DevuelveAtraccionesYActividades()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ParadaRepository(context);

        // Act
        var resultado = (await repositorio.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(3, resultado.Count);
        Assert.Equal(2, resultado.OfType<Actividad>().Count());
        Assert.Single(resultado.OfType<Atraccion>());
    }

    [Fact]
    public async Task GetByIdAsync_CuandoEsActividad_DevuelveElSubtipo()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ParadaRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(1);

        // Assert
        var actividad = Assert.IsType<Actividad>(resultado);
        Assert.Equal("Tour Catedral", actividad.Nombre);
        Assert.Equal(NivelEsfuerzo.Medio, actividad.NivelEsfuerzo);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoEsAtraccion_DevuelveElSubtipo()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ParadaRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(3);

        // Assert
        var atraccion = Assert.IsType<Atraccion>(resultado);
        Assert.Equal("Estatua", atraccion.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ParadaRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(99);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task AddAsync_PersisteLaActividadConSusCampos()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ParadaRepository(context);
        var nueva = CrearActividad(100, "Nueva Actividad");

        // Act
        await repositorio.AddAsync(nueva);

        // Assert
        var guardada = Assert.IsType<Actividad>(await context.Paradas.FindAsync(100));
        Assert.Equal("Nueva Actividad", guardada.Nombre);
        Assert.Equal(TipoActividad.Visita, guardada.Tipo);
        Assert.Equal(60, guardada.DuracionMinutos);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ParadaRepository(context);
        var parada = await repositorio.GetByIdAsync(1);

        // Act
        parada!.Nombre = "Tour Catedral Actualizado";
        await repositorio.UpdateAsync(parada);

        // Assert
        context.ChangeTracker.Clear();
        var recargada = await context.Paradas.FindAsync(1);
        Assert.Equal("Tour Catedral Actualizado", recargada!.Nombre);
    }

    [Fact]
    public async Task DeleteAsync_EliminaLaParada()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ParadaRepository(context);
        var temporal = CrearActividad(100, "Actividad Temporal");
        context.Paradas.Add(temporal);
        await context.SaveChangesAsync();

        // Act
        await repositorio.DeleteAsync(temporal);

        // Assert
        Assert.Null(await context.Paradas.FindAsync(100));
        Assert.Equal(3, await context.Paradas.CountAsync());
    }

    [Fact]
    public async Task GetByCategoryAsync_FiltraPorCategoria()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ParadaRepository(context);

        // Act
        var cultural = (await repositorio.GetByCategoryAsync(1)).ToList();
        var aventura = (await repositorio.GetByCategoryAsync(2)).ToList();
        var inexistente = (await repositorio.GetByCategoryAsync(99)).ToList();

        // Assert
        Assert.Equal([1, 3], cultural.Select(p => p.ParadaID).OrderBy(id => id));
        var unica = Assert.Single(aventura);
        Assert.Equal(2, unica.ParadaID);
        Assert.Empty(inexistente);
    }
}
