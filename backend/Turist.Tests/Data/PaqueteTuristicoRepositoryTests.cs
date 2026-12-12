using Microsoft.EntityFrameworkCore;
using Turist.Data.Repositories;
using Turist.Domain.Models;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Data;

public class PaqueteTuristicoRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_DevuelveTodosLosPaquetes()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new PaqueteTuristicoRepository(context);

        // Act
        var resultado = (await repositorio.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, p => p.PaqueteID == 1 && p.Destino == "La Habana");
        Assert.Contains(resultado, p => p.PaqueteID == 2 && p.Destino == "Viñales");
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElPaquete()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new PaqueteTuristicoRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(2);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal("Pack 2", resultado.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new PaqueteTuristicoRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(99);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task AddAsync_PersisteElPaquete()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new PaqueteTuristicoRepository(context);

        // Act
        await repositorio.AddAsync(new PaqueteTuristico
        {
            PaqueteID = 100,
            Nombre = "Pack 100",
            Destino = "Trinidad"
        });

        // Assert
        var guardado = await context.PaquetesTuristicos.FindAsync(100);
        Assert.NotNull(guardado);
        Assert.Equal("Trinidad", guardado.Destino);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new PaqueteTuristicoRepository(context);
        var paquete = await repositorio.GetByIdAsync(1);

        // Act
        paquete!.Nombre = "Pack Actualizado";
        paquete.Destino = "Varadero";
        await repositorio.UpdateAsync(paquete);

        // Assert
        context.ChangeTracker.Clear();
        var recargado = await context.PaquetesTuristicos.FindAsync(1);
        Assert.Equal("Pack Actualizado", recargado!.Nombre);
        Assert.Equal("Varadero", recargado.Destino);
    }

    [Fact]
    public async Task DeleteAsync_EliminaElPaquete()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new PaqueteTuristicoRepository(context);
        context.PaquetesTuristicos.Add(new PaqueteTuristico
        {
            PaqueteID = 100,
            Nombre = "Pack Temporal",
            Destino = "Temporal"
        });
        await context.SaveChangesAsync();
        var temporal = await repositorio.GetByIdAsync(100);

        // Act
        await repositorio.DeleteAsync(temporal!);

        // Assert
        Assert.Null(await context.PaquetesTuristicos.FindAsync(100));
        Assert.Equal(2, await context.PaquetesTuristicos.CountAsync());
    }

    [Fact]
    public async Task LimpiarCategoriasAsync_SoloEliminaLasDelPaqueteIndicado()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        context.Paquete_Categorias.AddRange(
            new Paquete_Categoria { PaqueteID = 1, CategoriaID = 1 },
            new Paquete_Categoria { PaqueteID = 1, CategoriaID = 2 },
            new Paquete_Categoria { PaqueteID = 2, CategoriaID = 1 });
        await context.SaveChangesAsync();
        var repositorio = new PaqueteTuristicoRepository(context);

        // Act
        await repositorio.LimpiarCategoriasAsync(1);

        // Assert
        Assert.False(await context.Paquete_Categorias.AnyAsync(pc => pc.PaqueteID == 1));
        var restante = Assert.Single(await context.Paquete_Categorias.ToListAsync());
        Assert.Equal(2, restante.PaqueteID);
    }

    [Fact]
    public async Task AsignarCategoriasAsync_AgregaLasCategoriasIndicadas()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new PaqueteTuristicoRepository(context);

        // Act
        await repositorio.AsignarCategoriasAsync(
        [
            new Paquete_Categoria { PaqueteID = 1, CategoriaID = 1 },
            new Paquete_Categoria { PaqueteID = 1, CategoriaID = 2 }
        ]);

        // Assert
        var categorias = await context.Paquete_Categorias
            .Where(pc => pc.PaqueteID == 1)
            .Select(pc => pc.CategoriaID)
            .OrderBy(id => id)
            .ToListAsync();
        Assert.Equal([1, 2], categorias);
    }

    [Fact]
    public async Task ObtenerIdsAutorizadosParaGuiaAsync_FiltraPorGuiaYSolicitados()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        context.Guia_Paquetes.AddRange(
            new Guia_Paquete { GuiaID = 1, PaqueteID = 1 },
            new Guia_Paquete { GuiaID = 1, PaqueteID = 2 },
            new Guia_Paquete { GuiaID = 2, PaqueteID = 2 });
        await context.SaveChangesAsync();
        var repositorio = new PaqueteTuristicoRepository(context);

        // Act
        var resultado = await repositorio.ObtenerIdsAutorizadosParaGuiaAsync(1, [1, 2, 3]);

        // Assert
        Assert.Equal([1, 2], resultado.OrderBy(id => id));
    }

    [Fact]
    public async Task ObtenerIdsAutorizadosParaGuiaAsync_ConListaVacia_DevuelveVacio()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        context.Guia_Paquetes.Add(new Guia_Paquete { GuiaID = 1, PaqueteID = 1 });
        await context.SaveChangesAsync();
        var repositorio = new PaqueteTuristicoRepository(context);

        // Act
        var resultado = await repositorio.ObtenerIdsAutorizadosParaGuiaAsync(1, []);

        // Assert
        Assert.Empty(resultado);
    }

    [Fact]
    public async Task ObtenerIdsAutorizadosParaGuiaAsync_ConListaNula_DevuelveVacio()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new PaqueteTuristicoRepository(context);

        // Act
        var resultado = await repositorio.ObtenerIdsAutorizadosParaGuiaAsync(1, null!);

        // Assert
        Assert.Empty(resultado);
    }

    [Fact]
    public async Task ObtenerIdsAutorizadosParaGuiaAsync_EliminaDuplicadosSolicitados()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        context.Guia_Paquetes.Add(new Guia_Paquete { GuiaID = 1, PaqueteID = 1 });
        await context.SaveChangesAsync();
        var repositorio = new PaqueteTuristicoRepository(context);

        // Act
        var resultado = await repositorio.ObtenerIdsAutorizadosParaGuiaAsync(1, [1, 1, 1]);

        // Assert
        Assert.Equal([1], resultado);
    }
}
