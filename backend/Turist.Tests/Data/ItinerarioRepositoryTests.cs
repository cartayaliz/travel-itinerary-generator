using Microsoft.EntityFrameworkCore;
using Turist.Data.Repositories;
using Turist.Domain.Enums;
using Turist.Domain.Models;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Data;

public class ItinerarioRepositoryTests
{
    // ==========================================
    // CRUD
    // ==========================================

    [Fact]
    public async Task GetAllAsync_DevuelveTodosLosItinerarios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        var resultado = (await repositorio.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(3, resultado.Count);
        Assert.Contains(resultado, i => i.ItinerarioID == 1 && i.Nombre == "Ruta Automática 1");
        Assert.Contains(resultado, i => i.ItinerarioID == 2 && i.Nombre == "Ruta Manual 2");
        Assert.Contains(resultado, i => i.ItinerarioID == 3 && i.Nombre == "Ruta Automática 3");
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElItinerario()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(2);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal("Ruta Manual 2", resultado.Nombre);
        Assert.Equal(OrigenItinerario.Manual, resultado.Origen);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        var resultado = await repositorio.GetByIdAsync(99);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task AddAsync_PersisteElItinerario()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);
        var nuevo = new Itinerario
        {
            ItinerarioID = 100,
            Nombre = "Ruta Nueva",
            GuiaID = 1,
            FechaCreacion = new DateTime(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc),
            Origen = OrigenItinerario.Manual
        };

        // Act
        await repositorio.AddAsync(nuevo);

