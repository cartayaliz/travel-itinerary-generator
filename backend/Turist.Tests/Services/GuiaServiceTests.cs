using NSubstitute;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Usuario.Guia;
using Turist.Services.Services;
using Xunit;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

public class GuiaServiceTests
{
    private static GuiaTuristico CrearGuia(int id = 1, string nombre = "Guía 1") =>
        new()
        {
            UsuarioID = id,
            Nombre = nombre,
            UserName = "guia1",
            Especialidad = "Cultural",
            PasswordHash = "hash-antiguo"
        };

    [Fact]
    public async Task GetAllAsync_SoloDevuelveGuias()
    {
        // Arrange
        var repositorio = Substitute.For<IGuiaRepository>();
        repositorio.GetAllAsync().Returns(Task.FromResult<IEnumerable<Usuario>>(
        [
            CrearGuia(1, "Guía 1"),
            new Turista { UsuarioID = 2, Nombre = "Turista" },
            CrearGuia(3, "Guía 2")
        ]));
        var service = new GuiaService(repositorio);

        // Act
        var resultado = (await service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, g => g.UsuarioID == 1 && g.Nombre == "Guía 1" && g.Especialidad == "Cultural");
        Assert.Contains(resultado, g => g.UsuarioID == 3);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoEsGuia_DevuelveElDto()
    {
        // Arrange
        var repositorio = Substitute.For<IGuiaRepository>();
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(CrearGuia(1, "Guía 1")));
        var service = new GuiaService(repositorio);

        // Act
        var resultado = await service.GetByIdAsync(1);

        // Assert
        Assert.Equal(1, resultado.UsuarioID);
        Assert.Equal("Guía 1", resultado.Nombre);
        Assert.Equal("guia1", resultado.UserName);
        Assert.Equal("Cultural", resultado.Especialidad);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoEsGuia_LanzaExcepcion()
    {
        // Arrange
        var repositorio = Substitute.For<IGuiaRepository>();
        repositorio.GetByIdAsync(2).Returns(Task.FromResult<Usuario?>(
            new Turista { UsuarioID = 2, Nombre = "Turista" }));
        var service = new GuiaService(repositorio);

        // Act
        var accion = () => service.GetByIdAsync(2);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("El usuario no es un Guía o no existe.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_HasheaLaContrasenaYAgregaElGuia()
    {
        // Arrange
        var repositorio = Substitute.For<IGuiaRepository>();
        var service = new GuiaService(repositorio);

        // Act
        await service.CreateAsync(new GuiaCreateDto("Guía Nuevo", "guia_nuevo", "Secreta123", "Aventura"));

        // Assert
        await repositorio.Received(1).AddAsync(Arg.Is<Usuario>(u =>
            u is GuiaTuristico &&
            u.Nombre == "Guía Nuevo" &&
            u.UserName == "guia_nuevo" &&
            ((GuiaTuristico)u).Especialidad == "Aventura" &&
            u.PasswordHash != "Secreta123" &&
            BCrypt.Net.BCrypt.Verify("Secreta123", u.PasswordHash)));
    }

    [Fact]
    public async Task UpdateAsync_SinContrasena_ConservaElHashExistente()
    {
        // Arrange
        var repositorio = Substitute.For<IGuiaRepository>();
        var guia = CrearGuia(1, "Antiguo");
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(guia));
        var service = new GuiaService(repositorio);

        // Act
        await service.UpdateAsync(1, new GuiaCreateDto("Nuevo", "guia_nuevo", "", "Gastronomía"));

        // Assert
        Assert.Equal("Nuevo", guia.Nombre);
        Assert.Equal("guia_nuevo", guia.UserName);
        Assert.Equal("Gastronomía", guia.Especialidad);
        Assert.Equal("hash-antiguo", guia.PasswordHash);
        await repositorio.Received(1).UpdateAsync(guia);
    }

    [Fact]
    public async Task UpdateAsync_ConContrasena_ReemplazaElHash()
    {
        // Arrange
        var repositorio = Substitute.For<IGuiaRepository>();
        var guia = CrearGuia(1);
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(guia));
        var service = new GuiaService(repositorio);

        // Act
        await service.UpdateAsync(1, new GuiaCreateDto("Guía", "guia1", "NuevaClave", "Cultural"));

        // Assert
        Assert.NotEqual("hash-antiguo", guia.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("NuevaClave", guia.PasswordHash));
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoEsGuia_LanzaExcepcion()
    {
        // Arrange
        var repositorio = Substitute.For<IGuiaRepository>();
        repositorio.GetByIdAsync(2).Returns(Task.FromResult<Usuario?>(
            new JefeOperaciones { UsuarioID = 2, Nombre = "Jefe" }));
        var service = new GuiaService(repositorio);

        // Act
        var accion = () => service.UpdateAsync(2, new GuiaCreateDto("X", "x", "y", "z"));

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("El usuario no es un Guía o no existe.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoEsGuia_EliminaElUsuario()
    {
        // Arrange
        var repositorio = Substitute.For<IGuiaRepository>();
        var guia = CrearGuia(1);
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(guia));
        var service = new GuiaService(repositorio);

        // Act
        await service.DeleteAsync(1);

        // Assert
        await repositorio.Received(1).DeleteAsync(guia);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoEsGuia_LanzaExcepcion()
    {
        // Arrange
        var repositorio = Substitute.For<IGuiaRepository>();
        repositorio.GetByIdAsync(2).Returns(Task.FromResult<Usuario?>(
            new Turista { UsuarioID = 2, Nombre = "Turista" }));
        var service = new GuiaService(repositorio);

        // Act
        var accion = () => service.DeleteAsync(2);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("El usuario no es un Guía o no existe.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarPaquetesAutorizadosAsync_LimpiaYVuelveAAsignar()
    {
        // Arrange
        var repositorio = Substitute.For<IGuiaRepository>();
        var service = new GuiaService(repositorio);

        // Act
        await service.AsignarPaquetesAutorizadosAsync(5, [new(1), new(2)]);

        // Assert
        await repositorio.Received(1).LimpiarPaquetesAutorizadosAsync(5);
        await repositorio.Received(1).AsignarPaquetesAutorizadosAsync(Arg.Is<List<Guia_Paquete>>(lista =>
            lista.Count == 2 &&
            lista.All(g => g.GuiaID == 5) &&
            lista.Select(g => g.PaqueteID).SequenceEqual(new[] { 1, 2 })));
    }
}
