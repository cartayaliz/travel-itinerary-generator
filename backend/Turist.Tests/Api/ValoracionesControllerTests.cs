using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Services.DTOs.Valoracion;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class ValoracionesControllerTests
{
    private static ValoracionResponseDto CrearDto(int id = 1) =>
        new(id, "Excelente", new DateTime(2026, 1, 12, 12, 0, 0, DateTimeKind.Utc),
            5, 10, 1, 1);

    private static ValoracionCreateDto CrearCreateDto() =>
        new("Excelente", new DateTime(2026, 1, 12, 12, 0, 0, DateTimeKind.Utc),
            5, 10, 1, 1);

    private static ValoracionesController CrearControlador(IValoracionService service) =>
        new ValoracionesController(service).ConUsuario(1, "JefeOperaciones");

    [Fact]
    public async Task GetAll_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        var valoraciones = new[] { CrearDto(1), CrearDto(2) };
        service.GetAllAsync().Returns(
            Task.FromResult<IEnumerable<ValoracionResponseDto>>(valoraciones));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(valoraciones, ok.Value);
    }

    [Fact]
    public async Task GetAll_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<ValoracionResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => controlador.GetAll());
    }

    [Fact]
    public async Task GetById_CuandoExiste_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        service.GetByIdAsync(1).Returns(Task.FromResult(CrearDto()));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal(5, Assert.IsType<ValoracionResponseDto>(ok.Value).Puntuacion);
    }

    [Fact]
    public async Task GetById_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<ValoracionResponseDto>(
                new EntidadNoEncontradaException("Valoración no encontrada")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.GetById(99));
        Assert.Equal("Valoración no encontrada", excepcion.Message);
    }

    [Fact]
    public async Task Create_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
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
        var service = Substitute.For<IValoracionService>();
        service.CreateAsync(Arg.Any<ValoracionCreateDto>()).Returns(
            Task.FromException(new ReglaDeNegocioException("Puntuación inválida")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.Create(CrearCreateDto()));
        Assert.Equal("Puntuación inválida", excepcion.Message);
    }

    [Fact]
    public async Task Update_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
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
        var service = Substitute.For<IValoracionService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<ValoracionCreateDto>()).Returns(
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
        var service = Substitute.For<IValoracionService>();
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
        var service = Substitute.For<IValoracionService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new EntidadNoEncontradaException("Valoración no encontrada")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Delete(99));
        Assert.Equal("Valoración no encontrada", excepcion.Message);
    }

    [Fact]
    public async Task GetMisValoraciones_ConTuristaAutenticado_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        var valoraciones = new[] { CrearDto() };
        service.GetByTuristaIdAsync(10).Returns(
            Task.FromResult<IEnumerable<ValoracionResponseDto>>(valoraciones));
        var controlador = new ValoracionesController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.GetMisValoraciones();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(valoraciones, ok.Value);
        await service.Received(1).GetByTuristaIdAsync(10);
    }

    [Fact]
    public async Task GetMisValoraciones_SinIdentificador_PropagaUnauthorizedAccessException()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        var controlador = new ValoracionesController(service).SinAutenticar();

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => controlador.GetMisValoraciones());
        Assert.Contains("No se pudo identificar", excepcion.Message);
    }

    [Fact]
    public async Task GetMisValoraciones_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        service.GetByTuristaIdAsync(10).Returns(
            Task.FromException<IEnumerable<ValoracionResponseDto>>(new Exception("fallo")));
        var controlador = new ValoracionesController(service).ConUsuario(10, "Turista");

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => controlador.GetMisValoraciones());
    }

    [Fact]
    public async Task Valorar_ConTuristaAutenticado_UsaElIdentificadorDelToken()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        var dto = new ValorarDto(1, null, 5, "Excelente");
        service.ValorarAsync(dto, 10).Returns(Task.CompletedTask);
        var controlador = new ValoracionesController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.Valorar(dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).ValorarAsync(dto, 10);
    }

    [Fact]
    public async Task Valorar_SinIdentificador_PropagaUnauthorizedAccessException()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        var controlador = new ValoracionesController(service).SinAutenticar();

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => controlador.Valorar(new ValorarDto(1, null, 5, "Excelente")));
        Assert.Contains("No se pudo identificar", excepcion.Message);
        await service.DidNotReceive().ValorarAsync(
            Arg.Any<ValorarDto>(), Arg.Any<int>());
    }

    [Fact]
    public async Task Valorar_CuandoHayReglaDeNegocio_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        service.ValorarAsync(Arg.Any<ValorarDto>(), Arg.Any<int>())
            .Returns(Task.FromException(new ReglaDeNegocioException("Ya valorado")));
        var controlador = new ValoracionesController(service).ConUsuario(10, "Turista");

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.Valorar(new ValorarDto(1, null, 5, "Excelente")));
        Assert.Equal("Ya valorado", excepcion.Message);
    }
}
