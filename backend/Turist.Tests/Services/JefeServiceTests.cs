using NSubstitute;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Usuario.Jefe;
using Turist.Services.Services;
using Xunit;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

public class JefeServiceTests
{
    private static JefeOperaciones CrearJefe(int id = 1, string nombre = "Jefe 1") =>
        new() { UsuarioID = id, Nombre = nombre, UserName = "jefe1", PasswordHash = "hash-antiguo" };

    [Fact]
    public async Task GetAllAsync_SoloDevuelveJefesDeOperaciones()
    {
        // Arrange
        var repositorio = Substitute.For<IUsuarioRepository>();
        repositorio.GetAllAsync().Returns(Task.FromResult<IEnumerable<Usuario>>(
        [
            CrearJefe(1, "Jefe 1"),
            new GuiaTuristico { UsuarioID = 2, Nombre = "Guía 1" },
            CrearJefe(3, "Jefe 2")
        ]));
        var service = new JefeService(repositorio);

        // Act
        var resultado = (await service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, j => j.UsuarioID == 1 && j.Nombre == "Jefe 1");
        Assert.Contains(resultado, j => j.UsuarioID == 3 && j.Nombre == "Jefe 2");
    }

    [Fact]
    public async Task GetByIdAsync_CuandoEsJefe_DevuelveElDto()
    {
        // Arrange
        var repositorio = Substitute.For<IUsuarioRepository>();
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(CrearJefe(1, "Jefe 1")));
        var service = new JefeService(repositorio);

        // Act
        var resultado = await service.GetByIdAsync(1);

        // Assert
        Assert.Equal(1, resultado.UsuarioID);
        Assert.Equal("Jefe 1", resultado.Nombre);
        Assert.Equal("jefe1", resultado.UserName);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoEsJefe_LanzaExcepcion()
    {
        // Arrange
        var repositorio = Substitute.For<IUsuarioRepository>();
        repositorio.GetByIdAsync(2).Returns(Task.FromResult<Usuario?>(
            new GuiaTuristico { UsuarioID = 2, Nombre = "Guía" }));
        var service = new JefeService(repositorio);

        // Act
        var accion = () => service.GetByIdAsync(2);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Jefe no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_HasheaLaContrasenaYAgregaElJefe()
    {
        // Arrange
        var repositorio = Substitute.For<IUsuarioRepository>();
        var service = new JefeService(repositorio);

        // Act
        await service.CreateAsync(new JefeCreateDto("Jefe Nuevo", "jefe_nuevo", "Secreta123"));

        // Assert
        await repositorio.Received(1).AddAsync(Arg.Is<Usuario>(u =>
            u is JefeOperaciones &&
            u.Nombre == "Jefe Nuevo" &&
            u.UserName == "jefe_nuevo" &&
            u.PasswordHash != "Secreta123" &&
            BCrypt.Net.BCrypt.Verify("Secreta123", u.PasswordHash)));
    }

    [Fact]
    public async Task UpdateAsync_SinContrasena_ConservaElHashExistente()
    {
        // Arrange
        var repositorio = Substitute.For<IUsuarioRepository>();
        var jefe = CrearJefe(1, "Antiguo");
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(jefe));
        var service = new JefeService(repositorio);

        // Act
        await service.UpdateAsync(1, new JefeCreateDto("Nuevo", "jefe_nuevo", ""));

        // Assert
        Assert.Equal("Nuevo", jefe.Nombre);
        Assert.Equal("jefe_nuevo", jefe.UserName);
        Assert.Equal("hash-antiguo", jefe.PasswordHash);
        await repositorio.Received(1).UpdateAsync(jefe);
    }

    [Fact]
    public async Task UpdateAsync_ConContrasena_ReemplazaElHash()
    {
        // Arrange
        var repositorio = Substitute.For<IUsuarioRepository>();
        var jefe = CrearJefe(1);
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(jefe));
        var service = new JefeService(repositorio);

        // Act
        await service.UpdateAsync(1, new JefeCreateDto("Jefe", "jefe1", "NuevaClave"));

        // Assert
        Assert.NotEqual("hash-antiguo", jefe.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("NuevaClave", jefe.PasswordHash));
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoEsJefe_LanzaExcepcion()
    {
        // Arrange
        var repositorio = Substitute.For<IUsuarioRepository>();
        repositorio.GetByIdAsync(2).Returns(Task.FromResult<Usuario?>(
            new Turista { UsuarioID = 2, Nombre = "Turista" }));
        var service = new JefeService(repositorio);

        // Act
        var accion = () => service.UpdateAsync(2, new JefeCreateDto("X", "x", "y"));

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Jefe no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoEsJefe_EliminaElUsuario()
    {
        // Arrange
        var repositorio = Substitute.For<IUsuarioRepository>();
        var jefe = CrearJefe(1);
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(jefe));
        var service = new JefeService(repositorio);

        // Act
        await service.DeleteAsync(1);

        // Assert
        await repositorio.Received(1).DeleteAsync(jefe);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoEsJefe_LanzaExcepcion()
    {
        // Arrange
        var repositorio = Substitute.For<IUsuarioRepository>();
        repositorio.GetByIdAsync(2).Returns(Task.FromResult<Usuario?>(
            new GuiaTuristico { UsuarioID = 2, Nombre = "Guía" }));
        var service = new JefeService(repositorio);

        // Act
        var accion = () => service.DeleteAsync(2);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Jefe no encontrado.", excepcion.Message);
    }
}
