using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Domain.Enums;
using Turist.Services.DTOs.Parada;
using Turist.Services.Exceptions;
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

    private static ParadasController CrearControladorJefe(IParadaService service) =>
        new ParadasController(service).ConUsuario(1, "JefeOperaciones");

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
    public async Task GetAll_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<ParadaResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => controlador.GetAll());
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
    public async Task GetById_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<ParadaResponseDto>(
                new EntidadNoEncontradaException("Parada no encontrada")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.GetById(99));
        Assert.Equal("Parada no encontrada", excepcion.Message);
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
    public async Task Create_CuandoHayReglaDeNegocio_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
        service.CreateAsync(Arg.Any<ParadaCreateDto>()).Returns(
            Task.FromException(new ReglaDeNegocioException("Categoría inexistente")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.Create(CrearCreateDto()));
        Assert.Equal("Categoría inexistente", excepcion.Message);
    }

    [Fact]
    public async Task Update_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
        var dto = CrearCreateDto();
        service.UpdateAsync(1, dto).Returns(Task.CompletedTask);
        var controlador = CrearControladorJefe(service);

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
        var service = Substitute.For<IParadaService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<ParadaCreateDto>()).Returns(
            Task.FromException(new EntidadNoEncontradaException("No existe")));
        var controlador = CrearControladorJefe(service);

        // Act & Assert
        await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Update(99, CrearCreateDto()));
    }

    [Fact]
    public async Task Delete_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
        service.DeleteAsync(1).Returns(Task.CompletedTask);
        var controlador = CrearControladorJefe(service);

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
        var service = Substitute.For<IParadaService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new EntidadNoEncontradaException("Parada no encontrada")));
        var controlador = CrearControladorJefe(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Delete(99));
        Assert.Equal("Parada no encontrada", excepcion.Message);
    }

    [Fact]
    public async Task Update_CuandoLaParadaEsDeOtroGuia_DevuelveForbid()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
        service.GetByIdAsync(2).Returns(Task.FromResult(CrearDto(2) with { GuiaID = 2 }));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Update(2, CrearCreateDto());

        // Assert
        Assert.IsType<ForbidResult>(resultado);
        await service.DidNotReceive().UpdateAsync(
            Arg.Any<int>(), Arg.Any<ParadaCreateDto>());
    }

    [Fact]
    public async Task Delete_CuandoLaParadaEsDeOtroGuia_DevuelveForbid()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
        service.GetByIdAsync(2).Returns(Task.FromResult(CrearDto(2) with { GuiaID = 2 }));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Delete(2);

        // Assert
        Assert.IsType<ForbidResult>(resultado);
        await service.DidNotReceive().DeleteAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task Create_ComoGuia_FuerzaSuIdentificador()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
        var dto = CrearCreateDto() with { GuiaID = 99 };
        var controlador = CrearControlador(service);

        // Act
        await controlador.Create(dto);

        // Assert
        await service.Received(1).CreateAsync(dto with { GuiaID = 1 });
    }

    [Fact]
    public async Task Create_ComoJefe_RespetaElGuiaIndicado()
    {
        // Arrange
        var service = Substitute.For<IParadaService>();
        var dto = CrearCreateDto() with { GuiaID = 99 };
        var controlador = CrearControladorJefe(service);

        // Act
        await controlador.Create(dto);

        // Assert
        await service.Received(1).CreateAsync(dto);
    }
}
