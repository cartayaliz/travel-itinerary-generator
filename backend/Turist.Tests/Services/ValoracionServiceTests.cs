using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Valoracion;
using Turist.Services.Services;
using Microsoft.Extensions.Caching.Distributed;
using Xunit;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

public class ValoracionServiceTests
{
    private static Valoracion CrearValoracion(
        int id = 1,
        int puntuacion = 5,
        int turistaId = 10,
        int? itinerarioId = 1,
        int? visitaId = null) =>
        new()
        {
            ValoracionID = id,
            Comentario = "Comentario original",
            Fecha = new DateTime(2026, 1, 12, 12, 0, 0, DateTimeKind.Utc),
            Puntuacion = puntuacion,
            TuristaID = turistaId,
            ItinerarioID = itinerarioId,
            VisitaID = visitaId
        };

    private static Visita CrearVisita(
        int id = 5,
        int turistaId = 10,
        EstadoVisita estado = EstadoVisita.Completada) =>
        new()
        {
            VisitaID = id,
            TuristaID = turistaId,
            ItinerarioID = 1,
            ParadaID = 1,
            Estado = estado
        };

    private static (IValoracionRepository valoraciones, IVisitaRepository visitas, IItinerarioRepository itinerarios, ValoracionService service) CrearServicio()
    {
        var valoraciones = Substitute.For<IValoracionRepository>();
        var visitas = Substitute.For<IVisitaRepository>();
        var itinerarios = Substitute.For<IItinerarioRepository>();
        var cache = Substitute.For<IDistributedCache>();

        var service = new ValoracionService(
            valoraciones,
            visitas,
            itinerarios,
            cache
        );

        return (valoraciones, visitas, itinerarios, service);
    }

