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
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GrupoRepository(context);

        var resultado = (await repositorio.GetAllAsync()).ToList();

        var unico = Assert.Single(resultado);
        Assert.Equal(1, unico.GrupoID);
        Assert.Equal("Familia", unico.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElGrupo()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GrupoRepository(context);

        var resultado = await repositorio.GetByIdAsync(1);

        Assert.NotNull(resultado);
        Assert.Equal("Familia", resultado.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_DevuelveNull()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GrupoRepository(context);

        var resultado = await repositorio.GetByIdAsync(99);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task ExistsByNameAsync_IgnoraMayusculasYEspaciosYPermiteExcluirElGrupoActual()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GrupoRepository(context);

        Assert.True(await repositorio.ExistsByNameAsync("  familia  "));
        Assert.False(await repositorio.ExistsByNameAsync(" familia ", excluirId: 1));
        Assert.False(await repositorio.ExistsByNameAsync("Amigos"));
    }

    [Fact]
    public async Task AddAsync_PersisteElGrupo()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GrupoRepository(context);

        await repositorio.AddAsync(new Grupo { GrupoID = 100, Nombre = "Compañeros" });

        var guardado = await context.Grupos.FindAsync(100);
        Assert.NotNull(guardado);
        Assert.Equal("Compañeros", guardado.Nombre);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GrupoRepository(context);
        var grupo = await repositorio.GetByIdAsync(1);

        grupo!.Nombre = "Familia Ampliada";
        await repositorio.UpdateAsync(grupo);

        context.ChangeTracker.Clear();
        var recargado = await context.Grupos.FindAsync(1);
        Assert.Equal("Familia Ampliada", recargado!.Nombre);
    }

    [Fact]
    public async Task DeleteAsync_EliminaElGrupo()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GrupoRepository(context);
        context.Grupos.Add(new Grupo { GrupoID = 100, Nombre = "Temporal" });
        await context.SaveChangesAsync();
        var temporal = await repositorio.GetByIdAsync(100);

        await repositorio.DeleteAsync(temporal!);

        Assert.Null(await context.Grupos.FindAsync(100));
        Assert.Equal(1, await context.Grupos.CountAsync());
    }
}
