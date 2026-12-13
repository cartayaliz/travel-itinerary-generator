using NSubstitute;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Grupo;
using Turist.Services.Services;
using Xunit;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

public class GrupoServiceTests
{
    private static Grupo CrearGrupo(int id = 1, string nombre = "Familia García") =>
        new() { GrupoID = id, Nombre = nombre };

    [Fact]
    public async Task GetAllAsync_ConGrupos_DevuelveTodosLosDtos()
    {
        // Arrange
        var repositorio = Substitute.For<IGrupoRepository>();
        repositorio.GetAllAsync().Returns(Task.FromResult<IEnumerable<Grupo>>(
        [
            CrearGrupo(1, "Familia García"),
            CrearGrupo(2, "Amigos")
        ]));
        var service = new GrupoService(repositorio);

        // Act
        var resultado = (await service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, g => g.GrupoID == 1 && g.Nombre == "Familia García");
        Assert.Contains(resultado, g => g.GrupoID == 2 && g.Nombre == "Amigos");
    }

    [Fact]
    public async Task GetAllAsync_SinGrupos_DevuelveColeccionVacia()
    {
        // Arrange
        var repositorio = Substitute.For<IGrupoRepository>();
        repositorio.GetAllAsync().Returns(Task.FromResult<IEnumerable<Grupo>>([]));
        var service = new GrupoService(repositorio);

        // Act
        var resultado = await service.GetAllAsync();

        // Assert
        Assert.Empty(resultado);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDto()
    {
        // Arrange
        var repositorio = Substitute.For<IGrupoRepository>();
        repositorio.GetByIdAsync(7).Returns(Task.FromResult<Grupo?>(CrearGrupo(7, "Compañeros")));
        var service = new GrupoService(repositorio);

        // Act
        var resultado = await service.GetByIdAsync(7);

        // Assert
        Assert.Equal(7, resultado.GrupoID);
        Assert.Equal("Compañeros", resultado.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new GrupoService(Substitute.For<IGrupoRepository>());

        // Act
        var accion = () => service.GetByIdAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Grupo no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaElGrupo()
    {
        // Arrange
        var repositorio = Substitute.For<IGrupoRepository>();
        var service = new GrupoService(repositorio);

        // Act
        await service.CreateAsync(new GrupoCreateDto("Familia Pérez"));

        // Assert
        await repositorio.Received(1).AddAsync(Arg.Is<Grupo>(g => g.Nombre == "Familia Pérez"));
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaElNombre()
    {
        // Arrange
        var repositorio = Substitute.For<IGrupoRepository>();
        var grupo = CrearGrupo(1, "Antiguo");
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<Grupo?>(grupo));
        var service = new GrupoService(repositorio);

        // Act
        await service.UpdateAsync(1, new GrupoCreateDto("Nuevo"));

        // Assert
        Assert.Equal("Nuevo", grupo.Nombre);
        await repositorio.Received(1).UpdateAsync(grupo);
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new GrupoService(Substitute.For<IGrupoRepository>());

        // Act
        var accion = () => service.UpdateAsync(99, new GrupoCreateDto("Nuevo"));

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Grupo no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaElGrupo()
    {
        // Arrange
        var repositorio = Substitute.For<IGrupoRepository>();
        var grupo = CrearGrupo(1);
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<Grupo?>(grupo));
        var service = new GrupoService(repositorio);

        // Act
        await service.DeleteAsync(1);

        // Assert
        await repositorio.Received(1).DeleteAsync(grupo);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new GrupoService(Substitute.For<IGrupoRepository>());

        // Act
        var accion = () => service.DeleteAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Grupo no encontrado.", excepcion.Message);
    }
}
