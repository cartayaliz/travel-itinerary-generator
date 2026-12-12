using Microsoft.EntityFrameworkCore;
using Turist.Data.Repositories;
using Turist.Domain.Enums;
using Turist.Domain.Models;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Data;

public class ValidacionRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_DevuelveTodasLasValidaciones()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValidacionRepository(context);

        // Act
        var resultado = (await repositorio.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, v => v.ValidacionID == 1 && v.Estado == EstadoValidacion.Aprobado);
        Assert.Contains(resultado, v => v.ValidacionID == 2 && v.Estado == EstadoValidacion.Rechazado);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveLaValidacion()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValidacionRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(1);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal("Todo correcto", resultado.Observaciones);
        Assert.Equal(1, resultado.ItinerarioID);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValidacionRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(99);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task AddAsync_PersisteLaValidacion()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValidacionRepository(context);
        var nueva = new Validacion
        {
            ValidacionID = 100,
            ItinerarioID = 3,
            JefeID = 2,
            Estado = EstadoValidacion.RequiereAjustes,
            FechaValidacion = new DateTime(2026, 2, 1),
            Observaciones = "Revisar"
        };

        // Act
        await repositorio.AddAsync(nueva);

        // Assert
        var guardada = await context.Validaciones.FindAsync(100);
        Assert.NotNull(guardada);
        Assert.Equal(EstadoValidacion.RequiereAjustes, guardada.Estado);
        Assert.Equal(3, guardada.ItinerarioID);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValidacionRepository(context);
        var validacion = await repositorio.GetByIdAsync(2);

        // Act
        validacion!.Estado = EstadoValidacion.RequiereAjustes;
        validacion.Observaciones = "Ajustar presupuesto";
        await repositorio.UpdateAsync(validacion);

        // Assert
        context.ChangeTracker.Clear();
        var recargada = await context.Validaciones.FindAsync(2);
        Assert.Equal(EstadoValidacion.RequiereAjustes, recargada!.Estado);
        Assert.Equal("Ajustar presupuesto", recargada.Observaciones);
    }

    [Fact]
    public async Task DeleteAsync_EliminaLaValidacion()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ValidacionRepository(context);
        context.Validaciones.Add(new Validacion
        {
            ValidacionID = 100,
            ItinerarioID = 3,
            JefeID = 2,
            Estado = EstadoValidacion.Aprobado,
            FechaValidacion = new DateTime(2026, 2, 1)
        });
        await context.SaveChangesAsync();
        var temporal = await repositorio.GetByIdAsync(100);

        // Act
        await repositorio.DeleteAsync(temporal!);

        // Assert
        Assert.Null(await context.Validaciones.FindAsync(100));
        Assert.Equal(2, await context.Validaciones.CountAsync());
    }
}
