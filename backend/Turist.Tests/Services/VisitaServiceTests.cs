using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Visita;
using Turist.Services.Services;
using Microsoft.Extensions.Caching.Distributed;
using Xunit;
using System.Threading;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

public class VisitaServiceTests
{
    private static Visita CrearVisita(
        int id = 1,
        EstadoVisita estado = EstadoVisita.Completada,
        int itinerarioId = 1,
        int turistaId = 10,
        int paradaId = 5) =>
        new()
        {
            VisitaID = id,
            Fecha = new DateTime(2026, 1, 12, 9, 0, 0, DateTimeKind.Utc),
            Estado = estado,
            ItinerarioID = itinerarioId,
            TuristaID = turistaId,
            ParadaID = paradaId
        };

    private static (IVisitaRepository visitas, IItinerarioRepository itinerarios, VisitaService service) CrearServicio()
    {
        var visitas = Substitute.For<IVisitaRepository>();
        var itinerarios = Substitute.For<IItinerarioRepository>();
        var cache = Substitute.For<IDistributedCache>();

        var service = new VisitaService(
            visitas,
            itinerarios,
            cache
        );

        return (visitas, itinerarios, service);
    }

    [Fact]
    public async Task GetAllAsync_ConVisitas_DevuelveTodosLosDtosMapeados()
    {
        // Arrange
        var (visitas, _, service) = CrearServicio();
        visitas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Visita>>(
        [
            CrearVisita(1, EstadoVisita.Completada, 1, 10, 5),
            CrearVisita(2, EstadoVisita.Abandonada, 2, 11, 6)
        ]));

