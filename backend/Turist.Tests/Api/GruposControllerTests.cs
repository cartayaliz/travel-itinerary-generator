using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Services.DTOs.Grupo;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class GruposControllerTests
{
    private static GrupoResponseDto CrearDto(int id = 1) =>
        new(id, "Familia");

    private static GrupoCreateDto CrearCreateDto() =>
        new("Familia");

    private static GruposController CrearControlador(IGrupoService service) =>
        new GruposController(service).ConUsuario(1, "JefeOperaciones");

    [Fact]
    public async Task GetAll_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IGrupoService>();
        var grupos = new[] { CrearDto(1), CrearDto(2) };
        service.GetAllAsync().Returns(Task.FromResult<IEnumerable<GrupoResponseDto>>(grupos));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(grupos, ok.Value);
    }

    [Fact]
    public async Task GetAll_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IGrupoService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<GrupoResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => controlador.GetAll());
    }

    [Fact]
    public async Task GetById_CuandoExiste_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IGrupoService>();
        service.GetByIdAsync(1).Returns(Task.FromResult(CrearDto()));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal("Familia", Assert.IsType<GrupoResponseDto>(ok.Value).Nombre);
    }

    [Fact]
    public async Task GetById_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IGrupoService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<GrupoResponseDto>(
                new EntidadNoEncontradaException("Grupo no encontrado")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.GetById(99));
        Assert.Equal("Grupo no encontrado", excepcion.Message);
    }

    [Fact]
    public async Task Create_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IGrupoService>();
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
    public async Task Create_CuandoHayReglaDeNegocio_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IGrupoService>();
        service.CreateAsync(Arg.Any<GrupoCreateDto>()).Returns(
            Task.FromException(new ReglaDeNegocioException("Grupo duplicado")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.Create(CrearCreateDto()));
        Assert.Equal("Grupo duplicado", excepcion.Message);
    }

    [Fact]
    public async Task Update_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IGrupoService>();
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
    public async Task Update_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IGrupoService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<GrupoCreateDto>()).Returns(
            Task.FromException(new EntidadNoEncontradaException("No existe")));
        var controlador = CrearControlador(service);

        // Act & Assert
        await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Update(99, CrearCreateDto()));
    }

    [Fact]
    public async Task Delete_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IGrupoService>();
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
        var service = Substitute.For<IGrupoService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new EntidadNoEncontradaException("Grupo no encontrado")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Delete(99));
        Assert.Equal("Grupo no encontrado", excepcion.Message);
    }

    [Fact]
    public async Task ReemplazarMiembros_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IGrupoService>();
        var dto = new GrupoMiembrosDto([4, 5]);
        service.ReemplazarMiembrosAsync(1, dto.TuristaIds).Returns(Task.CompletedTask);
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.ReemplazarMiembros(1, dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).ReemplazarMiembrosAsync(1, dto.TuristaIds);
    }

    [Fact]
    public async Task ReemplazarMiembros_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IGrupoService>();
        service.ReemplazarMiembrosAsync(99, Arg.Any<List<int>>()).Returns(
            Task.FromException(new EntidadNoEncontradaException("Grupo no encontrado.")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.ReemplazarMiembros(99, new GrupoMiembrosDto([4])));
        Assert.Equal("Grupo no encontrado.", excepcion.Message);
    }

    [Fact]
    public void Mutaciones_SoloPermitenLosRolesGuiaYJefe()
    {
        // Arrange
        var tipo = typeof(GruposController);
        var metodos = new[]
        {
            tipo.GetMethod(nameof(GruposController.Create))!,
            tipo.GetMethod(nameof(GruposController.Update))!,
            tipo.GetMethod(nameof(GruposController.Delete))!,
            tipo.GetMethod(nameof(GruposController.ReemplazarMiembros))!,
        };

        // Act & Assert
        foreach (var metodo in metodos)
        {
            var atributo = metodo.GetCustomAttribute<AuthorizeAttribute>();
            Assert.NotNull(atributo);
            Assert.Equal("JefeOperaciones,GuiaTuristico", atributo!.Roles);
        }
    }
}
