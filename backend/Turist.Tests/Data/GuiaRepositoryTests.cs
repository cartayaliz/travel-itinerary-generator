using Microsoft.EntityFrameworkCore;
using Turist.Data.Repositories;
using Turist.Domain.Models;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Data;

public class GuiaRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_SoloDevuelveGuias()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GuiaRepository(context);

        // Act
        var resultado = (await repositorio.GetAllAsync()).ToList();

        // Assert
        var unico = Assert.Single(resultado);
        Assert.IsType<GuiaTuristico>(unico);
        Assert.Equal(1, unico.UsuarioID);
        Assert.Equal("Guía 1", unico.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoEsGuia_DevuelveElGuia()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GuiaRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(1);

        // Assert
        var guia = Assert.IsType<GuiaTuristico>(resultado);
        Assert.Equal("General", guia.Especialidad);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoEsGuia_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GuiaRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(10);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task AddAsync_PersisteElGuia()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GuiaRepository(context);
        var nuevo = new GuiaTuristico
        {
            UsuarioID = 100,
            Nombre = "Guía Nuevo",
            UserName = "guia_nuevo",
            Especialidad = "Aventura"
        };

        // Act
        await repositorio.AddAsync(nuevo);

        // Assert
        var guardado = Assert.IsType<GuiaTuristico>(await context.Usuarios.FindAsync(100));
        Assert.Equal("Aventura", guardado.Especialidad);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GuiaRepository(context);
        var guia = await repositorio.GetByIdAsync(1);

        // Act
        ((GuiaTuristico)guia!).Especialidad = "Gastronomía";
        await repositorio.UpdateAsync(guia!);

        // Assert
        context.ChangeTracker.Clear();
        var recargado = await context.GuiasTuristicos.FindAsync(1);
        Assert.Equal("Gastronomía", recargado!.Especialidad);
    }

    [Fact]
    public async Task DeleteAsync_EliminaElGuia()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GuiaRepository(context);
        var temporal = new GuiaTuristico
        {
            UsuarioID = 100,
            Nombre = "Temporal",
            UserName = "temporal"
        };
        context.Usuarios.Add(temporal);
        await context.SaveChangesAsync();

        // Act
        await repositorio.DeleteAsync(temporal);

        // Assert
        Assert.Null(await context.Usuarios.FindAsync(100));
        Assert.Equal(1, await context.GuiasTuristicos.CountAsync());
    }

    [Fact]
    public async Task LimpiarPaquetesAutorizadosAsync_EliminaLasAutorizacionesDelGuia()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        context.Guia_Paquetes.AddRange(
            new Guia_Paquete { GuiaID = 1, PaqueteID = 1 },
            new Guia_Paquete { GuiaID = 1, PaqueteID = 2 });
        await context.SaveChangesAsync();
        var repositorio = new GuiaRepository(context);

        // Act
        await repositorio.LimpiarPaquetesAutorizadosAsync(1);

        // Assert
        Assert.False(await context.Guia_Paquetes.AnyAsync(gp => gp.GuiaID == 1));
    }

    [Fact]
    public async Task AsignarPaquetesAutorizadosAsync_AgregaLasAutorizaciones()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new GuiaRepository(context);

        // Act
        await repositorio.AsignarPaquetesAutorizadosAsync(
        [
            new Guia_Paquete { GuiaID = 1, PaqueteID = 1 },
            new Guia_Paquete { GuiaID = 1, PaqueteID = 2 }
        ]);

        // Assert
        var paquetes = await context.Guia_Paquetes
            .Where(gp => gp.GuiaID == 1)
            .Select(gp => gp.PaqueteID)
            .OrderBy(id => id)
            .ToListAsync();
        Assert.Equal([1, 2], paquetes);
    }

    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(1, 2, false)]
    [InlineData(2, 1, false)]
    public async Task IsAuthorizedForPackageAsync_IndicaSiElGuiaTieneElPaquete(
        int guiaId,
        int paqueteId,
        bool esperado)
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        context.Guia_Paquetes.Add(new Guia_Paquete { GuiaID = 1, PaqueteID = 1 });
        await context.SaveChangesAsync();
        var repositorio = new GuiaRepository(context);

        // Act
        var resultado = await repositorio.IsAuthorizedForPackageAsync(guiaId, paqueteId);

        // Assert
        Assert.Equal(esperado, resultado);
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
        var repositorio = new GuiaRepository(context);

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
        var repositorio = new GuiaRepository(context);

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
        var repositorio = new GuiaRepository(context);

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
        var repositorio = new GuiaRepository(context);

        // Act
        var resultado = await repositorio.ObtenerIdsAutorizadosParaGuiaAsync(1, [1, 1, 1]);

        // Assert
        Assert.Equal([1], resultado);
    }
}
