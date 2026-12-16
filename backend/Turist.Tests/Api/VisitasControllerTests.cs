using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Domain.Enums;
using Turist.Services.DTOs.Visita;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class VisitasControllerTests
{
    private static VisitaResponseDto CrearDto(int id = 1) =>
        new(id, new DateTime(2026, 1, 12, 9, 0, 0, DateTimeKind.Utc),
            EstadoVisita.Completada, 1, "turista10", 1);

    private static VisitaCreateDto CrearCreateDto() =>
        new(new DateTime(2026, 1, 12, 9, 0, 0, DateTimeKind.Utc),
            EstadoVisita.Completada, 1, 10, 1);

    private static VisitasController CrearControlador(IVisitaService service) =>
        new VisitasController(service).ConUsuario(2, "JefeOperaciones");

    [Fact]
    public async Task GetAll_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var visitas = new[] { CrearDto(1), CrearDto(2) };
        service.GetAllAsync().Returns(Task.FromResult<IEnumerable<VisitaResponseDto>>(visitas));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(visitas, ok.Value);
    }

    [Fact]
    public async Task GetAll_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<VisitaResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => controlador.GetAll());
    }

    [Fact]
    public async Task GetById_CuandoExiste_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        service.GetByIdAsync(1).Returns(Task.FromResult(CrearDto()));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal("turista10", Assert.IsType<VisitaResponseDto>(ok.Value).TuristaUserName);
    }

    [Fact]
    public async Task GetById_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<VisitaResponseDto>(
                new EntidadNoEncontradaException("Visita no encontrada")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.GetById(99));
        Assert.Equal("Visita no encontrada", excepcion.Message);
    }

    [Fact]
    public async Task Create_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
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
        var service = Substitute.For<IVisitaService>();
        service.CreateAsync(Arg.Any<VisitaCreateDto>()).Returns(
            Task.FromException(new ReglaDeNegocioException("Visita duplicada")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.Create(CrearCreateDto()));
        Assert.Equal("Visita duplicada", excepcion.Message);
    }

    [Fact]
    public async Task Update_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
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
        var service = Substitute.For<IVisitaService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<VisitaCreateDto>()).Returns(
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
        var service = Substitute.For<IVisitaService>();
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
        var service = Substitute.For<IVisitaService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new EntidadNoEncontradaException("Visita no encontrada")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Delete(99));
        Assert.Equal("Visita no encontrada", excepcion.Message);
    }

    [Fact]
    public async Task GetMisItinerariosGuia_ConGuiaAutenticado_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var visitas = new[] { CrearDto() };
        service.GetByGuiaIdAsync(7).Returns(
            Task.FromResult<IEnumerable<VisitaResponseDto>>(visitas));
        var controlador = new VisitasController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.GetMisItinerariosGuia();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(visitas, ok.Value);
        await service.Received(1).GetByGuiaIdAsync(7);
    }

    [Fact]
    public async Task GetMisItinerariosGuia_SinIdentificador_PropagaUnauthorizedAccessException()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var controlador = new VisitasController(service).SinAutenticar();

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => controlador.GetMisItinerariosGuia());
        Assert.Contains("No se pudo identificar", excepcion.Message);
    }

    [Fact]
    public async Task GetMisItinerariosGuia_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        service.GetByGuiaIdAsync(7).Returns(
            Task.FromException<IEnumerable<VisitaResponseDto>>(new Exception("fallo")));
        var controlador = new VisitasController(service).ConUsuario(7, "GuiaTuristico");

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => controlador.GetMisItinerariosGuia());
    }

    [Fact]
    public async Task GetMisVisitas_ConTuristaAutenticado_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var visitas = new[] { CrearDto() };
        service.GetByTuristaIdAsync(10).Returns(
            Task.FromResult<IEnumerable<VisitaResponseDto>>(visitas));
        var controlador = new VisitasController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.GetMisVisitas();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(visitas, ok.Value);
        await service.Received(1).GetByTuristaIdAsync(10);
    }

    [Fact]
    public async Task GetMisVisitas_SinIdentificador_PropagaUnauthorizedAccessException()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var controlador = new VisitasController(service).SinAutenticar();

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => controlador.GetMisVisitas());
        Assert.Contains("No se pudo identificar", excepcion.Message);
    }

    [Fact]
    public async Task GetMisVisitas_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        service.GetByTuristaIdAsync(10).Returns(
            Task.FromException<IEnumerable<VisitaResponseDto>>(new Exception("fallo")));
        var controlador = new VisitasController(service).ConUsuario(10, "Turista");

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => controlador.GetMisVisitas());
    }

    [Fact]
    public async Task RegistrarVisita_ConTuristaAutenticado_UsaElNombreDeUsuarioDelDto()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var dto = new RegistrarVisitaDto(1, "turista10", 1, EstadoVisita.Completada);
        service.RegistrarVisitaAsync(dto).Returns(Task.CompletedTask);
        var controlador = new VisitasController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.RegistrarVisita(dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).RegistrarVisitaAsync(dto);
    }

    [Fact]
    public async Task RegistrarVisita_ConTuristaSinIdentificador_LlamaServicioConNombreDeUsuario()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var controlador = new VisitasController(service).SinAutenticar();

        // Act
        var resultado = await controlador.RegistrarVisita(
            new RegistrarVisitaDto(1, "turista10", 1, EstadoVisita.Completada));

        // Assert - El UserName viene del DTO, no del token, por lo que el método se ejecuta
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).RegistrarVisitaAsync(
            Arg.Is<RegistrarVisitaDto>(d => d.UserName == "turista10"));
    }

    [Fact]
    public async Task RegistrarVisita_ConGuiaYNombreDeUsuario_UsaElUsuarioDelDto()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var dto = new RegistrarVisitaDto(1, "turista11", 1, EstadoVisita.Completada);
        service.RegistrarVisitaAsync(dto, 7).Returns(Task.CompletedTask);
        var controlador = new VisitasController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.RegistrarVisita(dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).RegistrarVisitaAsync(dto, 7);
    }

    [Fact]
    public async Task RegistrarVisita_ConGuiaYUsuarioInvalido_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        var controlador = new VisitasController(service).ConUsuario(7, "GuiaTuristico");

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.RegistrarVisita(
                new RegistrarVisitaDto(1, "", 1, EstadoVisita.Completada)));
        Assert.Contains("nombre de usuario válido", excepcion.Message);
        await service.DidNotReceive().RegistrarVisitaAsync(
            Arg.Any<RegistrarVisitaDto>());
    }

    [Fact]
    public async Task RegistrarVisita_CuandoHayReglaDeNegocio_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IVisitaService>();
        service.RegistrarVisitaAsync(Arg.Any<RegistrarVisitaDto>())
            .Returns(Task.FromException(new ReglaDeNegocioException("Visita duplicada")));
        var controlador = new VisitasController(service).ConUsuario(10, "Turista");

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.RegistrarVisita(
                new RegistrarVisitaDto(1, "turista10", 1, EstadoVisita.Completada)));
        Assert.Equal("Visita duplicada", excepcion.Message);
    }
}
