using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Domain.Enums;
using Turist.Services.DTOs.Modificacion;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class ModificacionesControllerTests
{
    private static ModificacionResponseDto CrearDto(int id = 1) =>
        new(id, new DateTime(2026, 1, 13), null, EstadoModificacion.Pendiente,
            "Cambio solicitado", "Itinerario Test", "turista10", null);

    private static ModificacionCreateDto CrearCreateDto() =>
        new(new DateTime(2026, 1, 13), null, EstadoModificacion.Pendiente,
            "Cambio solicitado", 1, 10, null);

    private static ModificacionesController CrearControlador(IModificacionService service) =>
        new ModificacionesController(service).ConUsuario(1, "JefeOperaciones");

    [Fact]
    public async Task GetAll_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        var modificaciones = new[] { CrearDto(1), CrearDto(2) };
        service.GetAllAsync().Returns(
            Task.FromResult<IEnumerable<ModificacionResponseDto>>(modificaciones));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(modificaciones, ok.Value);
    }

    [Fact]
    public async Task GetAll_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<ModificacionResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => controlador.GetAll());
    }

    [Fact]
    public async Task GetById_CuandoExiste_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.GetByIdAsync(1).Returns(Task.FromResult(CrearDto()));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        var dto = Assert.IsType<ModificacionResponseDto>(ok.Value);
        Assert.Equal("Itinerario Test", dto.ItinerarioNombre);
        Assert.Equal("turista10", dto.TuristaUserName);
    }

    [Fact]
    public async Task GetById_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<ModificacionResponseDto>(
                new EntidadNoEncontradaException("Modificación no encontrada")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.GetById(99));
        Assert.Equal("Modificación no encontrada", excepcion.Message);
    }

    [Fact]
    public async Task Create_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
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
        var service = Substitute.For<IModificacionService>();
        service.CreateAsync(Arg.Any<ModificacionCreateDto>()).Returns(
            Task.FromException(new ReglaDeNegocioException("Modificación inválida")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.Create(CrearCreateDto()));
        Assert.Equal("Modificación inválida", excepcion.Message);
    }

    [Fact]
    public async Task Update_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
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
        var service = Substitute.For<IModificacionService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<ModificacionCreateDto>()).Returns(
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
        var service = Substitute.For<IModificacionService>();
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
        var service = Substitute.For<IModificacionService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new EntidadNoEncontradaException("Modificación no encontrada")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Delete(99));
        Assert.Equal("Modificación no encontrada", excepcion.Message);
    }

    [Fact]
    public async Task GetMisSolicitudesGuia_ConGuiaAutenticado_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        var solicitudes = new[] { CrearDto() };
        service.GetByGuiaIdAsync(7).Returns(
            Task.FromResult<IEnumerable<ModificacionResponseDto>>(solicitudes));
        var controlador = new ModificacionesController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.GetMisSolicitudesGuia();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(solicitudes, ok.Value);
        await service.Received(1).GetByGuiaIdAsync(7);
    }

    [Fact]
    public async Task GetMisSolicitudesGuia_SinIdentificador_PropagaUnauthorizedAccessException()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        var controlador = new ModificacionesController(service).SinAutenticar();

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => controlador.GetMisSolicitudesGuia());
        Assert.Contains("No se pudo identificar", excepcion.Message);
    }

    [Fact]
    public async Task GetMisSolicitudesGuia_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.GetByGuiaIdAsync(7).Returns(
            Task.FromException<IEnumerable<ModificacionResponseDto>>(new Exception("fallo")));
        var controlador = new ModificacionesController(service).ConUsuario(7, "GuiaTuristico");

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => controlador.GetMisSolicitudesGuia());
    }

    [Fact]
    public async Task Responder_ConGuiaAutenticado_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.ResponderModificacionGuiaAsync(1, 1, EstadoModificacion.Aprobada)
            .Returns(Task.CompletedTask);
        var controlador = new ModificacionesController(service).ConUsuario(1, "GuiaTuristico");

        // Act
        var resultado = await controlador.Responder(1,
            new ResponderModificacionDto(EstadoModificacion.Aprobada));

        // Assert
        Assert.IsType<NoContentResult>(resultado);
        await service.Received(1).ResponderModificacionGuiaAsync(1, 1, EstadoModificacion.Aprobada);
    }

    [Fact]
    public async Task Responder_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.ResponderModificacionGuiaAsync(99, 1, EstadoModificacion.Aprobada)
            .Returns(Task.FromException(new EntidadNoEncontradaException("Modificación no encontrada")));
        var controlador = new ModificacionesController(service).ConUsuario(1, "GuiaTuristico");

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Responder(99,
                new ResponderModificacionDto(EstadoModificacion.Aprobada)));
        Assert.Equal("Modificación no encontrada", excepcion.Message);
    }

    [Fact]
    public async Task GetMisSolicitudes_ConTuristaAutenticado_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        var solicitudes = new[] { CrearDto() };
        service.GetByTuristaIdAsync(10).Returns(
            Task.FromResult<IEnumerable<ModificacionResponseDto>>(solicitudes));
        var controlador = new ModificacionesController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.GetMisSolicitudes();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(solicitudes, ok.Value);
        await service.Received(1).GetByTuristaIdAsync(10);
    }

    [Fact]
    public async Task GetMisSolicitudes_SinIdentificador_PropagaUnauthorizedAccessException()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        var controlador = new ModificacionesController(service).SinAutenticar();

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => controlador.GetMisSolicitudes());
        Assert.Contains("No se pudo identificar", excepcion.Message);
    }

    [Fact]
    public async Task Solicitar_ConTuristaAutenticado_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        var dto = new SolicitarModificacionDto(1, "Cambio solicitado", null);
        service.SolicitarModificacionAsync(dto, 10).Returns(Task.CompletedTask);
        var controlador = new ModificacionesController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.Solicitar(dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).SolicitarModificacionAsync(dto, 10);
    }

    [Fact]
    public async Task Solicitar_CuandoHayReglaDeNegocio_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.SolicitarModificacionAsync(Arg.Any<SolicitarModificacionDto>(), Arg.Any<int>())
            .Returns(Task.FromException(new ReglaDeNegocioException("Turista no asignado")));
        var controlador = new ModificacionesController(service).ConUsuario(10, "Turista");

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.Solicitar(new SolicitarModificacionDto(1, "Cambio", null)));
        Assert.Equal("Turista no asignado", excepcion.Message);
    }
}
