using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Domain.Enums;
using Turist.Services.DTOs.Visita;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class VisitasControllerTests
{
    private static VisitaResponseDto CrearDto(int id = 1) =>
        new(id, new DateTime(2026, 1, 12, 9, 0, 0, DateTimeKind.Utc),
            EstadoVisita.Completada, 1, 10, 1);

    private static VisitaCreateDto CrearCreateDto() =>
        new(new DateTime(2026, 1, 12, 9, 0, 0, DateTimeKind.Utc),
            EstadoVisita.Completada, 1, 10, 1);

    private static VisitasController CrearControlador(IVisitaService service) =>
        new VisitasController(service).ConUsuario(2, "JefeOperaciones");

    [Fact]
    public async Task GetAll_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var visitas = new[] { CrearDto(1), CrearDto(2) };
        service.GetAllAsync().Returns(Task.FromResult<IEnumerable<VisitaResponseDto>>(visitas));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(visitas, ok.Value);
    }

    [Fact]
    public async Task GetAll_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<VisitaResponseDto>>(new Exception("fallo")));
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
        var service = Substitute.For<IVisitaService>();
        service.GetByIdAsync(1).Returns(Task.FromResult(CrearDto()));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal(10, Assert.IsType<VisitaResponseDto>(ok.Value).TuristaID);
    }

    [Fact]
    public async Task GetById_CuandoElServicioFalla_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<VisitaResponseDto>(new Exception("Visita no encontrada")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado.Result);
        Assert.Equal("Visita no encontrada", notFound.Value);
    }

    [Fact]
    public async Task Create_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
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
        var service = Substitute.For<IVisitaService>();
        service.CreateAsync(Arg.Any<VisitaCreateDto>()).Returns(
            Task.FromException(new Exception("Visita duplicada")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Create(CrearCreateDto());

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Visita duplicada", badRequest.Value);
    }

    [Fact]
    public async Task Update_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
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
        var service = Substitute.For<IVisitaService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<VisitaCreateDto>()).Returns(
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
        var service = Substitute.For<IVisitaService>();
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
        var service = Substitute.For<IVisitaService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new Exception("Visita no encontrada")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Delete(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        Assert.Equal("Visita no encontrada", notFound.Value);
    }

    [Fact]
    public async Task GetMisItinerariosGuia_ConGuiaAutenticado_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var visitas = new[] { CrearDto() };
        service.GetByGuiaIdAsync(7).Returns(
            Task.FromResult<IEnumerable<VisitaResponseDto>>(visitas));
        var controlador = new VisitasController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.GetMisItinerariosGuia();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(visitas, ok.Value);
        await service.Received(1).GetByGuiaIdAsync(7);
    }

    [Fact]
    public async Task GetMisItinerariosGuia_SinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var controlador = new VisitasController(service).SinAutenticar();

        // Act
        var resultado = await controlador.GetMisItinerariosGuia();

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(resultado.Result);
        Assert.Contains("No se pudo identificar",
            (string)ControllerTestHelper.Propiedad(unauthorized.Value, "mensaje")!);
    }

    [Fact]
    public async Task GetMisItinerariosGuia_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        service.GetByGuiaIdAsync(7).Returns(
            Task.FromException<IEnumerable<VisitaResponseDto>>(new Exception("fallo")));
        var controlador = new VisitasController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.GetMisItinerariosGuia();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public async Task GetMisVisitas_ConTuristaAutenticado_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var visitas = new[] { CrearDto() };
        service.GetByTuristaIdAsync(10).Returns(
            Task.FromResult<IEnumerable<VisitaResponseDto>>(visitas));
        var controlador = new VisitasController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.GetMisVisitas();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(visitas, ok.Value);
        await service.Received(1).GetByTuristaIdAsync(10);
    }

    [Fact]
    public async Task GetMisVisitas_SinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var controlador = new VisitasController(service).SinAutenticar();

        // Act
        var resultado = await controlador.GetMisVisitas();

        // Assert
        Assert.IsType<UnauthorizedObjectResult>(resultado.Result);
    }

    [Fact]
    public async Task GetMisVisitas_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        service.GetByTuristaIdAsync(10).Returns(
            Task.FromException<IEnumerable<VisitaResponseDto>>(new Exception("fallo")));
        var controlador = new VisitasController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.GetMisVisitas();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public async Task RegistrarVisita_ConTuristaAutenticado_UsaElIdentificadorDelToken()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var dto = new RegistrarVisitaDto(1, 99, 1, EstadoVisita.Completada);
        service.RegistrarVisitaAsync(dto, 10).Returns(Task.CompletedTask);
        var controlador = new VisitasController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.RegistrarVisita(dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).RegistrarVisitaAsync(dto, 10);
    }

    [Fact]
    public async Task RegistrarVisita_ConTuristaSinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var controlador = new VisitasController(service).SinAutenticar();

        // Act
        var resultado = await controlador.RegistrarVisita(
            new RegistrarVisitaDto(1, 10, 1, EstadoVisita.Completada));

        // Assert
        Assert.IsType<UnauthorizedObjectResult>(resultado);
        await service.DidNotReceive().RegistrarVisitaAsync(
            Arg.Any<RegistrarVisitaDto>(), Arg.Any<int>());
    }

    [Fact]
    public async Task RegistrarVisita_ConGuiaYTuristaIndicado_UsaElTuristaDelDto()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var dto = new RegistrarVisitaDto(1, 11, 1, EstadoVisita.Completada);
        service.RegistrarVisitaAsync(dto, 11).Returns(Task.CompletedTask);
        var controlador = new VisitasController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.RegistrarVisita(dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).RegistrarVisitaAsync(dto, 11);
    }

    [Fact]
    public async Task RegistrarVisita_ConGuiaYTuristaInvalido_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var controlador = new VisitasController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.RegistrarVisita(
            new RegistrarVisitaDto(1, 0, 1, EstadoVisita.Completada));

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Contains("TuristaID válido",
            (string)ControllerTestHelper.Propiedad(badRequest.Value, "mensaje")!);
        await service.DidNotReceive().RegistrarVisitaAsync(
            Arg.Any<RegistrarVisitaDto>(), Arg.Any<int>());
    }

    [Fact]
    public async Task RegistrarVisita_CuandoElServicioFalla_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        service.RegistrarVisitaAsync(Arg.Any<RegistrarVisitaDto>(), Arg.Any<int>())
            .Returns(Task.FromException(new Exception("Visita duplicada")));
        var controlador = new VisitasController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.RegistrarVisita(
            new RegistrarVisitaDto(1, 10, 1, EstadoVisita.Completada));

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Visita duplicada",
            ControllerTestHelper.Propiedad(badRequest.Value, "mensaje"));
    }
}
