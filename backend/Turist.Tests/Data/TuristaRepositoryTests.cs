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
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);

        var resultado = (await repositorio.GetAllAsync()).ToList();

        Assert.Equal(2, resultado.Count);
        Assert.All(resultado, u => Assert.IsType<Turista>(u));
        Assert.Contains(resultado, u => u.UsuarioID == 10 && u.Nombre == "Ana");
    }

    [Fact]
    public async Task GetByIdAsync_CuandoEsTurista_DevuelveElTurista()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);

        var resultado = await repositorio.GetByIdAsync(11);

        var turista = Assert.IsType<Turista>(resultado);
        Assert.Equal("Luis", turista.Nombre);
        Assert.Equal(28, turista.Edad);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoEsTurista_DevuelveNull()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);

        var resultado = await repositorio.GetByIdAsync(1);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task GetByGroupIdAsync_SoloDevuelveMiembrosDelGrupo()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);

        var resultado = (await repositorio.GetByGroupIdAsync(1)).ToList();

        Assert.Equal(new[] { 10, 11 }, resultado.Select(turista => turista.UsuarioID).OrderBy(id => id));
    }

    [Fact]
    public async Task GetByIdsAsync_SoloDevuelveTuristasSolicitados()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);

        var resultado = (await repositorio.GetByIdsAsync([11, 1, 10])).ToList();

        Assert.Equal(new[] { 10, 11 }, resultado.Select(turista => turista.UsuarioID).OrderBy(id => id));
    }

    [Fact]
    public async Task AddAsync_PersisteElTurista()
    {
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

        await repositorio.AddAsync(nuevo);

        var guardado = Assert.IsType<Turista>(await context.Usuarios.FindAsync(100));
        Assert.Equal("Nuevo", guardado.Nombre);
        Assert.Equal(1, guardado.GrupoID);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);
        var turista = Assert.IsType<Turista>(await repositorio.GetByIdAsync(10));

        turista.Edad = 31;
        await repositorio.UpdateAsync(turista);

        context.ChangeTracker.Clear();
        var recargado = await context.Turistas.FindAsync(10);
        Assert.Equal(31, recargado!.Edad);
    }

    [Fact]
    public async Task UpdateRangeAsync_PersisteLosCambiosEnLote()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);
        var turistas = (await repositorio.GetByIdsAsync([10, 11])).ToList();

        foreach (var turista in turistas)
            turista.GrupoID = null;

        await repositorio.UpdateRangeAsync(turistas);

        context.ChangeTracker.Clear();
        var sinGrupo = await context.Turistas
            .Where(turista => turista.UsuarioID == 10 || turista.UsuarioID == 11)
            .AllAsync(turista => turista.GrupoID == null);
        Assert.True(sinGrupo);
    }

    [Fact]
    public async Task DeleteAsync_EliminaElTurista()
    {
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

        await repositorio.DeleteAsync(temporal);

        Assert.Null(await context.Usuarios.FindAsync(100));
        Assert.Equal(2, await context.Turistas.CountAsync());
    }

    [Fact]
    public async Task LimpiarPaquetesAsync_SoloEliminaLosDelTuristaIndicado()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        context.Turista_Paquetes.AddRange(
            new Turista_Paquete { TuristaID = 10, PaqueteID = 1 },
            new Turista_Paquete { TuristaID = 10, PaqueteID = 2 },
            new Turista_Paquete { TuristaID = 11, PaqueteID = 1 });
        await context.SaveChangesAsync();
        var repositorio = new TuristaRepository(context);

        await repositorio.LimpiarPaquetesAsync(10);

        Assert.False(await context.Turista_Paquetes.AnyAsync(tp => tp.TuristaID == 10));
        var restante = Assert.Single(await context.Turista_Paquetes.ToListAsync());
        Assert.Equal(11, restante.TuristaID);
    }

    [Fact]
    public async Task AsignarPaquetesAsync_AgregaLosPaquetesIndicados()
    {
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new TuristaRepository(context);

        await repositorio.AsignarPaquetesAsync(
        [
            new Turista_Paquete { TuristaID = 10, PaqueteID = 1 },
            new Turista_Paquete { TuristaID = 10, PaqueteID = 2 }
        ]);

        var paquetes = await context.Turista_Paquetes
            .Where(tp => tp.TuristaID == 10)
            .Select(tp => tp.PaqueteID)
            .OrderBy(id => id)
            .ToListAsync();
        Assert.Equal(new[] { 1, 2 }, paquetes);
    }
}
