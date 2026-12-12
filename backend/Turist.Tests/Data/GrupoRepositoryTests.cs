using Microsoft.EntityFrameworkCore;
using Turist.Data.Repositories;
using Turist.Domain.Models;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Data;

public class GrupoRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_DevuelveTodosLosGrupos()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GrupoRepository(context);

        // Act
        var resultado = (await repositorio.GetAllAsync()).ToList();

        // Assert
        var unico = Assert.Single(resultado);
        Assert.Equal(1, unico.GrupoID);
        Assert.Equal("Familia", unico.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElGrupo()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GrupoRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(1);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal("Familia", resultado.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GrupoRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(99);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task AddAsync_PersisteElGrupo()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GrupoRepository(context);

        // Act
        await repositorio.AddAsync(new Grupo { GrupoID = 100, Nombre = "Compañeros" });

        // Assert
        var guardado = await context.Grupos.FindAsync(100);
        Assert.NotNull(guardado);
        Assert.Equal("Compañeros", guardado.Nombre);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GrupoRepository(context);
        var grupo = await repositorio.GetByIdAsync(1);

        // Act
        grupo!.Nombre = "Familia Ampliada";
        await repositorio.UpdateAsync(grupo);

        // Assert
        context.ChangeTracker.Clear();
        var recargado = await context.Grupos.FindAsync(1);
        Assert.Equal("Familia Ampliada", recargado!.Nombre);
    }

    [Fact]
    public async Task DeleteAsync_EliminaElGrupo()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GrupoRepository(context);
        context.Grupos.Add(new Grupo { GrupoID = 100, Nombre = "Temporal" });
        await context.SaveChangesAsync();
        var temporal = await repositorio.GetByIdAsync(100);

        // Act
        await repositorio.DeleteAsync(temporal!);

        // Assert
        Assert.Null(await context.Grupos.FindAsync(100));
        Assert.Equal(1, await context.Grupos.CountAsync());
    }
}
