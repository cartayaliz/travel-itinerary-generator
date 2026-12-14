using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Services.DTOs.Usuario.Jefe;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class JefesControllerTests
{
    private static JefeCreateDto CrearCreateDto() =>
        new("Jefe 2", "jefe2", "Clave123");

    private static JefesController CrearControlador(IJefeService service) =>
        new JefesController(service).ConUsuario(2, "JefeOperaciones");

    [Fact]
    public async Task Create_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IJefeService>();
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
        var service = Substitute.For<IJefeService>();
        service.CreateAsync(Arg.Any<JefeCreateDto>()).Returns(
            Task.FromException(new ReglaDeNegocioException("El usuario ya existe")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.Create(CrearCreateDto()));
        Assert.Equal("El usuario ya existe", excepcion.Message);
    }
}
