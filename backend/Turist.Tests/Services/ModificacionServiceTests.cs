using NSubstitute;
using Microsoft.Extensions.Caching.Distributed;
using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Modificacion;
using Turist.Services.Services;
using Turist.Services.Exceptions;
using Xunit;

namespace Turist.Tests.Services;

public class ModificacionServiceTests
{
    private static Itinerario CrearItinerarioTest(int id = 1, string nombre = "Itinerario Test", int guiaId = 1) =>
        new()
        {
            ItinerarioID = id,
            Nombre = nombre,
            GuiaID = guiaId,
            FechaCreacion = new DateTime(2026, 1, 13),
            Origen = Turist.Domain.Enums.OrigenItinerario.Manual
        };

    private static Turista CrearTuristaTest(int id = 10, string userName = "turista10") =>
        new()
        {
            UsuarioID = id,
            Nombre = "Turista Test",
            UserName = userName,
            PasswordHash = "hash"
        };

    private static Modificacion CrearModificacion(
        int id = 1,
        EstadoModificacion estado = EstadoModificacion.Pendiente,
        int itinerarioId = 1,
        int turistaId = 10,
        int? guiaId = 1,
        string? itinerarioNombre = null,
        string? turistaUserName = null) =>
        new()
        {
            ModificacionID = id,
            FechaSolicitud = new DateTime(2026, 1, 13, 9, 0, 0, DateTimeKind.Utc),
            FechaRespuesta = null,
            Estado = estado,
            Resultado = "Cambiar parada",
            ItinerarioID = itinerarioId,
            TuristaID = turistaId,
            GuiaID = guiaId,
            Itinerario = new Itinerario
            {
                ItinerarioID = itinerarioId,
                Nombre = itinerarioNombre ?? $"Itinerario {itinerarioId}",
                GuiaID = guiaId ?? 0
            },
            Turista = new Turista
            {
                UsuarioID = turistaId,
                Nombre = "Turista Test",
                UserName = turistaUserName ?? $"turista{turistaId}"
            }
        };

    private static (IModificacionRepository modificaciones, IItinerarioRepository itinerarios, IDistributedCache cache, ITuristaRepository turistas, ModificacionService service) CrearServicio()
    {
        var modificaciones = Substitute.For<IModificacionRepository>();
        var itinerarios = Substitute.For<IItinerarioRepository>();
        var cache = Substitute.For<IDistributedCache>();
        var turistas = Substitute.For<ITuristaRepository>();
        return (modificaciones, itinerarios, cache, turistas, new ModificacionService(modificaciones, itinerarios, cache, turistas));
    }

