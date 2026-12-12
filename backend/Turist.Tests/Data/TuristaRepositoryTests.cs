using Microsoft.EntityFrameworkCore;
using Turist.Data.Repositories;
using Turist.Domain.Models;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Data;

public class TuristaRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_SoloDevuelveTuristas()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);

        // Act
        var resultado = (await repositorio.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.All(resultado, u => Assert.IsType<Turista>(u));
        Assert.Contains(resultado, u => u.UsuarioID == 10 && u.Nombre == "Ana");
    }

    [Fact]
    public async Task GetByIdAsync_CuandoEsTurista_DevuelveElTurista()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(11);

        // Assert
        var turista = Assert.IsType<Turista>(resultado);
        Assert.Equal("Luis", turista.Nombre);
        Assert.Equal(28, turista.Edad);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoEsTurista_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(1);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task AddAsync_PersisteElTurista()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);
        var nuevo = new Turista
        {
            UsuarioID = 100,
            Nombre = "Nuevo",
            UserName = "nuevo",
            Edad = 22,
            GrupoID = 1
        };

        // Act
        await repositorio.AddAsync(nuevo);

        // Assert
        var guardado = Assert.IsType<Turista>(await context.Usuarios.FindAsync(100));
        Assert.Equal("Nuevo", guardado.Nombre);
        Assert.Equal(1, guardado.GrupoID);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);
        var turista = Assert.IsType<Turista>(await repositorio.GetByIdAsync(10));

        // Act
        turista.Edad = 31;
        await repositorio.UpdateAsync(turista);

        // Assert
        context.ChangeTracker.Clear();
        var recargado = await context.Turistas.FindAsync(10);
        Assert.Equal(31, recargado!.Edad);
    }

    [Fact]
    public async Task DeleteAsync_EliminaElTurista()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);
        var temporal = new Turista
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
        Assert.Equal(2, await context.Turistas.CountAsync());
    }

    [Fact]
    public async Task LimpiarPaquetesAsync_SoloEliminaLosDelTuristaIndicado()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        context.Turista_Paquetes.AddRange(
            new Turista_Paquete { TuristaID = 10, PaqueteID = 1 },
            new Turista_Paquete { TuristaID = 10, PaqueteID = 2 },
            new Turista_Paquete { TuristaID = 11, PaqueteID = 1 });
        await context.SaveChangesAsync();
        var repositorio = new TuristaRepository(context);

        // Act
        await repositorio.LimpiarPaquetesAsync(10);

        // Assert
        Assert.False(await context.Turista_Paquetes.AnyAsync(tp => tp.TuristaID == 10));
        var restante = Assert.Single(await context.Turista_Paquetes.ToListAsync());
        Assert.Equal(11, restante.TuristaID);
    }

    [Fact]
    public async Task AsignarPaquetesAsync_AgregaLosPaquetesIndicados()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);

        // Act
        await repositorio.AsignarPaquetesAsync(
        [
            new Turista_Paquete { TuristaID = 10, PaqueteID = 1 },
            new Turista_Paquete { TuristaID = 10, PaqueteID = 2 }
        ]);

        // Assert
        var paquetes = await context.Turista_Paquetes
            .Where(tp => tp.TuristaID == 10)
            .Select(tp => tp.PaqueteID)
            .OrderBy(id => id)
            .ToListAsync();
        Assert.Equal([1, 2], paquetes);
    }
}
