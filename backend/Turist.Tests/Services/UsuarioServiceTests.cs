using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.Services;
using Xunit;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

public class UsuarioServiceTests
{
    [Fact]
    public async Task GetAllAsync_MapeaElRolSegunElTipoDeUsuario()
    {
        // Arrange
        var repositorio = Substitute.For<IUsuarioRepository>();
        repositorio.GetAllAsync().Returns(Task.FromResult<IEnumerable<Usuario>>(
        [
            new GuiaTuristico { UsuarioID = 1, Nombre = "Guía", UserName = "guia" },
            new Turista { UsuarioID = 2, Nombre = "Turista", UserName = "turista" },
            new JefeOperaciones { UsuarioID = 3, Nombre = "Jefe", UserName = "jefe" }
        ]));
        var service = new UsuarioService(repositorio);

        // Act
        var resultado = (await service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(3, resultado.Count);
        Assert.Equal(TipoUsuario.Guia, Assert.Single(resultado, u => u.UsuarioID == 1).TipoUsuario);
        Assert.Equal(TipoUsuario.Turista, Assert.Single(resultado, u => u.UsuarioID == 2).TipoUsuario);
        Assert.Equal(TipoUsuario.JefeOperaciones, Assert.Single(resultado, u => u.UsuarioID == 3).TipoUsuario);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDtoConRol()
    {
        // Arrange
        var repositorio = Substitute.For<IUsuarioRepository>();
        repositorio.GetByIdAsync(2).Returns(Task.FromResult<Usuario?>(
            new Turista { UsuarioID = 2, Nombre = "Ana", UserName = "ana" }));
        var service = new UsuarioService(repositorio);

        // Act
        var resultado = await service.GetByIdAsync(2);

        // Assert
        Assert.Equal(2, resultado.UsuarioID);
        Assert.Equal("Ana", resultado.Nombre);
        Assert.Equal("ana", resultado.UserName);
        Assert.Equal(TipoUsuario.Turista, resultado.TipoUsuario);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new UsuarioService(Substitute.For<IUsuarioRepository>());

        // Act
        var accion = () => service.GetByIdAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Usuario no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaElUsuario()
    {
        // Arrange
        var repositorio = Substitute.For<IUsuarioRepository>();
        var usuario = new GuiaTuristico { UsuarioID = 1, Nombre = "Guía" };
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(usuario));
        var service = new UsuarioService(repositorio);

        // Act
        await service.DeleteAsync(1);

        // Assert
        await repositorio.Received(1).DeleteAsync(usuario);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new UsuarioService(Substitute.For<IUsuarioRepository>());

        // Act
        var accion = () => service.DeleteAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Usuario no encontrado.", excepcion.Message);
    }
}