    [Fact]
    public async Task GetAllAsync_ConModificaciones_DevuelveTodosLosDtos()
    {
        // Arrange
        var (modificaciones, _, _, _, service) = CrearServicio();
        modificaciones.GetAllAsync().Returns(Task.FromResult<IEnumerable<Modificacion>>(
        [
            CrearModificacion(1, EstadoModificacion.Pendiente),
            CrearModificacion(2, EstadoModificacion.Aprobada, turistaId: 11, turistaUserName: "turista11")
        ]));

        // Act
        var resultado = (await service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, m => m.ModificacionID == 1 && m.Estado == EstadoModificacion.Pendiente);
        Assert.Contains(resultado, m => m.ModificacionID == 2 && m.TuristaUserName == "turista11");
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDtoMapeado()
    {
        // Arrange
        var (modificaciones, _, _, _, service) = CrearServicio();
        modificaciones.GetByIdAsync(3).Returns(Task.FromResult<Modificacion?>(
            CrearModificacion(3, EstadoModificacion.Rechazada, itinerarioNombre: "Itinerario 3", turistaUserName: "turista3")));

        // Act
        var resultado = await service.GetByIdAsync(3);

        // Assert
        Assert.Equal(3, resultado.ModificacionID);
        Assert.Equal(EstadoModificacion.Rechazada, resultado.Estado);
        Assert.Equal("Itinerario 3", resultado.ItinerarioNombre);
        Assert.Equal("turista3", resultado.TuristaUserName);
        Assert.Equal(1, resultado.GuiaID);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, _, _, _, service) = CrearServicio();

        // Act
        var accion = () => service.GetByIdAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Modificación no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaLaModificacion()
    {
        // Arrange
        var (modificaciones, _, _, _, service) = CrearServicio();
        var fechaSolicitud = new DateTime(2026, 2, 1, 8, 0, 0, DateTimeKind.Utc);
        var fechaRespuesta = new DateTime(2026, 2, 2, 10, 0, 0, DateTimeKind.Utc);

        // Act
        await service.CreateAsync(new ModificacionCreateDto(
            fechaSolicitud,
            fechaRespuesta,
            EstadoModificacion.Aprobada,
            "Aprobada por el guía",
            4,
            12,
            2));

        // Assert
        await modificaciones.Received(1).AddAsync(Arg.Is<Modificacion>(m =>
            m.FechaSolicitud == fechaSolicitud &&
            m.FechaRespuesta == fechaRespuesta &&
            m.Estado == EstadoModificacion.Aprobada &&
            m.Resultado == "Aprobada por el guía" &&
            m.ItinerarioID == 4 &&
            m.TuristaID == 12 &&
            m.GuiaID == 2));
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaTodosLosCampos()
    {
        // Arrange
        var (modificaciones, _, _, _, service) = CrearServicio();
        var existente = CrearModificacion(1);
        modificaciones.GetByIdAsync(1).Returns(Task.FromResult<Modificacion?>(existente));
        var fechaRespuesta = new DateTime(2026, 2, 3, 12, 0, 0, DateTimeKind.Utc);

        // Act
        await service.UpdateAsync(1, new ModificacionCreateDto(
            new DateTime(2026, 1, 20),
            fechaRespuesta,
            EstadoModificacion.Rechazada,
            "No procede",
            7,
            20,
            null));

        // Assert
        Assert.Equal(fechaRespuesta, existente.FechaRespuesta);
        Assert.Equal(EstadoModificacion.Rechazada, existente.Estado);
        Assert.Equal("No procede", existente.Resultado);
        Assert.Equal(7, existente.ItinerarioID);
        Assert.Equal(20, existente.TuristaID);
        Assert.Null(existente.GuiaID);

        await modificaciones.Received(1).UpdateAsync(existente);
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, _, _, _, service) = CrearServicio();

        // Act
        var accion = () => service.UpdateAsync(99, new ModificacionCreateDto(
            DateTime.UtcNow, null, EstadoModificacion.Pendiente, null, 1, 1, null));

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Modificación no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaLaModificacion()
    {
        // Arrange
        var (modificaciones, _, _, _, service) = CrearServicio();
        var existente = CrearModificacion(1);
        modificaciones.GetByIdAsync(1).Returns(Task.FromResult<Modificacion?>(existente));

        // Act
        await service.DeleteAsync(1);

        // Assert
        await modificaciones.Received(1).DeleteAsync(existente);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, _, _, _, service) = CrearServicio();

        // Act
        var accion = () => service.DeleteAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Modificación no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task GetByTuristaIdAsync_DevuelveLasModificacionesDelTurista()
    {
        // Arrange
        var (modificaciones, _, _, _, service) = CrearServicio();
        modificaciones.GetByTuristaIdAsync(10).Returns(Task.FromResult<IEnumerable<Modificacion>>(
        [
            CrearModificacion(1, turistaId: 10, turistaUserName: "turista10"),
            CrearModificacion(2, turistaId: 10, turistaUserName: "turista10")
        ]));

        var resultado = (await service.GetByTuristaIdAsync(10)).ToList();

        Assert.Equal(2, resultado.Count);
        Assert.All(resultado, m => Assert.Equal("turista10", m.TuristaUserName));
    }

    [Fact]
    public async Task GetByGuiaIdAsync_DevuelveLasModificacionesDelGuia()
    {
        // Arrange
        var (modificaciones, _, _, _, service) = CrearServicio();
        modificaciones.GetByGuiaIdAsync(3).Returns(Task.FromResult<IEnumerable<Modificacion>>(
        [
            CrearModificacion(1, guiaId: 3),
            CrearModificacion(2, guiaId: 3),
            CrearModificacion(3, guiaId: 3)
        ]));

        var resultado = (await service.GetByGuiaIdAsync(3)).ToList();

        Assert.Equal(3, resultado.Count);
        Assert.All(resultado, m => Assert.Equal(3, m.GuiaID));
    }

    [Fact]
    public async Task ResponderModificacionGuiaAsync_ConEstadoNoPermitido_LanzaExcepcion()
    {
        // Arrange
        var (_, _, _, _, service) = CrearServicio();

        var accion = () => service.ResponderModificacionGuiaAsync(
            1, 1, EstadoModificacion.Pendiente);

        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("El estado debe ser Aprobada o Rechazada.", excepcion.Message);
    }

    [Fact]
    public async Task ResponderModificacionGuiaAsync_CuandoNoExisteLaModificacion_LanzaExcepcion()
    {
        // Arrange
        var (_, _, _, _, service) = CrearServicio();

        var accion = () => service.ResponderModificacionGuiaAsync(
            99, 1, EstadoModificacion.Aprobada);

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Modificación no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task ResponderModificacionGuiaAsync_CuandoNoExisteElItinerario_LanzaExcepcion()
    {
        // Arrange
        var (modificaciones, _, _, _, service) = CrearServicio();
        modificaciones.GetByIdAsync(1).Returns(Task.FromResult<Modificacion?>(CrearModificacion(1)));

        var accion = () => service.ResponderModificacionGuiaAsync(
            1, 1, EstadoModificacion.Aprobada);

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task ResponderModificacionGuiaAsync_CuandoElGuiaNoEsElPropietario_LanzaExcepcion()
    {
        // Arrange
        var (modificaciones, itinerarios, _, _, service) = CrearServicio();
        modificaciones.GetByIdAsync(1).Returns(Task.FromResult<Modificacion?>(CrearModificacion(1)));
        itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(
            new Itinerario { ItinerarioID = 1, GuiaID = 2 }));

        var accion = () => service.ResponderModificacionGuiaAsync(
            1, 99, EstadoModificacion.Aprobada);

        var excepcion = await Assert.ThrowsAsync<NoAutorizadoException>(accion);

        Assert.Equal(
            "No puedes responder solicitudes de itinerarios de otro guía.",
            excepcion.Message);

        await modificaciones.DidNotReceive().UpdateAsync(Arg.Any<Modificacion>());
    }

    [Fact]
    public async Task ResponderModificacionGuiaAsync_ConDatosValidos_ActualizaEstadoYFecha()
    {
        // Arrange
        var (modificaciones, itinerarios, _, _, service) = CrearServicio();
        var existente = CrearModificacion(1);
        modificaciones.GetByIdAsync(1).Returns(Task.FromResult<Modificacion?>(existente));
        itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(
            new Itinerario { ItinerarioID = 1, GuiaID = 1 }));

        var antes = DateTime.UtcNow;

        await service.ResponderModificacionGuiaAsync(
            1, 1, EstadoModificacion.Aprobada);

        Assert.Equal(EstadoModificacion.Aprobada, existente.Estado);
        Assert.NotNull(existente.FechaRespuesta);
        Assert.InRange(existente.FechaRespuesta!.Value, antes, DateTime.UtcNow);

        await modificaciones.Received(1).UpdateAsync(existente);
    }

    [Fact]
    public async Task SolicitarModificacionAsync_CuandoNoExisteElItinerario_LanzaExcepcion()
    {
        // Arrange
        var (_, itinerarios, _, _, service) = CrearServicio();
        itinerarios.GetByIdAsync(5).Returns(Task.FromResult<Itinerario?>(null));

        var accion = () => service.SolicitarModificacionAsync(
            new SolicitarModificacionDto(5, "Motivo", null), 10);

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task SolicitarModificacionAsync_CuandoElTuristaNoEstaAsignado_LanzaExcepcion()
    {
        // Arrange
        var (_, itinerarios, _, _, service) = CrearServicio();
        itinerarios.GetByIdAsync(5).Returns(Task.FromResult<Itinerario?>(new Itinerario { ItinerarioID = 5 }));
        itinerarios.IsTuristaAssignedAsync(5, 10).Returns(false);

        var accion = () => service.SolicitarModificacionAsync(
            new SolicitarModificacionDto(5, "Motivo", null), 10);

        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("El turista no está asignado a este itinerario.", excepcion.Message);
    }

    [Fact]
    public async Task SolicitarModificacionAsync_ConDatosValidos_AgregaSolicitudPendiente()
    {
        // Arrange
        var (modificaciones, itinerarios, _, _, service) = CrearServicio();
        itinerarios.GetByIdAsync(5).Returns(Task.FromResult<Itinerario?>(new Itinerario { ItinerarioID = 5 }));
        itinerarios.IsTuristaAssignedAsync(5, 10).Returns(true);

        var antes = DateTime.UtcNow;

        await service.SolicitarModificacionAsync(
            new SolicitarModificacionDto(5, "Quiero cambiar la parada 2", 3), 10);

        await modificaciones.Received(1).AddAsync(Arg.Is<Modificacion>(m =>
            m.Estado == EstadoModificacion.Pendiente &&
            m.FechaRespuesta == null &&
            m.Resultado == "Quiero cambiar la parada 2" &&
            m.ItinerarioID == 5 &&
            m.TuristaID == 10 &&
            m.GuiaID == 3 &&
            m.FechaSolicitud >= antes &&
            m.FechaSolicitud <= DateTime.UtcNow));
    }
}