    [Fact]
    public async Task GetAllAsync_ConValoraciones_DevuelveTodosLosDtos()
    {
        // Arrange
        var (valoraciones, _, _, service) = CrearServicio();
        valoraciones.GetAllAsync().Returns(Task.FromResult<IEnumerable<Valoracion>>(
        [
            CrearValoracion(1, 5, 10, 1, null),
            CrearValoracion(2, 3, 11, null, 5)
        ]));

        // Act
        var resultado = (await service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, v => v.ValoracionID == 1 && v.Puntuacion == 5 && v.ItinerarioID == 1);
        Assert.Contains(resultado, v => v.ValoracionID == 2 && v.VisitaID == 5);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDtoMapeado()
    {
        // Arrange
        var (valoraciones, _, _, service) = CrearServicio();
        valoraciones.GetByIdAsync(3).Returns(Task.FromResult<Valoracion?>(
            CrearValoracion(3, 4, 12, null, 8)));

        // Act
        var resultado = await service.GetByIdAsync(3);

        // Assert
        Assert.Equal(3, resultado.ValoracionID);
        Assert.Equal(4, resultado.Puntuacion);
        Assert.Equal(12, resultado.TuristaID);
        Assert.Null(resultado.ItinerarioID);
        Assert.Equal(8, resultado.VisitaID);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, _, _, service) = CrearServicio();

        // Act
        var accion = () => service.GetByIdAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Valoración no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConItinerarioYVisita_LanzaExcepcion()
    {
        // Arrange
        var (_, _, _, service) = CrearServicio();

        // Act
        var accion = () => service.CreateAsync(new ValoracionCreateDto(
            "Comentario", DateTime.UtcNow, 5, 10, 1, 2));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal(
            "La valoración debe estar asociada a un Itinerario o a una Visita (no a ambos).",
            excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_SinItinerarioNiVisita_LanzaExcepcion()
    {
        // Arrange
        var (_, _, _, service) = CrearServicio();

        // Act
        var accion = () => service.CreateAsync(new ValoracionCreateDto(
            "Comentario", DateTime.UtcNow, 5, 10, null, null));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal(
            "La valoración debe estar asociada a un Itinerario o a una Visita (no a ambos).",
            excepcion.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    public async Task CreateAsync_ConPuntuacionFueraDeRango_LanzaExcepcion(int puntuacion)
    {
        // Arrange
        var (_, _, _, service) = CrearServicio();

        // Act
        var accion = () => service.CreateAsync(new ValoracionCreateDto(
            "Comentario", DateTime.UtcNow, puntuacion, 10, 1, null));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("La puntuación debe estar entre 1 y 5.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaLaValoracion()
    {
        // Arrange
        var (valoraciones, _, _, service) = CrearServicio();
        var fecha = new DateTime(2026, 2, 1, 9, 0, 0, DateTimeKind.Utc);

        // Act
        await service.CreateAsync(new ValoracionCreateDto("Muy bien", fecha, 4, 11, 3, null));

        // Assert
        await valoraciones.Received(1).AddAsync(Arg.Is<Valoracion>(v =>
            v.Comentario == "Muy bien" &&
            v.Fecha == fecha &&
            v.Puntuacion == 4 &&
            v.TuristaID == 11 &&
            v.ItinerarioID == 3 &&
            v.VisitaID == null));
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, _, _, service) = CrearServicio();

        // Act
        var accion = () => service.UpdateAsync(99, new ValoracionCreateDto(
            "Comentario", DateTime.UtcNow, 4, 10, 1, null));

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Valoración no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task UpdateAsync_ConItinerarioYVisita_LanzaExcepcion()
    {
        // Arrange
        var (valoraciones, _, _, service) = CrearServicio();
        valoraciones.GetByIdAsync(1).Returns(
            Task.FromResult<Valoracion?>(CrearValoracion(1, 2, 10, 1, null)));

        // Act
        var accion = () => service.UpdateAsync(1, new ValoracionCreateDto(
            "Comentario", DateTime.UtcNow, 5, 10, 1, 2));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal(
            "La valoración debe estar asociada a un Itinerario o a una Visita (no a ambos).",
            excepcion.Message);
        await valoraciones.DidNotReceive().UpdateAsync(Arg.Any<Valoracion>());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task UpdateAsync_ConPuntuacionFueraDeRango_LanzaExcepcion(int puntuacion)
    {
        // Arrange
        var (valoraciones, _, _, service) = CrearServicio();
        valoraciones.GetByIdAsync(1).Returns(
            Task.FromResult<Valoracion?>(CrearValoracion(1, 2, 10, 1, null)));

        // Act
        var accion = () => service.UpdateAsync(1, new ValoracionCreateDto(
            "Comentario", DateTime.UtcNow, puntuacion, 10, 1, null));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("La puntuación debe estar entre 1 y 5.", excepcion.Message);
        await valoraciones.DidNotReceive().UpdateAsync(Arg.Any<Valoracion>());
    }

    [Fact]
    public async Task UpdateAsync_ConDatosValidos_ActualizaLaValoracion()
    {
        // Arrange
        var (valoraciones, _, _, service) = CrearServicio();
        var existente = CrearValoracion(1, 2, 10, 1, null);
        valoraciones.GetByIdAsync(1).Returns(Task.FromResult<Valoracion?>(existente));
        var fecha = new DateTime(2026, 2, 3, 10, 0, 0, DateTimeKind.Utc);

        // Act
        await service.UpdateAsync(1, new ValoracionCreateDto("Mejorado", fecha, 5, 10, null, 7));

        // Assert
        Assert.Equal("Mejorado", existente.Comentario);
        Assert.Equal(fecha, existente.Fecha);
        Assert.Equal(5, existente.Puntuacion);
        Assert.Null(existente.ItinerarioID);
        Assert.Equal(7, existente.VisitaID);
        await valoraciones.Received(1).UpdateAsync(existente);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaLaValoracion()
    {
        // Arrange
        var (valoraciones, _, _, service) = CrearServicio();
        var existente = CrearValoracion(1);
        valoraciones.GetByIdAsync(1).Returns(Task.FromResult<Valoracion?>(existente));

        // Act
        await service.DeleteAsync(1);

        // Assert
        await valoraciones.Received(1).DeleteAsync(existente);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, _, _, service) = CrearServicio();

        // Act
        var accion = () => service.DeleteAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Valoración no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task ValorarAsync_ConItinerarioYVisita_LanzaExcepcion()
    {
        // Arrange
        var (_, _, _, service) = CrearServicio();

        // Act
        var accion = () => service.ValorarAsync(new ValorarDto(1, 5, 4, "Bien"), 10);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal(
            "La valoración debe estar asociada a un Itinerario o a una Visita (no a ambos).",
            excepcion.Message);
    }

    [Fact]
    public async Task ValorarAsync_SinItinerarioNiVisita_LanzaExcepcion()
    {
        // Arrange
        var (_, _, _, service) = CrearServicio();

        // Act
        var accion = () => service.ValorarAsync(new ValorarDto(null, null, 4, "Bien"), 10);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal(
            "La valoración debe estar asociada a un Itinerario o a una Visita (no a ambos).",
            excepcion.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task ValorarAsync_ConPuntuacionFueraDeRango_LanzaExcepcion(int puntuacion)
    {
        // Arrange
        var (_, _, _, service) = CrearServicio();

        // Act
        var accion = () => service.ValorarAsync(
            new ValorarDto(1, null, puntuacion, "Bien"), 10);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("La puntuación debe estar entre 1 y 5.", excepcion.Message);
    }

    [Fact]
    public async Task ValorarAsync_CuandoLaVisitaNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, visitas, _, service) = CrearServicio();
        visitas.GetByIdAsync(5).Returns(Task.FromResult<Visita?>(null));

        // Act
        var accion = () => service.ValorarAsync(
            new ValorarDto(null, 5, 4, "Bien"), 10);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Visita no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task ValorarAsync_CuandoLaVisitaEsDeOtroTurista_LanzaExcepcion()
    {
        // Arrange
        var (_, visitas, _, service) = CrearServicio();
        visitas.GetByIdAsync(5).Returns(Task.FromResult<Visita?>(CrearVisita(5, turistaId: 99)));

        // Act
        var accion = () => service.ValorarAsync(
            new ValorarDto(null, 5, 4, "Bien"), 10);

        // Assert
        var excepcion = await Assert.ThrowsAsync<NoAutorizadoException>(accion);
        Assert.Equal("No puedes valorar una visita que no es tuya.", excepcion.Message);
    }

    [Fact]
    public async Task ValorarAsync_CuandoLaVisitaNoEstaCompletada_LanzaExcepcion()
    {
        // Arrange
        var (_, visitas, _, service) = CrearServicio();
        visitas.GetByIdAsync(5).Returns(Task.FromResult<Visita?>(
            CrearVisita(5, 10, EstadoVisita.Abandonada)));

        // Act
        var accion = () => service.ValorarAsync(
            new ValorarDto(null, 5, 4, "Bien"), 10);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("Solo puedes valorar visitas completadas.", excepcion.Message);
    }

    [Fact]
    public async Task ValorarAsync_CuandoExisteValoracionDeVisita_LaActualizaSinCrearOtra()
    {
        // Arrange
        var (valoraciones, visitas, _, service) = CrearServicio();
        visitas.GetByIdAsync(5).Returns(Task.FromResult<Visita?>(CrearVisita(5)));
        var existente = CrearValoracion(1, 2, 10, null, 5);
        valoraciones.GetByVisitaAndTuristaAsync(10, 5).Returns(Task.FromResult<Valoracion?>(existente));
        var antes = DateTime.UtcNow;

        // Act
        await service.ValorarAsync(new ValorarDto(null, 5, 4, "Actualizado"), 10);

        // Assert
        Assert.Equal(4, existente.Puntuacion);
        Assert.Equal("Actualizado", existente.Comentario);
        Assert.InRange(existente.Fecha, antes, DateTime.UtcNow);
        await valoraciones.Received(1).UpdateAsync(existente);
        await valoraciones.DidNotReceive().AddAsync(Arg.Any<Valoracion>());
    }

    [Fact]
    public async Task ValorarAsync_CuandoNoExisteValoracionDeVisita_LaCrea()
    {
        // Arrange
        var (valoraciones, visitas, _, service) = CrearServicio();
        visitas.GetByIdAsync(5).Returns(Task.FromResult<Visita?>(CrearVisita(5)));

        // Act
        await service.ValorarAsync(new ValorarDto(null, 5, 4, "Primera vez"), 10);

        // Assert
        await valoraciones.Received(1).AddAsync(Arg.Is<Valoracion>(v =>
            v.Puntuacion == 4 &&
            v.Comentario == "Primera vez" &&
            v.TuristaID == 10 &&
            v.VisitaID == 5 &&
            v.ItinerarioID == null));
    }

    [Fact]
    public async Task ValorarAsync_CuandoElTuristaNoEstaAsignadoAlItinerario_LanzaExcepcion()
    {
        // Arrange
        var (_, _, itinerarios, service) = CrearServicio();
        itinerarios.IsTuristaAssignedAsync(7, 10).Returns(false);

        // Act
        var accion = () => service.ValorarAsync(
            new ValorarDto(7, null, 4, "Bien"), 10);

        // Assert
        var excepcion = await Assert.ThrowsAsync<NoAutorizadoException>(accion);
        Assert.Equal("No estás asignado a este itinerario.", excepcion.Message);
    }

    [Fact]
    public async Task ValorarAsync_CuandoExisteValoracionDeItinerario_LaActualiza()
    {
        // Arrange
        var (valoraciones, _, itinerarios, service) = CrearServicio();
        itinerarios.IsTuristaAssignedAsync(7, 10).Returns(true);
        var existente = CrearValoracion(2, 1, 10, 7, null);
        valoraciones.GetByItinerarioAndTuristaAsync(10, 7)
            .Returns(Task.FromResult<Valoracion?>(existente));

        // Act
        await service.ValorarAsync(new ValorarDto(7, null, 5, "Genial"), 10);

        // Assert
        Assert.Equal(5, existente.Puntuacion);
        Assert.Equal("Genial", existente.Comentario);
        await valoraciones.Received(1).UpdateAsync(existente);
        await valoraciones.DidNotReceive().AddAsync(Arg.Any<Valoracion>());
    }

    [Fact]
    public async Task ValorarAsync_CuandoNoExisteValoracionDeItinerario_LaCrea()
    {
        // Arrange
        var (valoraciones, _, itinerarios, service) = CrearServicio();
        itinerarios.IsTuristaAssignedAsync(7, 10).Returns(true);

        // Act
        await service.ValorarAsync(new ValorarDto(7, null, 5, "Genial"), 10);

        // Assert
        await valoraciones.Received(1).AddAsync(Arg.Is<Valoracion>(v =>
            v.Puntuacion == 5 &&
            v.Comentario == "Genial" &&
            v.TuristaID == 10 &&
            v.ItinerarioID == 7 &&
            v.VisitaID == null));
    }

    [Fact]
    public async Task GetByTuristaIdAsync_DevuelveLasValoracionesDelTurista()
    {
        // Arrange
        var (valoraciones, _, _, service) = CrearServicio();
        valoraciones.GetByTuristaIdAsync(10).Returns(Task.FromResult<IEnumerable<Valoracion>>(
        [
            CrearValoracion(1, turistaId: 10),
            CrearValoracion(2, turistaId: 10)
        ]));

        // Act
        var resultado = (await service.GetByTuristaIdAsync(10)).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.All(resultado, v => Assert.Equal(10, v.TuristaID));
    }
}
