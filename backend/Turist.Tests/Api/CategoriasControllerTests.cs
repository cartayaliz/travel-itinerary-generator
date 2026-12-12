using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Services.DTOs.Categoria;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class CategoriasControllerTests
{
    private static CategoriaResponseDto CrearDto(int id = 1) =>
        new(id, "Cultural");

    private static CategoriaCreateDto CrearCreateDto() =>
        new("Cultural");

    private static CategoriasController CrearControlador(ICategoriaService service) =>
        new CategoriasController(service).ConUsuario(1, "JefeOperaciones");

    [Fact]
    public async Task GetAll_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<ICategoriaService>();
        var categorias = new[] { CrearDto(1), CrearDto(2) };
        service.GetAllAsync().Returns(Task.FromResult<IEnumerable<CategoriaResponseDto>>(categorias));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(categorias, ok.Value);
    }

    [Fact]
    public async Task GetAll_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<ICategoriaService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<CategoriaResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
        Assert.Equal("fallo", error.Value);
    }

    [Fact]
    public async Task GetById_CuandoExiste_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<ICategoriaService>();
        service.GetByIdAsync(1).Returns(Task.FromResult(CrearDto()));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal(1, Assert.IsType<CategoriaResponseDto>(ok.Value).CategoriaID);
    }

    [Fact]
    public async Task GetById_CuandoElServicioFalla_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<ICategoriaService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<CategoriaResponseDto>(new Exception("Categoría no encontrada")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado.Result);
        Assert.Equal("Categoría no encontrada", notFound.Value);
    }

    [Fact]
    public async Task Create_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<ICategoriaService>();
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
        var service = Substitute.For<ICategoriaService>();
        service.CreateAsync(Arg.Any<CategoriaCreateDto>()).Returns(
            Task.FromException(new Exception("Nombre duplicado")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Create(CrearCreateDto());

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Nombre duplicado", badRequest.Value);
    }

    [Fact]
    public async Task Update_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<ICategoriaService>();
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
        var service = Substitute.For<ICategoriaService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<CategoriaCreateDto>()).Returns(
            Task.FromException(new Exception("No existe")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Update(99, CrearCreateDto());

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("No existe", badRequest.Value);
    }

    [Fact]
    public async Task Delete_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<ICategoriaService>();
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
        var service = Substitute.For<ICategoriaService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new Exception("Categoría no encontrada")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Delete(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        Assert.Equal("Categoría no encontrada", notFound.Value);
    }
}
