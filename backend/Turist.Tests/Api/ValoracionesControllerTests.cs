using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Services.DTOs.Valoracion;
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
    public async Task GetAll_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<ValoracionResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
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
    public async Task GetById_CuandoElServicioFalla_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<ValoracionResponseDto>(
                new Exception("Valoración no encontrada")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado.Result);
        Assert.Equal("Valoración no encontrada", notFound.Value);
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
    public async Task Create_CuandoElServicioFalla_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        service.CreateAsync(Arg.Any<ValoracionCreateDto>()).Returns(
            Task.FromException(new Exception("Puntuación inválida")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Create(CrearCreateDto());

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Puntuación inválida", badRequest.Value);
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
    public async Task Update_CuandoElServicioFalla_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<ValoracionCreateDto>()).Returns(
            Task.FromException(new Exception("No existe")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Update(99, CrearCreateDto());

        // Assert
        Assert.IsType<BadRequestObjectResult>(resultado);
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
    public async Task Delete_CuandoElServicioFalla_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new Exception("Valoración no encontrada")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Delete(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        Assert.Equal("Valoración no encontrada", notFound.Value);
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
    public async Task GetMisValoraciones_SinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        var controlador = new ValoracionesController(service).SinAutenticar();

        // Act
        var resultado = await controlador.GetMisValoraciones();

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(resultado.Result);
        Assert.Contains("No se pudo identificar",
            (string)ControllerTestHelper.Propiedad(unauthorized.Value, "mensaje")!);
    }

    [Fact]
    public async Task GetMisValoraciones_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        service.GetByTuristaIdAsync(10).Returns(
            Task.FromException<IEnumerable<ValoracionResponseDto>>(new Exception("fallo")));
        var controlador = new ValoracionesController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.GetMisValoraciones();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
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
    public async Task Valorar_SinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        var controlador = new ValoracionesController(service).SinAutenticar();

        // Act
        var resultado = await controlador.Valorar(new ValorarDto(1, null, 5, "Excelente"));

        // Assert
        Assert.IsType<UnauthorizedObjectResult>(resultado);
        await service.DidNotReceive().ValorarAsync(
            Arg.Any<ValorarDto>(), Arg.Any<int>());
    }

    [Fact]
    public async Task Valorar_CuandoElServicioFalla_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IValoracionService>();
        service.ValorarAsync(Arg.Any<ValorarDto>(), Arg.Any<int>())
            .Returns(Task.FromException(new Exception("Ya valorado")));
        var controlador = new ValoracionesController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.Valorar(new ValorarDto(1, null, 5, "Excelente"));

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Ya valorado",
            ControllerTestHelper.Propiedad(badRequest.Value, "mensaje"));
    }
}
