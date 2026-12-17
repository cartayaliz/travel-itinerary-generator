using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Services.DTOs.Usuario.Guia;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class GuiasControllerTests
{
    private static GuiaResponseDto CrearDto(int id = 1) =>
        new(id, "Guía 1", "guia1", "General");

    private static GuiaCreateDto CrearCreateDto() =>
        new("Guía 2", "guia2", "Clave123", "Aventura");

    private static GuiasController CrearControlador(IGuiaService service) =>
        new GuiasController(service).ConUsuario(1, "JefeOperaciones");

    [Fact]
    public async Task GetAll_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IGuiaService>();
        var guias = new[] { CrearDto(1), CrearDto(2) };
        service.GetAllAsync().Returns(Task.FromResult<IEnumerable<GuiaResponseDto>>(guias));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(guias, ok.Value);
    }

    [Fact]
    public async Task GetAll_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IGuiaService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<GuiaResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => controlador.GetAll());
    }

    [Fact]
    public async Task Create_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IGuiaService>();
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
        var service = Substitute.For<IGuiaService>();
        service.CreateAsync(Arg.Any<GuiaCreateDto>()).Returns(
            Task.FromException(new ReglaDeNegocioException("El usuario ya existe")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.Create(CrearCreateDto()));
        Assert.Equal("El usuario ya existe", excepcion.Message);
    }

    [Fact]
    public async Task AsignarPaquetesAutorizados_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IGuiaService>();
        var dto = new List<AsignarPaqueteAGuiaDto> { new(1), new(2) };
        service.AsignarPaquetesAutorizadosAsync(1, dto).Returns(Task.CompletedTask);
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarPaquetesAutorizados(1, dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).AsignarPaquetesAutorizadosAsync(1, dto);
    }

    [Fact]
    public async Task AsignarPaquetesAutorizados_CuandoHayReglaDeNegocio_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IGuiaService>();
        service.AsignarPaquetesAutorizadosAsync(
                Arg.Any<int>(), Arg.Any<List<AsignarPaqueteAGuiaDto>>())
            .Returns(Task.FromException(new ReglaDeNegocioException("Paquete inexistente")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.AsignarPaquetesAutorizados(
                1, [new AsignarPaqueteAGuiaDto(99)]));
        Assert.Equal("Paquete inexistente", excepcion.Message);
    }
}
