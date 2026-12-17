using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Services.DTOs.Usuario.Turista;
using Turist.Services.Exceptions;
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
    public async Task Create_CuandoHayReglaDeNegocio_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        service.CreateAsync(Arg.Any<TuristaCreateDto>()).Returns(
            Task.FromException(new ReglaDeNegocioException("El usuario ya existe")));
        var controlador = new TuristasController(service).SinAutenticar();

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.Create(CrearCreateDto()));
        Assert.Equal("El usuario ya existe", excepcion.Message);
    }

    [Fact]
    public async Task AsignarPaquetes_ConGuiaAutenticado_UsaElIdentificadorDelToken()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        var dto = new List<AsignarPaqueteATuristaDto> { new(1), new(2) };
        service.ObtenerIdPorUserNameAsync("turista1").Returns(Task.FromResult(10));
        service.AsignarPaquetesAsync(10, dto, 7).Returns(Task.CompletedTask);
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarPaquetesPorUserName("turista1", dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).ObtenerIdPorUserNameAsync("turista1");
        await service.Received(1).AsignarPaquetesAsync(10, dto, 7);
    }

    [Fact]
    public async Task AsignarPaquetes_SinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        var controlador = new TuristasController(service).SinAutenticar();

        // Act
        var resultado = await controlador.AsignarPaquetesPorUserName(
            "marta", [new AsignarPaqueteATuristaDto(1)]);

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(resultado);
        Assert.Contains("No se pudo identificar",
            (string)ControllerTestHelper.Propiedad(unauthorized.Value, "mensaje")!);
        await service.DidNotReceive().AsignarPaquetesAsync(
            Arg.Any<int>(), Arg.Any<List<AsignarPaqueteATuristaDto>>(), Arg.Any<int>());
    }

    [Fact]
    public async Task AsignarPaquetes_CuandoNoEstaAutorizado_PropagaNoAutorizado()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        service.AsignarPaquetesAsync(
                Arg.Any<int>(), Arg.Any<List<AsignarPaqueteATuristaDto>>(), Arg.Any<int>())
            .Returns(Task.FromException(
                new NoAutorizadoException("No puedes asignar este paquete")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<NoAutorizadoException>(
            () => controlador.AsignarPaquetesPorUserName(
                "marta", [new AsignarPaqueteATuristaDto(99)]));
        Assert.Equal("No puedes asignar este paquete", excepcion.Message);
    }

    [Fact]
    public async Task AsignarPaquetes_CuandoHayReglaDeNegocio_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        service.AsignarPaquetesAsync(
                Arg.Any<int>(), Arg.Any<List<AsignarPaqueteATuristaDto>>(), Arg.Any<int>())
            .Returns(Task.FromException(new ReglaDeNegocioException("Paquete inexistente")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.AsignarPaquetesPorUserName(
                "marta", [new AsignarPaqueteATuristaDto(99)]));
        Assert.Equal("Paquete inexistente", excepcion.Message);
    }

    [Fact]
    public async Task GetAll_CuandoHayTuristas_DevuelveOkConLaLista()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        var turistas = new List<TuristaResponseDto>
        {
            new(1, "Marta López", "marta", 35, null),
            new(2, "Ana Pérez", "ana", 28, 5)
        };
        service.GetAllAsync().Returns(turistas);
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        var lista = Assert.IsAssignableFrom<IEnumerable<TuristaResponseDto>>(ok.Value);
        Assert.Equal(2, lista.Count());
        Assert.Contains(lista, t => t.UserName == "ana" && t.GrupoID == 5);
        await service.Received(1).GetAllAsync();
    }

    [Fact]
    public async Task GetAll_CuandoNoHayTuristas_DevuelveOkVacio()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        service.GetAllAsync().Returns(new List<TuristaResponseDto>());
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        var lista = Assert.IsAssignableFrom<IEnumerable<TuristaResponseDto>>(ok.Value);
        Assert.Empty(lista);
    }

    [Fact]
    public void GetAll_SoloPermiteLosRolesGuiaYJefe()
    {
        // Arrange
        var metodo = typeof(TuristasController)
            .GetMethod(nameof(TuristasController.GetAll))!;

        // Act
        var atributo = metodo.GetCustomAttribute<AuthorizeAttribute>();

        // Assert
        Assert.NotNull(atributo);
        Assert.Equal("GuiaTuristico,JefeOperaciones", atributo!.Roles);
    }

    [Fact]
    public async Task GetPerfil_ConTuristaAutenticado_DevuelveOkConElPerfil()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        var perfil = new TuristaPerfilDto(7, "Marta", "marta", 35, 2, "Familia García", []);
        service.GetPerfilAsync(7).Returns(perfil);
        var controlador = new TuristasController(service).ConUsuario(7, "Turista");

        // Act
        var resultado = await controlador.GetPerfil();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(perfil, ok.Value);
        await service.Received(1).GetPerfilAsync(7);
    }

    [Fact]
    public async Task GetPerfil_SinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<ITuristaService>();
        var controlador = new TuristasController(service).SinAutenticar();

        // Act
        var resultado = await controlador.GetPerfil();

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(resultado.Result);
        Assert.Contains("No se pudo identificar",
            (string)ControllerTestHelper.Propiedad(unauthorized.Value, "mensaje")!);
        await service.DidNotReceive().GetPerfilAsync(Arg.Any<int>());
    }

    [Fact]
    public void GetPerfil_SoloPermiteElRolTurista()
    {
        // Arrange
        var metodo = typeof(TuristasController)
            .GetMethod(nameof(TuristasController.GetPerfil))!;

        // Act
        var atributo = metodo.GetCustomAttribute<AuthorizeAttribute>();

        // Assert
        Assert.NotNull(atributo);
        Assert.Equal("Turista", atributo!.Roles);
    }
}
