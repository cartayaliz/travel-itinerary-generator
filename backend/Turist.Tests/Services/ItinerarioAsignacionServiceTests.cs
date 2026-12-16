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
        IGrupoRepository Grupos,
        ITuristaRepository Turistas,
        IUnitOfWork Unidad,
        ItinerarioAsignacionService Service);

    private static Servicio CrearServicio()
    {
        var itinerarios = Substitute.For<IItinerarioRepository>();
        var asignaciones = Substitute.For<IItinerarioAsignacionRepository>();
        var guias = Substitute.For<IGuiaRepository>();

        var itinerarioValidaciones =
            Substitute.For<IItinerarioValidacionRepository>();

        var cache = Substitute.For<IDistributedCache>();
        var grupos = Substitute.For<IGrupoRepository>();
        var turistasRepo = Substitute.For<ITuristaRepository>();
        var unidad = Substitute.For<IUnitOfWork>();

        unidad.ExecuteInTransactionAsync(Arg.Any<Func<Task>>())
            .Returns(call => ((Func<Task>)call[0])());

        var service = new ItinerarioAsignacionService(
            itinerarios,
            asignaciones,
            guias,
            itinerarioValidaciones,
            cache,
            grupos,
            turistasRepo,
            unidad);

        return new Servicio(
            itinerarios,
            asignaciones,
            guias,
            itinerarioValidaciones,
            cache,
            grupos,
            turistasRepo,
            unidad,
            service);
    }

    /// <summary>
    /// Deja el repositorio de turistas devolviendo un turista por cada ID indicado.
    /// </summary>
    private static void DevolverTuristas(Servicio s, params int[] ids)
    {
        foreach (var id in ids)
        {
            s.Turistas.GetByIdAsync(id).Returns(Task.FromResult<Usuario?>(
                new Turista
                {
                    UsuarioID = id,
                    Nombre = $"Turista {id}",
                    UserName = $"turista{id}"
                }));
        }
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

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        var accion = () => s.Service.AsignarParadasAsync(
            1,
            [new(1, 1), new(2, 1)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);

        Assert.Equal(
            "No se puede asignar el mismo número de orden a dos paradas.",
            excepcion.Message);
    }

    [Fact]
    public async Task AsignarParadasAsync_ConParadaDuplicada_LanzaExcepcionConLosIds()
    {
        // Arrange
        var s = CrearServicio();

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        var accion = () => s.Service.AsignarParadasAsync(
            1,
            [new(5, 1), new(5, 2)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);

        Assert.Contains("ParadaID(s) duplicado(s): 5", excepcion.Message);
    }

    [Fact]
    public async Task AsignarParadasAsync_ConDatosValidos_LimpiaYAsignaEnOrden()
    {
        // Arrange
        var s = CrearServicio();

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        await s.Service.AsignarParadasAsync(
            1,
            [new(7, 1), new(8, 2)]);

        // Assert
        await s.Asignaciones.Received(1).ReemplazarParadasAsync(
            1,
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

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1, guiaId: 3)));

        s.Guias.IsAuthorizedForPackageAsync(3, 8).Returns(false);

        // Act
        var accion = () => s.Service.AsignarPaquetesAsync(1, [new(8)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<NoAutorizadoException>(accion);

        Assert.Equal(
            "El guía con ID 3 no está autorizado para el paquete 8.",
            excepcion.Message);

        await s.Asignaciones.DidNotReceive().LimpiarPaquetesAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task AsignarPaquetesAsync_ConDatosValidos_LimpiaYAsigna()
    {
        // Arrange
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(
                CrearItinerario(1, guiaId: 3)));

        s.Guias.IsAuthorizedForPackageAsync(3, Arg.Any<int>())
            .Returns(true);

        // No hay paquetes asociados previamente al itinerario.
        s.Asignaciones.ObtenerPaqueteIdsPorItinerarioAsync(1)
            .Returns(Task.FromResult(new List<int>()));

        // Act
        await s.Service.AsignarPaquetesAsync(1, [new(8), new(9)]);

        // Assert
        await s.Asignaciones.Received(1).LimpiarPaquetesAsync(1);

        await s.Asignaciones.Received(1).AsignarPaquetesAsync(
            Arg.Is<List<Itinerario_Paquete>>(lista =>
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
        var accion = () => s.Service.AsignarTuristasAsync(
            99,
            [new(1, DateTime.UtcNow)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);

        Assert.Equal("No se encontró el itinerario con ID 99.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarTuristasAsync_ConTuristaDuplicado_LanzaExcepcionConLosIds()
    {
        // Arrange
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        var accion = () => s.Service.AsignarTuristasAsync(
            1,
            [
                new(4, DateTime.UtcNow),
                new(4, DateTime.UtcNow)
            ]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);

        Assert.Contains("TuristaID(s) duplicado(s): 4", excepcion.Message);
    }

    [Fact]
    public async Task AsignarTuristasAsync_ConDatosValidos_AgregaSinLimpiarAsignacionesAnteriores()
    {
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        DevolverTuristas(s, 4, 5);

        var fecha = new DateTime(2026, 1, 5);

        await s.Service.AsignarTuristasAsync(
            1,
            [new(4, fecha), new(5, fecha)]);

        await s.Asignaciones.DidNotReceive()
            .LimpiarTuristasAsync(Arg.Any<int>());

        await s.Asignaciones.Received(1).AsignarTuristasAsync(
            Arg.Is<List<Itinerario_Turista>>(lista =>
                lista.Count == 2 &&
                lista.All(t =>
                    t.ItinerarioID == 1 &&
                    t.FechaAsignacion == fecha) &&
                lista.Select(t => t.TuristaID).SequenceEqual(new[] { 4, 5 })));
    }

    [Fact]
    public async Task AsignarTuristasAsync_ConTuristaYaAsignado_SoloAgregaLosNuevos()
    {
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        s.Itinerarios.IsTuristaAssignedAsync(1, 4).Returns(true);
        s.Itinerarios.IsTuristaAssignedAsync(1, 5).Returns(false);

        DevolverTuristas(s, 4, 5);

        await s.Service.AsignarTuristasAsync(
            1,
            [
                new(4, new DateTime(2026, 1, 1)),
                new(5, new DateTime(2026, 1, 2))
            ]);

        await s.Asignaciones.DidNotReceive()
            .LimpiarTuristasAsync(Arg.Any<int>());

        await s.Asignaciones.Received(1).AsignarTuristasAsync(
            Arg.Is<List<Itinerario_Turista>>(lista =>
                lista.Count == 1 &&
                lista[0].TuristaID == 5 &&
                lista[0].ItinerarioID == 1 &&
                lista[0].FechaAsignacion == new DateTime(2026, 1, 2)));
    }

    [Fact]
    public async Task AsignarTuristasAsync_SinGrupoIndicado_NoCreaGrupoNiCambiaPertenencia()
    {
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(
                CrearItinerario(1, nombre: "Ruta 1")));

        DevolverTuristas(s, 4);

        await s.Service.AsignarTuristasAsync(
            1,
            [new(4, DateTime.UtcNow)]);

        await s.Grupos.DidNotReceive().AddAsync(Arg.Any<Grupo>());
        await s.Grupos.DidNotReceive().GetAllAsync();
        await s.Turistas.DidNotReceive().UpdateAsync(Arg.Any<Usuario>());
    }

    [Fact]
    public async Task AsignarTuristasAsync_ConNombreDeGrupoExistente_LoReutilizaSinCrearlo()
    {
        // Arrange
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        DevolverTuristas(s, 4);

        s.Grupos.GetAllAsync().Returns(
            Task.FromResult<IEnumerable<Grupo>>(
                [new Grupo { GrupoID = 7, Nombre = "Familia García" }]));

        // Act
        await s.Service.AsignarTuristasAsync(
            1,
            [new(4, DateTime.UtcNow)],
            nombreGrupo: "Familia García");

        // Assert
        await s.Grupos.DidNotReceive().AddAsync(Arg.Any<Grupo>());

        await s.Turistas.Received(1).UpdateAsync(
            Arg.Is<Usuario>(u =>
                u is Turista &&
                ((Turista)u).GrupoID == 7));
    }

    [Fact]
    public async Task AsignarTuristasAsync_ConGrupoIdInexistente_LanzaErrorSinAsignar()
    {
        // Arrange
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        DevolverTuristas(s, 4);

        s.Grupos.GetByIdAsync(99).Returns(Task.FromResult<Grupo?>(null));

        // Act
        var accion = () => s.Service.AsignarTuristasAsync(
            1,
            [new(4, DateTime.UtcNow)],
            grupoId: 99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);

        Assert.Equal("No se encontró el grupo con ID 99.", excepcion.Message);

        await s.Asignaciones.DidNotReceive()
            .LimpiarTuristasAsync(Arg.Any<int>());

        await s.Turistas.DidNotReceive()
            .UpdateAsync(Arg.Any<Usuario>());
    }

    [Fact]
    public async Task AsignarTuristasAsync_CuandoElTuristaNoExiste_LanzaErrorSinAsignar()
    {
        // Arrange
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        s.Turistas.GetByIdAsync(4)
            .Returns(Task.FromResult<Usuario?>(null));

        // Act
        var accion = () => s.Service.AsignarTuristasAsync(
            1,
            [new(4, DateTime.UtcNow)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);

        Assert.Equal("No se encontró el turista con ID 4.", excepcion.Message);

        await s.Asignaciones.DidNotReceive()
            .LimpiarTuristasAsync(Arg.Any<int>());

        await s.Grupos.DidNotReceive().AddAsync(Arg.Any<Grupo>());
    }

    [Fact]
    public async Task AsignarTuristasAsync_SinGrupoIndicado_ConservaElGrupoActualDelTurista()
    {
        // Arrange
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        s.Turistas.GetByIdAsync(4).Returns(
            Task.FromResult<Usuario?>(
                new Turista
                {
                    UsuarioID = 4,
                    Nombre = "Ana",
                    UserName = "ana",
                    GrupoID = 7
                }));

        // Act
        await s.Service.AsignarTuristasAsync(
            1,
            [new(4, DateTime.UtcNow)]);

        // Assert: sin grupo explícito no se resuelve ni se mueve a nadie.
        await s.Grupos.DidNotReceive().GetAllAsync();
        await s.Grupos.DidNotReceive().AddAsync(Arg.Any<Grupo>());
        await s.Turistas.DidNotReceive().UpdateAsync(Arg.Any<Usuario>());
    }

    [Fact]
    public async Task AsignarTuristasAsync_SinGrupoIndicado_ConservaLaPertenenciaDeTodos()
    {
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(
                CrearItinerario(1, nombre: "Ruta 1")));

        s.Turistas.GetByIdAsync(4).Returns(
            Task.FromResult<Usuario?>(
                new Turista
                {
                    UsuarioID = 4,
                    Nombre = "Ana",
                    UserName = "ana",
                    GrupoID = 7
                }));

        DevolverTuristas(s, 5);

        await s.Service.AsignarTuristasAsync(
            1,
            [
                new(4, DateTime.UtcNow),
                new(5, DateTime.UtcNow)
            ]);

        await s.Grupos.DidNotReceive().AddAsync(Arg.Any<Grupo>());
        await s.Turistas.DidNotReceive().UpdateAsync(Arg.Any<Usuario>());
    }

    [Fact]
    public async Task AsignarTuristasAsync_ConGrupoExplicito_MueveTambienALosDeOtroGrupo()
    {
        // Arrange
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        s.Turistas.GetByIdAsync(4).Returns(
            Task.FromResult<Usuario?>(
                new Turista
                {
                    UsuarioID = 4,
                    Nombre = "Ana",
                    UserName = "ana",
                    GrupoID = 3
                }));

        s.Grupos.GetAllAsync().Returns(
            Task.FromResult<IEnumerable<Grupo>>(
                [new Grupo { GrupoID = 7, Nombre = "Familia García" }]));

        // Act
        await s.Service.AsignarTuristasAsync(
            1,
            [new(4, DateTime.UtcNow)],
            nombreGrupo: "Familia García");

        // Assert: el grupo explícito sí mueve al turista que ya tenía grupo 3.
        await s.Turistas.Received(1).UpdateAsync(
            Arg.Is<Usuario>(u =>
                u is Turista &&
                ((Turista)u).UsuarioID == 4 &&
                ((Turista)u).GrupoID == 7));
    }

    // ==========================================
    // Desasignación de turistas
    // ==========================================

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

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        await s.Service.DesasignarTuristasAsync(1, []);

        // Assert
        await s.Asignaciones.DidNotReceive().DesasignarTuristasAsync(
            Arg.Any<int>(),
            Arg.Any<List<int>>());
    }

    [Fact]
    public async Task DesasignarTuristasAsync_ConDatosValidos_EliminaLasRelacionesIndicadas()
    {
        // Arrange
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        s.Itinerarios.IsTuristaAssignedAsync(1, 4).Returns(Task.FromResult(true));
        s.Itinerarios.IsTuristaAssignedAsync(1, 5).Returns(Task.FromResult(true));

        // Act
        await s.Service.DesasignarTuristasAsync(1, [4, 5]);

        // Assert
        await s.Asignaciones.Received(1).DesasignarTuristasAsync(
            1,
            Arg.Is<List<int>>(ids => ids.SequenceEqual(new[] { 4, 5 })));
    }

    [Fact]
    public async Task DesasignarTuristasAsync_TuristaNoPerteneceAlItinerario_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        s.Itinerarios.IsTuristaAssignedAsync(1, 99).Returns(Task.FromResult(false));

        // Act
        var accion = () => s.Service.DesasignarTuristasAsync(1, [99]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);

        Assert.Contains("no están asignados a este itinerario", excepcion.Message);

        await s.Asignaciones.DidNotReceive().DesasignarTuristasAsync(
            Arg.Any<int>(),
            Arg.Any<List<int>>());
    }

    [Fact]
    public async Task DesasignarTuristasAsync_AlgunosTuristasNoPertenecen_LanzaExcepcionYNoBorra()
    {
        // Arrange
        var s = CrearServicio();

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        s.Itinerarios.IsTuristaAssignedAsync(1, 4).Returns(Task.FromResult(true));
        s.Itinerarios.IsTuristaAssignedAsync(1, 99).Returns(Task.FromResult(false));

        // Act
        var accion = () => s.Service.DesasignarTuristasAsync(1, [4, 99]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);

        Assert.Contains("99", excepcion.Message);

        await s.Asignaciones.DidNotReceive().DesasignarTuristasAsync(
            Arg.Any<int>(),
            Arg.Any<List<int>>());
    }
}
