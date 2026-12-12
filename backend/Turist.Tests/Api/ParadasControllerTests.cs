using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Domain.Enums;
using Turist.Services.DTOs.Parada;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class ParadasControllerTests
{
    private static ParadaResponseDto CrearDto(int id = 1) =>
        new(id, "Tour Catedral", 23.1, -82.4, 1, 1, TipoParada.Actividad,
            null, null, "Visita", "Medio", new TimeOnly(9, 0), 60);

    private static ParadaCreateDto CrearCreateDto() =>
        new("Tour Catedral", 23.1, -82.4, 1, 1, TipoParada.Actividad,
            null, null, "Visita", "Medio", new TimeOnly(9, 0), 60);

    private static ParadasController CrearControlador(IParadaService service) =>
        new ParadasController(service).ConUsuario(1, "GuiaTuristico");

    [Fact]
    public async Task GetAll_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
        var paradas = new[] { CrearDto(1), CrearDto(2) };
        service.GetAllAsync().Returns(Task.FromResult<IEnumerable<ParadaResponseDto>>(paradas));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(paradas, ok.Value);
    }

    [Fact]
    public async Task GetAll_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<ParadaResponseDto>>(new Exception("fallo")));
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
        var service = Substitute.For<IParadaService>();
        service.GetByIdAsync(1).Returns(Task.FromResult(CrearDto()));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal("Tour Catedral", Assert.IsType<ParadaResponseDto>(ok.Value).Nombre);
    }

    [Fact]
    public async Task GetById_CuandoElServicioFalla_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<ParadaResponseDto>(new Exception("Parada no encontrada")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado.Result);
        Assert.Equal("Parada no encontrada", notFound.Value);
    }

    [Fact]
    public async Task Create_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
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
        var service = Substitute.For<IParadaService>();
        service.CreateAsync(Arg.Any<ParadaCreateDto>()).Returns(
            Task.FromException(new Exception("Categoría inexistente")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Create(CrearCreateDto());

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Categoría inexistente", badRequest.Value);
    }

    [Fact]
    public async Task Update_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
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
        var service = Substitute.For<IParadaService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<ParadaCreateDto>()).Returns(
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
        var service = Substitute.For<IParadaService>();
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
        var service = Substitute.For<IParadaService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new Exception("Parada no encontrada")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Delete(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        Assert.Equal("Parada no encontrada", notFound.Value);
    }
}
