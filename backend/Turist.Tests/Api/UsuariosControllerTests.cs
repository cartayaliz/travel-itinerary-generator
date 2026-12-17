using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Domain.Enums;
using Turist.Services.DTOs.Usuario;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class UsuariosControllerTests
{
    private static UsuarioResponseDto CrearDto(int id = 1) =>
        new(id, "Ana", "ana", TipoUsuario.Turista);

    private static UsuariosController CrearControlador(IUsuarioService service) =>
        new UsuariosController(service).ConUsuario(1, "JefeOperaciones");

    [Fact]
    public async Task GetAll_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IUsuarioService>();
        var usuarios = new[] { CrearDto(1), CrearDto(2) };
        service.GetAllAsync().Returns(Task.FromResult<IEnumerable<UsuarioResponseDto>>(usuarios));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(usuarios, ok.Value);
    }

    [Fact]
    public async Task GetAll_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IUsuarioService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<UsuarioResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<Exception>(
            () => controlador.GetAll());
        Assert.Equal("fallo", excepcion.Message);
    }

    [Fact]
    public async Task GetById_CuandoExiste_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IUsuarioService>();
        service.GetByIdAsync(1).Returns(Task.FromResult(CrearDto()));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal("ana", Assert.IsType<UsuarioResponseDto>(ok.Value).UserName);
    }

    [Fact]
    public async Task GetById_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IUsuarioService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<UsuarioResponseDto>(
                new EntidadNoEncontradaException("Usuario no encontrado")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.GetById(99));
        Assert.Equal("Usuario no encontrado", excepcion.Message);
    }

    [Fact]
    public async Task Delete_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IUsuarioService>();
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
        var service = Substitute.For<IUsuarioService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new EntidadNoEncontradaException("Usuario no encontrado")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Delete(99));
        Assert.Equal("Usuario no encontrado", excepcion.Message);
    }
}
