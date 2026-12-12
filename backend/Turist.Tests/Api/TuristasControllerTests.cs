using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Services.DTOs.Usuario.Turista;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class TuristasControllerTests
{
    private static TuristaCreateDto CrearCreateDto() =>
        new("Marta", "marta", "Clave123", 35);

    private static TuristasController CrearControlador(ITuristaService service) =>
        new TuristasController(service).ConUsuario(7, "GuiaTuristico");

    [Fact]
    public async Task Create_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        var dto = CrearCreateDto();
        service.CreateAsync(dto).Returns(Task.CompletedTask);
        var controlador = new TuristasController(service).SinAutenticar();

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
        var service = Substitute.For<ITuristaService>();
        service.CreateAsync(Arg.Any<TuristaCreateDto>()).Returns(
            Task.FromException(new Exception("El usuario ya existe")));
        var controlador = new TuristasController(service).SinAutenticar();

        // Act
        var resultado = await controlador.Create(CrearCreateDto());

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("El usuario ya existe", badRequest.Value);
    }

    [Fact]
    public async Task AsignarPaquetes_ConGuiaAutenticado_UsaElIdentificadorDelToken()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        var dto = new List<AsignarPaqueteATuristaDto> { new(1), new(2) };
        service.AsignarPaquetesAsync(10, dto, 7).Returns(Task.CompletedTask);
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarPaquetes(10, dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).AsignarPaquetesAsync(10, dto, 7);
    }

    [Fact]
    public async Task AsignarPaquetes_SinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        var controlador = new TuristasController(service).SinAutenticar();

        // Act
        var resultado = await controlador.AsignarPaquetes(
            10, [new AsignarPaqueteATuristaDto(1)]);

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(resultado);
        Assert.Contains("No se pudo identificar",
            (string)ControllerTestHelper.Propiedad(unauthorized.Value, "mensaje")!);
        await service.DidNotReceive().AsignarPaquetesAsync(
            Arg.Any<int>(), Arg.Any<List<AsignarPaqueteATuristaDto>>(), Arg.Any<int>());
    }

    [Fact]
    public async Task AsignarPaquetes_CuandoNoEstaAutorizado_DevuelveForbidden()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        service.AsignarPaquetesAsync(
                Arg.Any<int>(), Arg.Any<List<AsignarPaqueteATuristaDto>>(), Arg.Any<int>())
            .Returns(Task.FromException(
                new UnauthorizedAccessException("No puedes asignar este paquete")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarPaquetes(
            10, [new AsignarPaqueteATuristaDto(99)]);

        // Assert
        var forbidden = Assert.IsType<ObjectResult>(resultado);
        Assert.Equal(403, forbidden.StatusCode);
        Assert.Equal("No puedes asignar este paquete",
            ControllerTestHelper.Propiedad(forbidden.Value, "mensaje"));
    }

    [Fact]
    public async Task AsignarPaquetes_CuandoElServicioFalla_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        service.AsignarPaquetesAsync(
                Arg.Any<int>(), Arg.Any<List<AsignarPaqueteATuristaDto>>(), Arg.Any<int>())
            .Returns(Task.FromException(new Exception("Paquete inexistente")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarPaquetes(
            10, [new AsignarPaqueteATuristaDto(99)]);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Paquete inexistente",
            ControllerTestHelper.Propiedad(badRequest.Value, "mensaje"));
    }
}
