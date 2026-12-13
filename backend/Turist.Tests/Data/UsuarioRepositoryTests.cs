using Microsoft.EntityFrameworkCore;
using Turist.Data.Repositories;
using Turist.Domain.Models;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Data;

public class UsuarioRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_DevuelveTodosLosUsuarios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new UsuarioRepository(context);

        // Act
        var resultado = (await repositorio.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(4, resultado.Count);
        Assert.Contains(resultado, u => u.UsuarioID == 1 && u is GuiaTuristico);
        Assert.Contains(resultado, u => u.UsuarioID == 2 && u is JefeOperaciones);
        Assert.Contains(resultado, u => u.UsuarioID == 10 && u is Turista);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElSubtipoCorrecto()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new UsuarioRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(10);

        // Assert
        var turista = Assert.IsType<Turista>(resultado);
        Assert.Equal("Ana", turista.Nombre);
        Assert.Equal(30, turista.Edad);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new UsuarioRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(99);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task AddAsync_PersisteElUsuario()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new UsuarioRepository(context);
        var nuevo = new Turista
        {
            UsuarioID = 100,
            Nombre = "Nuevo",
            UserName = "nuevo",
            Edad = 22
        };

        // Act
        await repositorio.AddAsync(nuevo);

        // Assert
        var guardado = await context.Usuarios.FindAsync(100);
        Assert.IsType<Turista>(guardado);
        Assert.Equal("Nuevo", guardado!.Nombre);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new UsuarioRepository(context);
        var usuario = await repositorio.GetByIdAsync(1);

        // Act
        usuario!.Nombre = "Guía Actualizado";
        await repositorio.UpdateAsync(usuario);

        // Assert
        context.ChangeTracker.Clear();
        var recargado = await context.Usuarios.FindAsync(1);
        Assert.Equal("Guía Actualizado", recargado!.Nombre);
    }

    [Fact]
    public async Task DeleteAsync_EliminaElUsuario()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new UsuarioRepository(context);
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
        Assert.Equal(4, await context.Usuarios.CountAsync());
    }
}
