using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Services.DTOs.Paquete;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class PaquetesControllerTests
{
    private static PaqueteResponseDto CrearDto(int id = 1) =>
        new(id, "Pack 1", "La Habana");

    private static PaqueteCreateDto CrearCreateDto() =>
        new("Pack 1", "La Habana");

    private static PaquetesController CrearControlador(IPaqueteTuristicoService service) =>
        new PaquetesController(service).ConUsuario(1, "JefeOperaciones");

    [Fact]
    public async Task GetAll_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IPaqueteTuristicoService>();
        var paquetes = new[] { CrearDto(1), CrearDto(2) };
        service.GetAllAsync().Returns(Task.FromResult<IEnumerable<PaqueteResponseDto>>(paquetes));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(paquetes, ok.Value);
    }

    [Fact]
    public async Task GetAll_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IPaqueteTuristicoService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<PaqueteResponseDto>>(new Exception("fallo")));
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
        var service = Substitute.For<IPaqueteTuristicoService>();
        service.GetByIdAsync(1).Returns(Task.FromResult(CrearDto()));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal("La Habana", Assert.IsType<PaqueteResponseDto>(ok.Value).Destino);
    }

    [Fact]
    public async Task GetById_CuandoElServicioFalla_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<IPaqueteTuristicoService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<PaqueteResponseDto>(new Exception("Paquete no encontrado")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado.Result);
        Assert.Equal("Paquete no encontrado", notFound.Value);
    }

    [Fact]
    public async Task Create_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IPaqueteTuristicoService>();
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
        var service = Substitute.For<IPaqueteTuristicoService>();
        service.CreateAsync(Arg.Any<PaqueteCreateDto>()).Returns(
            Task.FromException(new Exception("Paquete inválido")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Create(CrearCreateDto());

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Paquete inválido", badRequest.Value);
    }

    [Fact]
    public async Task Update_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IPaqueteTuristicoService>();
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
        var service = Substitute.For<IPaqueteTuristicoService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<PaqueteCreateDto>()).Returns(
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
        var service = Substitute.For<IPaqueteTuristicoService>();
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
        var service = Substitute.For<IPaqueteTuristicoService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new Exception("Paquete no encontrado")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Delete(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        Assert.Equal("Paquete no encontrado", notFound.Value);
    }

    [Fact]
    public async Task AsignarCategorias_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IPaqueteTuristicoService>();
        service.AsignarCategoriasAsync(1, Arg.Any<List<int>>()).Returns(Task.CompletedTask);
        var controlador = CrearControlador(service);
        var dto = new List<AsignarCategoriaDto>
        {
            new(1),
            new(2)
        };

        // Act
        var resultado = await controlador.AsignarCategorias(1, dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).AsignarCategoriasAsync(
            1,
            Arg.Is<List<int>>(ids => ids.SequenceEqual(new[] { 1, 2 })));
    }

    [Fact]
    public async Task AsignarCategorias_CuandoElServicioFalla_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IPaqueteTuristicoService>();
        service.AsignarCategoriasAsync(Arg.Any<int>(), Arg.Any<List<int>>()).Returns(
            Task.FromException(new Exception("Categoría inexistente")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarCategorias(
            1,
            [new AsignarCategoriaDto(99)]);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Categoría inexistente", badRequest.Value);
    }
}