        // Act
        var resultado = (await service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, v =>
            v.VisitaID == 1 && v.Estado == EstadoVisita.Completada &&
            v.ItinerarioID == 1 && v.TuristaID == 10 && v.ParadaID == 5);
        Assert.Contains(resultado, v =>
            v.VisitaID == 2 && v.Estado == EstadoVisita.Abandonada &&
            v.ItinerarioID == 2 && v.TuristaID == 11 && v.ParadaID == 6);
    }

    [Fact]
    public async Task GetAllAsync_SinVisitas_DevuelveColeccionVacia()
    {
        // Arrange
        var (visitas, _, service) = CrearServicio();
        visitas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Visita>>([]));

        // Act
        var resultado = await service.GetAllAsync();

        // Assert
        Assert.Empty(resultado);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDtoMapeado()
    {
        // Arrange
        var (visitas, _, service) = CrearServicio();
        visitas.GetByIdAsync(7).Returns(Task.FromResult<Visita?>(CrearVisita(7, paradaId: 9)));

        // Act
        var resultado = await service.GetByIdAsync(7);

        // Assert
        Assert.Equal(7, resultado.VisitaID);
        Assert.Equal(9, resultado.ParadaID);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, _, service) = CrearServicio();

        // Act
        var accion = () => service.GetByIdAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Visita no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaLaVisita()
    {
        // Arrange
        var (visitas, _, service) = CrearServicio();
        var fecha = new DateTime(2026, 2, 1, 8, 30, 0, DateTimeKind.Utc);

        // Act
        await service.CreateAsync(new VisitaCreateDto(fecha, EstadoVisita.Completada, 3, 12, 8));

        // Assert
        await visitas.Received(1).AddAsync(Arg.Is<Visita>(v =>
            v.Fecha == fecha &&
            v.Estado == EstadoVisita.Completada &&
            v.ItinerarioID == 3 &&
            v.TuristaID == 12 &&
            v.ParadaID == 8));
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaTodosLosCampos()
    {
        // Arrange
        var (visitas, _, service) = CrearServicio();
        var existente = CrearVisita(1);
        visitas.GetByIdAsync(1).Returns(Task.FromResult<Visita?>(existente));
        var fecha = new DateTime(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);

        // Act
        await service.UpdateAsync(1, new VisitaCreateDto(fecha, EstadoVisita.Abandonada, 4, 15, 20));

        // Assert
        Assert.Equal(fecha, existente.Fecha);
        Assert.Equal(EstadoVisita.Abandonada, existente.Estado);
        Assert.Equal(4, existente.ItinerarioID);
        Assert.Equal(15, existente.TuristaID);
        Assert.Equal(20, existente.ParadaID);
        await visitas.Received(1).UpdateAsync(existente);
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, _, service) = CrearServicio();

        // Act
        var accion = () => service.UpdateAsync(
            99,
            new VisitaCreateDto(DateTime.UtcNow, EstadoVisita.Completada, 1, 1, 1));

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Visita no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaLaVisita()
    {
        // Arrange
        var (visitas, _, service) = CrearServicio();
        var existente = CrearVisita(1);
        visitas.GetByIdAsync(1).Returns(Task.FromResult<Visita?>(existente));

        // Act
        await service.DeleteAsync(1);

        // Assert
        await visitas.Received(1).DeleteAsync(existente);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, _, service) = CrearServicio();

        // Act
        var accion = () => service.DeleteAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Visita no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task RegistrarVisitaAsync_CuandoElItinerarioNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, itinerarios, service) = CrearServicio();
        itinerarios.GetByIdAsync(5).Returns(Task.FromResult<Itinerario?>(null));

        // Act
        var accion = () => service.RegistrarVisitaAsync(
            new RegistrarVisitaDto(5, 7, 9, EstadoVisita.Completada), 7);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task RegistrarVisitaAsync_CuandoElTuristaNoEstaAsignado_LanzaExcepcion()
    {
        // Arrange
        var (_, itinerarios, service) = CrearServicio();
        itinerarios.GetByIdAsync(5).Returns(Task.FromResult<Itinerario?>(new Itinerario { ItinerarioID = 5 }));
        itinerarios.IsTuristaAssignedAsync(5, 7).Returns(false);

        // Act
        var accion = () => service.RegistrarVisitaAsync(
            new RegistrarVisitaDto(5, 7, 9, EstadoVisita.Completada), 7);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("El turista no está asignado a este itinerario.", excepcion.Message);
    }

    [Fact]
    public async Task RegistrarVisitaAsync_CuandoYaExisteVisita_LanzaExcepcion()
    {
        // Arrange
        var (visitas, itinerarios, service) = CrearServicio();
        itinerarios.GetByIdAsync(5).Returns(Task.FromResult<Itinerario?>(new Itinerario { ItinerarioID = 5 }));
        itinerarios.IsTuristaAssignedAsync(5, 7).Returns(true);
        visitas.ExisteVisitaAsync(5, 7, 9).Returns(true);

        // Act
        var accion = () => service.RegistrarVisitaAsync(
            new RegistrarVisitaDto(5, 7, 9, EstadoVisita.Completada), 7);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal(
            "El turista ya ha registrado una visita para esta parada en este itinerario.",
            excepcion.Message);
        await visitas.DidNotReceive().AddAsync(Arg.Any<Visita>());
    }

    [Fact]
    public async Task RegistrarVisitaAsync_ConDatosValidos_AgregaLaVisitaConElTuristaDelArgumento()
    {
        // Arrange
        var (visitas, itinerarios, service) = CrearServicio();
        itinerarios.GetByIdAsync(5).Returns(Task.FromResult<Itinerario?>(new Itinerario { ItinerarioID = 5 }));
        itinerarios.IsTuristaAssignedAsync(5, 7).Returns(true);
        visitas.ExisteVisitaAsync(5, 7, 9).Returns(false);
        var antes = DateTime.UtcNow;

        // Act
        await service.RegistrarVisitaAsync(
            new RegistrarVisitaDto(5, 7, 9, EstadoVisita.Completada), 7);

        // Assert
        await visitas.Received(1).AddAsync(Arg.Is<Visita>(v =>
            v.ItinerarioID == 5 &&
            v.TuristaID == 7 &&
            v.ParadaID == 9 &&
            v.Estado == EstadoVisita.Completada &&
            v.Fecha >= antes && v.Fecha <= DateTime.UtcNow));
    }

    [Fact]
    public async Task GetByTuristaIdAsync_DevuelveSoloLasVisitasDelTurista()
    {
        // Arrange
        var (visitas, _, service) = CrearServicio();
        visitas.GetByTuristaIdAsync(10).Returns(Task.FromResult<IEnumerable<Visita>>(
        [
            CrearVisita(1, turistaId: 10),
            CrearVisita(2, turistaId: 10, paradaId: 6)
        ]));

        // Act
        var resultado = (await service.GetByTuristaIdAsync(10)).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.All(resultado, v => Assert.Equal(10, v.TuristaID));
    }

    [Fact]
    public async Task GetByGuiaIdAsync_DevuelveLasVisitasDelGuia()
    {
        // Arrange
        var (visitas, _, service) = CrearServicio();
        visitas.GetByGuiaIdAsync(1).Returns(Task.FromResult<IEnumerable<Visita>>(
        [
            CrearVisita(1, paradaId: 5),
            CrearVisita(2, paradaId: 6),
            CrearVisita(3, paradaId: 7)
        ]));

        // Act
        var resultado = (await service.GetByGuiaIdAsync(1)).ToList();

        // Assert
        Assert.Equal(3, resultado.Count);
        await visitas.Received(1).GetByGuiaIdAsync(1);
    }

    [Fact]
    public async Task RegistrarVisitaAsync_CuandoElItinerarioEsDeOtroGuia_LanzaNoAutorizado()
    {
        // Arrange
        var (visitas, itinerarios, service) = CrearServicio();
        itinerarios.GetByIdAsync(5).Returns(Task.FromResult<Itinerario?>(
            new Itinerario { ItinerarioID = 5, GuiaID = 2 }));

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<NoAutorizadoException>(
            () => service.RegistrarVisitaAsync(
                new RegistrarVisitaDto(5, 7, 9, EstadoVisita.Completada), 7, 3));
        Assert.Contains("otro guía", excepcion.Message);
        await visitas.DidNotReceive().AddAsync(Arg.Any<Visita>());
        await itinerarios.DidNotReceive().IsTuristaAssignedAsync(
            Arg.Any<int>(), Arg.Any<int>());
    }

    [Fact]
    public async Task RegistrarVisitaAsync_CuandoElGuiaEsDuenio_AgregaLaVisita()
    {
        // Arrange
        var (visitas, itinerarios, service) = CrearServicio();
        itinerarios.GetByIdAsync(5).Returns(Task.FromResult<Itinerario?>(
            new Itinerario { ItinerarioID = 5, GuiaID = 3 }));
        itinerarios.IsTuristaAssignedAsync(5, 7).Returns(true);
        visitas.ExisteVisitaAsync(5, 7, 9).Returns(false);

        // Act
        await service.RegistrarVisitaAsync(
            new RegistrarVisitaDto(5, 7, 9, EstadoVisita.Completada), 7, 3);

        // Assert
        await visitas.Received(1).AddAsync(Arg.Is<Visita>(v =>
            v.ItinerarioID == 5 &&
            v.TuristaID == 7 &&
            v.ParadaID == 9 &&
            v.Estado == EstadoVisita.Completada));
    }

    private static (IVisitaRepository visitas, IItinerarioRepository itinerarios, IDistributedCache cache, VisitaService service) CrearServicioConCache()
    {
        var visitas = Substitute.For<IVisitaRepository>();
        var itinerarios = Substitute.For<IItinerarioRepository>();
        var cache = Substitute.For<IDistributedCache>();

        var service = new VisitaService(visitas, itinerarios, cache);

        return (visitas, itinerarios, cache, service);
    }
    [Fact]
    public async Task UpdateAsync_CuandoLaVisitaTieneValoracion_InvalidaCacheRF04()
    {
        var (visitas, _, cache, service) = CrearServicioConCache();

        var existente = CrearVisita();
        existente.Valoracion = new Valoracion();

        visitas.GetByIdAsync(1).Returns(existente);

        await service.UpdateAsync(
            1,
            new VisitaCreateDto(
                DateTime.UtcNow,
                EstadoVisita.Completada,
                1, 10, 5));

        await cache.Received(1).RemoveAsync(
            "satisfaccion-esfuerzo",
            Arg.Any<CancellationToken>());
    }
    [Fact]
    public async Task DeleteAsync_CuandoLaVisitaTieneValoracion_InvalidaCacheRF04()
    {
        var (visitas, _, cache, service) = CrearServicioConCache();

        var existente = CrearVisita();
        existente.Valoracion = new Valoracion();

        visitas.GetByIdAsync(1).Returns(existente);

        await service.DeleteAsync(1);

        await cache.Received(1).RemoveAsync(
            "satisfaccion-esfuerzo",
            Arg.Any<CancellationToken>());
    }
    [Fact]
    public async Task UpdateAsync_CuandoLaVisitaNoTieneValoracion_NoInvalidaCacheRF04()
    {
        var (visitas, _, cache, service) = CrearServicioConCache();

        var existente = CrearVisita();
        visitas.GetByIdAsync(1).Returns(existente);

        await service.UpdateAsync(
            1,
            new VisitaCreateDto(
                DateTime.UtcNow,
                EstadoVisita.Completada,
                1, 10, 5));

        await cache.DidNotReceive().RemoveAsync(
            "satisfaccion-esfuerzo",
            Arg.Any<CancellationToken>());
    }
}
