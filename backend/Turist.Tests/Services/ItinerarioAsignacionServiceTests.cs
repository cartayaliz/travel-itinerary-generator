using NSubstitute;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Services.Itinerarios;
using Xunit;
using static Turist.Tests.Common.ItinerarioTestData;
using Microsoft.Extensions.Caching.Distributed;
using Turist.Domain.Enums;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

/// <summary>
/// Tests de <see cref="ItinerarioAsignacionService"/>: asignaciones N:M de itinerarios.
/// </summary>
public class ItinerarioAsignacionServiceTests
{
    private sealed record Servicio(
        IItinerarioRepository Itinerarios,
        IItinerarioAsignacionRepository Asignaciones,
        IGuiaRepository Guias,
        IItinerarioValidacionRepository ItinerarioValidaciones,
        IDistributedCache Cache,
        ItinerarioAsignacionService Service);

    private static Servicio CrearServicio()
    {
        var itinerarios = Substitute.For<IItinerarioRepository>();
        var asignaciones = Substitute.For<IItinerarioAsignacionRepository>();
        var guias = Substitute.For<IGuiaRepository>();
        var itinerarioValidaciones =
            Substitute.For<IItinerarioValidacionRepository>();
        var cache = Substitute.For<IDistributedCache>();

        var service = new ItinerarioAsignacionService(
            itinerarios,
            asignaciones,
            guias,
            itinerarioValidaciones,
            cache);

        return new Servicio(
            itinerarios,
            asignaciones,
            guias,
            itinerarioValidaciones,
            cache,
            service);
    }

    // ==========================================
    // Paradas
    // ==========================================

