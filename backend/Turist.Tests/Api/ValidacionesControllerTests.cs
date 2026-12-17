using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Domain.Enums;
using Turist.Services.DTOs.Validacion;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class ValidacionesControllerTests
{
    private static ValidacionResponseDto CrearDto(int id = 1) =>
        new(id, EstadoValidacion.Aprobado, new DateTime(2026, 1, 10),
            "Todo correcto", 1, 2);

    private static ValidacionCreateDto CrearCreateDto() =>
        new(EstadoValidacion.Aprobado, new DateTime(2026, 1, 10),
            "Todo correcto", 1, 2);

    private static ValidacionesController CrearControlador(IValidacionService service) =>
        new ValidacionesController(service).ConUsuario(2, "JefeOperaciones");

    [Fact]
    public async Task GetAll_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        var validaciones = new[] { CrearDto(1), CrearDto(2) };
        service.GetAllAsync().Returns(
            Task.FromResult<IEnumerable<ValidacionResponseDto>>(validaciones));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(validaciones, ok.Value);
    }

    [Fact]
    public async Task GetAll_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<ValidacionResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => controlador.GetAll());
    }

    [Fact]
    public async Task GetById_CuandoExiste_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        service.GetByIdAsync(1).Returns(Task.FromResult(CrearDto()));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal("Todo correcto",
            Assert.IsType<ValidacionResponseDto>(ok.Value).Observaciones);
    }

    [Fact]
    public async Task GetById_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<ValidacionResponseDto>(
                new EntidadNoEncontradaException("Validación no encontrada")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.GetById(99));
        Assert.Equal("Validación no encontrada", excepcion.Message);
    }

    [Fact]
    public async Task Create_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        var dto = CrearCreateDto();
        service.CreateAsync(dto).Returns(Task.CompletedTask);
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Create(dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).CreateAsync(dto);
    }

    [Fact]
    public async Task Create_CuandoHayReglaDeNegocio_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        service.CreateAsync(Arg.Any<ValidacionCreateDto>()).Returns(
            Task.FromException(new ReglaDeNegocioException("Itinerario inexistente")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.Create(CrearCreateDto()));
        Assert.Equal("Itinerario inexistente", excepcion.Message);
    }

    [Fact]
    public async Task Update_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        var dto = CrearCreateDto();
        service.UpdateAsync(1, dto).Returns(Task.CompletedTask);
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Update(1, dto);

        // Assert
        Assert.IsType<NoContentResult>(resultado);
        await service.Received(1).UpdateAsync(1, dto);
    }

    [Fact]
    public async Task Update_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<ValidacionCreateDto>()).Returns(
            Task.FromException(new EntidadNoEncontradaException("No existe")));
        var controlador = CrearControlador(service);

        // Act & Assert
        await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Update(99, CrearCreateDto()));
    }

    [Fact]
    public async Task Delete_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        service.DeleteAsync(1).Returns(Task.CompletedTask);
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Delete(1);

        // Assert
        Assert.IsType<NoContentResult>(resultado);
        await service.Received(1).DeleteAsync(1);
    }

    [Fact]
    public async Task Delete_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new EntidadNoEncontradaException("Validación no encontrada")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Delete(99));
        Assert.Equal("Validación no encontrada", excepcion.Message);
    }

    [Fact]
    public async Task ValidarItinerario_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        var dto = new ValidacionItinerarioDto(
            EstadoValidacion.Aprobado, new DateTime(2026, 1, 10),
            "Todo correcto", 1);
        service.ValidacionJefeDeOperaciones(2, dto).Returns(Task.CompletedTask);
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.ValidarItinerario(dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).ValidacionJefeDeOperaciones(2, dto);
    }

    [Fact]
    public async Task ValidarItinerario_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        service.ValidacionJefeDeOperaciones(Arg.Any<int>(), Arg.Any<ValidacionItinerarioDto>())
            .Returns(Task.FromException(
                new EntidadNoEncontradaException("Itinerario no encontrado")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.ValidarItinerario(
                new ValidacionItinerarioDto(
                    EstadoValidacion.Aprobado, new DateTime(2026, 1, 10),
                    "Todo correcto", 99)));
        Assert.Equal("Itinerario no encontrado", excepcion.Message);
    }

    [Fact]
    public async Task ValidarItinerario_CuandoLaOperacionEsInvalida_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        service.ValidacionJefeDeOperaciones(Arg.Any<int>(), Arg.Any<ValidacionItinerarioDto>())
            .Returns(Task.FromException(
                new ReglaDeNegocioException("No se puede validar dos veces")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.ValidarItinerario(
                new ValidacionItinerarioDto(
                    EstadoValidacion.Rechazado, new DateTime(2026, 1, 10),
                    "Duplicada", 1)));
        Assert.Equal("No se puede validar dos veces", excepcion.Message);
    }

    [Fact]
    public async Task GetItinerariosParaValidar_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        var itinerarios = new[]
        {
            new ItinerarioParaValidarDto(1, "Ruta 1", 1, "Guía 1",
                "EnRevision", "", new DateTime(2026, 1, 1), false)
        };
        service.ObtenerItinerariosParaValidarAsync().Returns(
            Task.FromResult<IEnumerable<ItinerarioParaValidarDto>>(itinerarios));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetItinerariosParaValidar();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(itinerarios, ok.Value);
    }

    [Fact]
    public async Task GetItinerariosParaValidar_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        service.ObtenerItinerariosParaValidarAsync().Returns(
            Task.FromException<IEnumerable<ItinerarioParaValidarDto>>(
                new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(
            () => controlador.GetItinerariosParaValidar());
    }

    [Fact]
    public async Task ValidarItinerario_SinClaim_PropagaUnauthorizedAccessException()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        var controlador = new ValidacionesController(service).SinAutenticar();
        var dto = new ValidacionItinerarioDto(
            EstadoValidacion.Aprobado, new DateTime(2026, 1, 10), "Todo correcto", 1);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => controlador.ValidarItinerario(dto));
        Assert.Contains("No se pudo identificar", excepcion.Message);
        await service.DidNotReceive().ValidacionJefeDeOperaciones(
            Arg.Any<int>(), Arg.Any<ValidacionItinerarioDto>());
    }

    [Fact]
    public async Task ValidarItinerario_ConIdentificadorCero_PropagaUnauthorizedAccessException()
    {
        // Arrange
        var service = Substitute.For<IValidacionService>();
        var controlador = new ValidacionesController(service).ConUsuario(0, "JefeOperaciones");
        var dto = new ValidacionItinerarioDto(
            EstadoValidacion.Aprobado, new DateTime(2026, 1, 10), "Todo correcto", 1);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => controlador.ValidarItinerario(dto));
        Assert.Contains("No se pudo identificar", excepcion.Message);
        await service.DidNotReceive().ValidacionJefeDeOperaciones(
            Arg.Any<int>(), Arg.Any<ValidacionItinerarioDto>());
    }
}