        // Assert
        var guardado = await context.Itinerarios.FindAsync(100);
        Assert.NotNull(guardado);
        Assert.Equal("Ruta Nueva", guardado.Nombre);
        Assert.Equal(1, guardado.GuiaID);
    }

    [Fact]
    public async Task UpdateAsync_PersisteLosCambios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);
        var itinerario = await repositorio.GetByIdAsync(2);

        // Act
        itinerario!.Nombre = "Ruta Renombrada";
        itinerario.CantidadActividades = 7;
        await repositorio.UpdateAsync(itinerario);

        // Assert
        context.ChangeTracker.Clear();
        var recargado = await context.Itinerarios.FindAsync(2);
        Assert.NotNull(recargado);
        Assert.Equal("Ruta Renombrada", recargado.Nombre);
        Assert.Equal(7, recargado.CantidadActividades);
    }

    [Fact]
    public async Task DeleteAsync_EliminaElItinerario()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);
        context.Itinerarios.Add(new Itinerario
        {
            ItinerarioID = 100,
            Nombre = "Ruta Temporal",
            GuiaID = 1,
            FechaCreacion = new DateTime(2026, 3, 1)
        });
        await context.SaveChangesAsync();
        var temporal = await repositorio.GetByIdAsync(100);

        // Act
        await repositorio.DeleteAsync(temporal!);

        // Assert
        Assert.Null(await context.Itinerarios.FindAsync(100));
    }

    // ==========================================
    // Asignación de paradas
    // ==========================================

    [Fact]
    public async Task LimpiarParadasAsync_EliminaLasParadasDelItinerario()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        await repositorio.LimpiarParadasAsync(1);

        // Assert
        Assert.False(await context.Itinerario_Paradas.AnyAsync(ip => ip.ItinerarioID == 1));
        Assert.Equal(3, await context.Itinerario_Paradas.CountAsync());
    }

    [Fact]
    public async Task LimpiarParadasAsync_CuandoNoHayParadas_NoLanzaExcepcion()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);
        var antes = await context.Itinerario_Paradas.CountAsync();

        // Act
        await repositorio.LimpiarParadasAsync(99);

        // Assert
        Assert.Equal(antes, await context.Itinerario_Paradas.CountAsync());
    }

    [Fact]
    public async Task AsignarParadasAsync_AgregaLasParadasIndicadas()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        await repositorio.AsignarParadasAsync(
        [
            new Itinerario_Parada { ItinerarioID = 3, ParadaID = 2, Orden = 2 },
            new Itinerario_Parada { ItinerarioID = 3, ParadaID = 3, Orden = 3 }
        ]);

        // Assert
        var filas = await context.Itinerario_Paradas
            .Where(ip => ip.ItinerarioID == 3)
            .OrderBy(ip => ip.Orden)
            .ToListAsync();
        Assert.Equal([1, 2, 3], filas.Select(ip => ip.Orden));
        Assert.Equal([1, 2, 3], filas.Select(ip => ip.ParadaID));
    }

    [Fact]
    public async Task GetAllWithParadasOrderedAsync_OrdenaLasParadasDeCadaItinerario()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        var resultado = (await repositorio.GetAllWithParadasOrderedAsync()).ToList();

        // Assert
        Assert.Equal(3, resultado.Count);
        Assert.All(resultado, i =>
            Assert.Equal(i.ItinerarioParadas.OrderBy(p => p.Orden), i.ItinerarioParadas));
        var itinerario1 = Assert.Single(resultado, i => i.ItinerarioID == 1);
        Assert.Equal(["Tour Catedral", "Escalada"], itinerario1.ItinerarioParadas.Select(p => p.Parada.Nombre));
    }

    [Fact]
    public async Task GetByIdWithParadasAsync_OrdenaEIncluyeLaParada()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        var resultado = await repositorio.GetByIdWithParadasAsync(2);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal([1, 3], resultado.ItinerarioParadas.Select(p => p.ParadaID));
        Assert.Equal(["Tour Catedral", "Estatua"], resultado.ItinerarioParadas.Select(p => p.Parada.Nombre));
    }

    [Fact]
    public async Task GetByIdWithParadasAsync_CuandoNoExiste_DevuelveNull()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        var resultado = await repositorio.GetByIdWithParadasAsync(99);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task GetByTuristaIdWithParadasOrderedAsync_DevuelveSoloLosAsignadosYOrdenados()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        var resultado = (await repositorio.GetByTuristaIdWithParadasOrderedAsync(10)).ToList();

        // Assert
        var unico = Assert.Single(resultado);
        Assert.Equal(1, unico.ItinerarioID);
        Assert.Equal([1, 2], unico.ItinerarioParadas.Select(p => p.Orden));
        Assert.Equal(["Tour Catedral", "Escalada"], unico.ItinerarioParadas.Select(p => p.Parada.Nombre));
    }

    [Fact]
    public async Task GetByTuristaIdWithParadasOrderedAsync_CuandoNoTieneItinerarios_DevuelveVacio()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        var resultado = await repositorio.GetByTuristaIdWithParadasOrderedAsync(99);

        // Assert
        Assert.Empty(resultado);
    }

    [Fact]
    public async Task ReemplazarParadaAsync_QuitaLaAnteriorYPersisteLaNuevaConSuOrden()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);
        var itinerario = await repositorio.GetByIdWithParadasAsync(1);
        var anterior = itinerario!.ItinerarioParadas.Single(p => p.Orden == 2);
        var nuevo = new Itinerario_Parada
        {
            ItinerarioID = 1,
            ParadaID = 3,
            Orden = 2,
            Itinerario = itinerario
        };

        // Act
        await repositorio.ReemplazarParadaAsync(itinerario, anterior, nuevo);

        // Assert
        context.ChangeTracker.Clear();
        var filas = await context.Itinerario_Paradas
            .Where(ip => ip.ItinerarioID == 1)
            .OrderBy(ip => ip.Orden)
            .ToListAsync();
        Assert.Equal([1, 2], filas.Select(ip => ip.Orden));
        Assert.Equal([1, 3], filas.Select(ip => ip.ParadaID));
    }

    // ==========================================
    // Asignación de paquetes y turistas
    // ==========================================

    [Fact]
    public async Task LimpiarPaquetesAsync_EliminaLosPaquetesDelItinerario()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        await repositorio.LimpiarPaquetesAsync(1);

        // Assert
        Assert.False(await context.Itinerario_Paquetes.AnyAsync(ip => ip.ItinerarioID == 1));
        Assert.Equal(2, await context.Itinerario_Paquetes.CountAsync());
    }

    [Fact]
    public async Task AsignarPaquetesAsync_AgregaLosPaquetesIndicados()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        await repositorio.AsignarPaquetesAsync(
        [
            new Itinerario_Paquete { ItinerarioID = 3, PaqueteID = 1 }
        ]);

        // Assert
        var paquetes = await context.Itinerario_Paquetes
            .Where(ip => ip.ItinerarioID == 3)
            .Select(ip => ip.PaqueteID)
            .OrderBy(id => id)
            .ToListAsync();
        Assert.Equal([1, 2], paquetes);
    }

    [Fact]
    public async Task LimpiarTuristasAsync_EliminaLosTuristasDelItinerario()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        await repositorio.LimpiarTuristasAsync(1);

        // Assert
        Assert.False(await context.Itinerario_Turistas.AnyAsync(it => it.ItinerarioID == 1));
    }

    [Fact]
    public async Task AsignarTuristasAsync_AgregaLosTuristasIndicados()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);
        var fecha = new DateTime(2026, 2, 1);

        // Act
        await repositorio.AsignarTuristasAsync(
        [
            new Itinerario_Turista { ItinerarioID = 3, TuristaID = 10, FechaAsignacion = fecha }
        ]);

        // Assert
        var asignacion = await context.Itinerario_Turistas
            .SingleAsync(it => it.ItinerarioID == 3 && it.TuristaID == 10);
        Assert.Equal(fecha, asignacion.FechaAsignacion);
    }

    [Fact]
    public async Task DesasignarTuristasAsync_EliminaLosTuristasIndicados()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // El itinerario 1 ya tiene asignados los turistas 10 y 11 en el seed.
        await repositorio.AsignarTuristasAsync(
        [
            new Itinerario_Turista { ItinerarioID = 1, TuristaID = 99, FechaAsignacion = new DateTime(2026, 2, 1) }
        ]);

        // Act
        await repositorio.DesasignarTuristasAsync(1, [10, 99]);

        // Assert
        Assert.False(await context.Itinerario_Turistas
            .AnyAsync(it => it.ItinerarioID == 1 && (it.TuristaID == 10 || it.TuristaID == 99)));
        // El turista 11 no se tocó.
        Assert.True(await context.Itinerario_Turistas
            .AnyAsync(it => it.ItinerarioID == 1 && it.TuristaID == 11));
    }

    [Fact]
    public async Task DesasignarTuristasAsync_ConListaVacia_NoHaceCambios()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);
        var antes = await context.Itinerario_Turistas
            .CountAsync(it => it.ItinerarioID == 1);

        // Act
        await repositorio.DesasignarTuristasAsync(1, []);

        // Assert
        var despues = await context.Itinerario_Turistas
            .CountAsync(it => it.ItinerarioID == 1);
        Assert.Equal(antes, despues);
    }

    [Theory]
    [InlineData(1, 10, true)]
    [InlineData(1, 11, true)]
    [InlineData(1, 99, false)]
    [InlineData(3, 10, false)]
    public async Task IsTuristaAssignedAsync_IndicaSiElTuristaPerteneceAlItinerario(
        int itinerarioId,
        int turistaId,
        bool esperado)
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        var resultado = await repositorio.IsTuristaAssignedAsync(itinerarioId, turistaId);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    // ==========================================
    // Consultas con validaciones y guía
    // ==========================================

    [Fact]
    public async Task GetByIdWithValidacionesAsync_IncluyeElHistorialDeValidaciones()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        var resultado = await repositorio.GetByIdWithValidacionesAsync(1);

        // Assert
        Assert.NotNull(resultado);
        var validacion = Assert.Single(resultado.Validaciones);
        Assert.Equal(EstadoValidacion.Aprobado, validacion.Estado);
        Assert.Equal("Todo correcto", validacion.Observaciones);
    }

    [Fact]
    public async Task GetAllWithUltimaValidacionAsync_IncluyeGuiaYSoloLaValidacionMasReciente()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        context.Validaciones.Add(new Validacion
        {
            ValidacionID = 10,
            ItinerarioID = 1,
            JefeID = 2,
            Estado = EstadoValidacion.RequiereAjustes,
            FechaValidacion = new DateTime(2025, 12, 1),
            Observaciones = "Antigua"
        });
        await context.SaveChangesAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        var resultado = (await repositorio.GetAllWithUltimaValidacionAsync()).ToList();

        // Assert
        Assert.Equal(3, resultado.Count);

        var itinerario1 = Assert.Single(resultado, i => i.ItinerarioID == 1);
        Assert.NotNull(itinerario1.Guia);
        Assert.Equal("Guía 1", itinerario1.Guia.Nombre);
        var validacion1 = Assert.Single(itinerario1.Validaciones);
        Assert.Equal(EstadoValidacion.Aprobado, validacion1.Estado);

        var itinerario2 = Assert.Single(resultado, i => i.ItinerarioID == 2);
        var validacion2 = Assert.Single(itinerario2.Validaciones);
        Assert.Equal(EstadoValidacion.Rechazado, validacion2.Estado);

        var itinerario3 = Assert.Single(resultado, i => i.ItinerarioID == 3);
        Assert.Empty(itinerario3.Validaciones);
    }

    [Fact]
    public async Task GetByGuiaIdAsync_FiltraPorGuia()
    {
        // Arrange
        await using var context = await TestData.CreateSeededContextAsync();
        var repositorio = new ItinerarioRepository(context);

        // Act
        var delGuia = (await repositorio.GetByGuiaIdAsync(1)).ToList();
        var inexistente = (await repositorio.GetByGuiaIdAsync(99)).ToList();

        // Assert
        Assert.Equal(3, delGuia.Count);
        Assert.Empty(inexistente);
    }
}