    [Fact]
    public async Task AsignarParadasAsync_CuandoNoExisteElItinerario_LanzaKeyNotFoundException()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.AsignarParadasAsync(99, [new(1, 1)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("No se encontró el itinerario con ID 99.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarParadasAsync_ConOrdenDuplicado_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();
        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        var accion = () => s.Service.AsignarParadasAsync(1, [new(1, 1), new(2, 1)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("No se puede asignar el mismo número de orden a dos paradas.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarParadasAsync_ConParadaDuplicada_LanzaExcepcionConLosIds()
    {
        // Arrange
        var s = CrearServicio();
        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        var accion = () => s.Service.AsignarParadasAsync(1, [new(5, 1), new(5, 2)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Contains("ParadaID(s) duplicado(s): 5", excepcion.Message);
    }

    [Fact]
    public async Task AsignarParadasAsync_ConDatosValidos_LimpiaYAsignaEnOrden()
    {
        // Arrange
        var s = CrearServicio();
        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        await s.Service.AsignarParadasAsync(1, [new(7, 1), new(8, 2)]);

        // Assert
        await s.Asignaciones.Received(1).ReemplazarParadasAsync(1,
        Arg.Is<List<Itinerario_Parada>>(lista =>
            lista.Count == 2 &&
            lista[0].ItinerarioID == 1 &&
            lista[0].ParadaID == 7 &&
            lista[0].Orden == 1 &&
            lista[1].ItinerarioID == 1 &&
            lista[1].ParadaID == 8 &&
            lista[1].Orden == 2));
    }

    // ==========================================
    // Paquetes turísticos
    // ==========================================

    [Fact]
    public async Task AsignarPaquetesAsync_CuandoNoExisteElItinerario_LanzaKeyNotFoundException()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.AsignarPaquetesAsync(99, [new(1)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("No se encontró el itinerario con ID 99.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarPaquetesAsync_CuandoElGuiaNoEstaAutorizado_LanzaUnauthorizedAccessException()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1, guiaId: 3)));
        s.Guias.IsAuthorizedForPackageAsync(3, 8).Returns(false);

        // Act
        var accion = () => s.Service.AsignarPaquetesAsync(1, [new(8)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<NoAutorizadoException>(accion);
        Assert.Equal("El guía con ID 3 no está autorizado para el paquete 8.", excepcion.Message);
        await s.Asignaciones.DidNotReceive().LimpiarPaquetesAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task AsignarPaquetesAsync_ConDatosValidos_LimpiaYAsigna()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1, guiaId: 3)));
        s.Guias.IsAuthorizedForPackageAsync(3, Arg.Any<int>()).Returns(true);

        // Act
        await s.Service.AsignarPaquetesAsync(1, [new(8), new(9)]);

        // Assert
        await s.Asignaciones.Received(1).LimpiarPaquetesAsync(1);
        await s.Asignaciones.Received(1).AsignarPaquetesAsync(Arg.Is<List<Itinerario_Paquete>>(lista =>
            lista.Count == 2 &&
            lista.All(p => p.ItinerarioID == 1) &&
            lista.Select(p => p.PaqueteID).SequenceEqual(new[] { 8, 9 })));
    }

    // ==========================================
    // Turistas
    // ==========================================

    [Fact]
    public async Task AsignarTuristasAsync_CuandoNoExisteElItinerario_LanzaKeyNotFoundException()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.AsignarTuristasAsync(99, [new(1, DateTime.UtcNow)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("No se encontró el itinerario con ID 99.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarTuristasAsync_ConTuristaDuplicado_LanzaExcepcionConLosIds()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        var accion = () => s.Service.AsignarTuristasAsync(1,
        [
            new(4, DateTime.UtcNow),
            new(4, DateTime.UtcNow)
        ]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Contains("TuristaID(s) duplicado(s): 4", excepcion.Message);
    }

    [Fact]
    public async Task AsignarTuristasAsync_ConDatosValidos_LimpiaYAsigna()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));
        var fecha = new DateTime(2026, 1, 5);

        // Act
        await s.Service.AsignarTuristasAsync(1, [new(4, fecha), new(5, fecha)]);

        // Assert
        await s.Asignaciones.Received(1).LimpiarTuristasAsync(1);
        await s.Asignaciones.Received(1).AsignarTuristasAsync(Arg.Is<List<Itinerario_Turista>>(lista =>
            lista.Count == 2 &&
            lista.All(t => t.ItinerarioID == 1 && t.FechaAsignacion == fecha) &&
            lista.Select(t => t.TuristaID).SequenceEqual(new[] { 4, 5 })));
    }

    [Fact]
    public async Task DesasignarTuristasAsync_CuandoNoExisteElItinerario_LanzaKeyNotFoundException()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.DesasignarTuristasAsync(99, [1]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("No se encontró el itinerario con ID 99.", excepcion.Message);
    }

    [Fact]
    public async Task DesasignarTuristasAsync_ConListaVacia_NoLlamaAlRepositorio()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        await s.Service.DesasignarTuristasAsync(1, []);

        // Assert
        await s.Asignaciones.DidNotReceive().DesasignarTuristasAsync(
            Arg.Any<int>(), Arg.Any<List<int>>());
    }

    [Fact]
    public async Task DesasignarTuristasAsync_ConDatosValidos_EliminaLasRelacionesIndicadas()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));
        s.Itinerarios.IsTuristaAssignedAsync(1, 4).Returns(Task.FromResult(true));
        s.Itinerarios.IsTuristaAssignedAsync(1, 5).Returns(Task.FromResult(true));

        // Act
        await s.Service.DesasignarTuristasAsync(1, [4, 5]);

        // Assert
        await s.Asignaciones.Received(1).DesasignarTuristasAsync(
            1, Arg.Is<List<int>>(ids => ids.SequenceEqual(new[] { 4, 5 })));
    }

    [Fact]
    public async Task DesasignarTuristasAsync_TuristaNoPerteneceAlItinerario_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));
        s.Itinerarios.IsTuristaAssignedAsync(1, 99).Returns(Task.FromResult(false));

        // Act
        var accion = () => s.Service.DesasignarTuristasAsync(1, [99]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Contains("no están asignados a este itinerario", excepcion.Message);
        await s.Asignaciones.DidNotReceive().DesasignarTuristasAsync(
            Arg.Any<int>(), Arg.Any<List<int>>());
    }

    [Fact]
    public async Task DesasignarTuristasAsync_AlgunosTuristasNoPertenecen_LanzaExcepcionYNoBorra()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));
        s.Itinerarios.IsTuristaAssignedAsync(1, 4).Returns(Task.FromResult(true));
        s.Itinerarios.IsTuristaAssignedAsync(1, 99).Returns(Task.FromResult(false));

        // Act
        var accion = () => s.Service.DesasignarTuristasAsync(1, [4, 99]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Contains("99", excepcion.Message);
        await s.Asignaciones.DidNotReceive().DesasignarTuristasAsync(
            Arg.Any<int>(), Arg.Any<List<int>>());
    }
}
