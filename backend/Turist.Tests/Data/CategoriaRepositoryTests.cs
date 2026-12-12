using Microsoft.EntityFrameworkCore;
using Turist.Data.Repositories;
using Turist.Domain.Models;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Data;

public class CategoriaRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_DevuelveTodasLasCategorias()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new CategoriaRepository(context);

        // Act
        var resultado = (await repositorio.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, c => c.CategoriaID == 1 && c.Nombre == "Cultural");
        Assert.Contains(resultado, c => c.CategoriaID == 2 && c.Nombre == "Aventura");
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveLaCategoria()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new CategoriaRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(2);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal("Aventura", resultado.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new CategoriaRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(99);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task AddAsync_PersisteLaCategoria()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new CategoriaRepository(context);

        // Act
        await repositorio.AddAsync(new Categoria { CategoriaID = 100, Nombre = "Gastronomía" });

        // Assert
        var guardada = await context.Categorias.FindAsync(100);
        Assert.NotNull(guardada);
        Assert.Equal("Gastronomía", guardada.Nombre);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new CategoriaRepository(context);
        var categoria = await repositorio.GetByIdAsync(1);

        // Act
        categoria!.Nombre = "Cultural y Patrimonio";
        await repositorio.UpdateAsync(categoria);

        // Assert
        context.ChangeTracker.Clear();
        var recargada = await context.Categorias.FindAsync(1);
        Assert.Equal("Cultural y Patrimonio", recargada!.Nombre);
    }

    [Fact]
    public async Task DeleteAsync_EliminaLaCategoria()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new CategoriaRepository(context);
        context.Categorias.Add(new Categoria { CategoriaID = 100, Nombre = "Temporal" });
        await context.SaveChangesAsync();
        var temporal = await repositorio.GetByIdAsync(100);

        // Act
        await repositorio.DeleteAsync(temporal!);

        // Assert
        Assert.Null(await context.Categorias.FindAsync(100));
        Assert.Equal(2, await context.Categorias.CountAsync());
    }
}
