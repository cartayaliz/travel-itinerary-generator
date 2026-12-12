using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Domain.Enums;
using Turist.Services.DTOs.Modificacion;
using Turist.Services.Interfaces;
using Xunit;

namespace Turist.Tests.Api;

public class ModificacionesControllerTests
{
    private static ModificacionResponseDto CrearDto(int id = 1) =>
        new(id, new DateTime(2026, 1, 13), null, EstadoModificacion.Pendiente,
            "Cambio solicitado", 1, 10, null);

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
    public async Task GetAll_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<ModificacionResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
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
        Assert.Equal(10, Assert.IsType<ModificacionResponseDto>(ok.Value).TuristaID);
    }

    [Fact]
    public async Task GetById_CuandoElServicioFalla_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<ModificacionResponseDto>(
                new Exception("Modificación no encontrada")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado.Result);
        Assert.Equal("Modificación no encontrada", notFound.Value);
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
    public async Task Create_CuandoElServicioFalla_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.CreateAsync(Arg.Any<ModificacionCreateDto>()).Returns(
            Task.FromException(new Exception("Solicitud inválida")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Create(CrearCreateDto());

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Solicitud inválida", badRequest.Value);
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
    public async Task Update_CuandoElServicioFalla_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<ModificacionCreateDto>()).Returns(
            Task.FromException(new Exception("No existe")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Update(99, CrearCreateDto());

        // Assert
        Assert.IsType<BadRequestObjectResult>(resultado);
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
    public async Task Delete_CuandoElServicioFalla_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new Exception("Modificación no encontrada")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Delete(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        Assert.Equal("Modificación no encontrada", notFound.Value);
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
    public async Task GetMisSolicitudesGuia_SinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        var controlador = new ModificacionesController(service).SinAutenticar();

        // Act
        var resultado = await controlador.GetMisSolicitudesGuia();

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(resultado.Result);
        Assert.Contains("No se pudo identificar",
            (string)ControllerTestHelper.Propiedad(unauthorized.Value, "mensaje")!);
    }

    [Fact]
    public async Task GetMisSolicitudesGuia_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.GetByGuiaIdAsync(7).Returns(
            Task.FromException<IEnumerable<ModificacionResponseDto>>(
                new Exception("fallo")));
        var controlador = new ModificacionesController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.GetMisSolicitudesGuia();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public async Task Responder_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.ResponderModificacionGuiaAsync(1, 7, EstadoModificacion.Aprobada)
            .Returns(Task.CompletedTask);
        var controlador = new ModificacionesController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.Responder(
            1, new ResponderModificacionDto(EstadoModificacion.Aprobada));

        // Assert
        Assert.IsType<NoContentResult>(resultado);
        await service.Received(1).ResponderModificacionGuiaAsync(
            1, 7, EstadoModificacion.Aprobada);
    }

    [Fact]
    public async Task Responder_CuandoNoExiste_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.ResponderModificacionGuiaAsync(
                Arg.Any<int>(), Arg.Any<int>(), Arg.Any<EstadoModificacion>())
            .Returns(Task.FromException(
                new KeyNotFoundException("Solicitud no encontrada")));
        var controlador = new ModificacionesController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.Responder(
            99, new ResponderModificacionDto(EstadoModificacion.Aprobada));

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        Assert.Equal("Solicitud no encontrada",
            ControllerTestHelper.Propiedad(notFound.Value, "mensaje"));
    }

    [Fact]
    public async Task Responder_CuandoNoEsSuSolicitud_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.ResponderModificacionGuiaAsync(
                Arg.Any<int>(), Arg.Any<int>(), Arg.Any<EstadoModificacion>())
            .Returns(Task.FromException(
                new UnauthorizedAccessException("No autorizado")));
        var controlador = new ModificacionesController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.Responder(
            1, new ResponderModificacionDto(EstadoModificacion.Aprobada));

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(resultado);
        Assert.Equal("No autorizado",
            ControllerTestHelper.Propiedad(unauthorized.Value, "mensaje"));
    }

    [Fact]
    public async Task Responder_CuandoElEstadoEsInvalido_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.ResponderModificacionGuiaAsync(
                Arg.Any<int>(), Arg.Any<int>(), Arg.Any<EstadoModificacion>())
            .Returns(Task.FromException(
                new ArgumentException("Estado no permitido")));
        var controlador = new ModificacionesController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.Responder(
            1, new ResponderModificacionDto(EstadoModificacion.Pendiente));

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Estado no permitido",
            ControllerTestHelper.Propiedad(badRequest.Value, "mensaje"));
    }

    [Fact]
    public async Task Responder_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.ResponderModificacionGuiaAsync(
                Arg.Any<int>(), Arg.Any<int>(), Arg.Any<EstadoModificacion>())
            .Returns(Task.FromException(new Exception("fallo")));
        var controlador = new ModificacionesController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.Responder(
            1, new ResponderModificacionDto(EstadoModificacion.Rechazada));

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public async Task Responder_SinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        var controlador = new ModificacionesController(service).SinAutenticar();

        // Act
        var resultado = await controlador.Responder(
            1, new ResponderModificacionDto(EstadoModificacion.Aprobada));

        // Assert
        Assert.IsType<UnauthorizedObjectResult>(resultado);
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
    public async Task GetMisSolicitudes_SinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        var controlador = new ModificacionesController(service).SinAutenticar();

        // Act
        var resultado = await controlador.GetMisSolicitudes();

        // Assert
        Assert.IsType<UnauthorizedObjectResult>(resultado.Result);
    }

    [Fact]
    public async Task GetMisSolicitudes_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.GetByTuristaIdAsync(10).Returns(
            Task.FromException<IEnumerable<ModificacionResponseDto>>(
                new Exception("fallo")));
        var controlador = new ModificacionesController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.GetMisSolicitudes();

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public async Task Solicitar_ConTuristaAutenticado_UsaElIdentificadorDelToken()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        var dto = new SolicitarModificacionDto(1, "Cambiar fecha", null);
        service.SolicitarModificacionAsync(dto, 10).Returns(Task.CompletedTask);
        var controlador = new ModificacionesController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.Solicitar(dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).SolicitarModificacionAsync(dto, 10);
    }

    [Fact]
    public async Task Solicitar_SinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        var controlador = new ModificacionesController(service).SinAutenticar();

        // Act
        var resultado = await controlador.Solicitar(
            new SolicitarModificacionDto(1, "Cambiar fecha", null));

        // Assert
        Assert.IsType<UnauthorizedObjectResult>(resultado);
        await service.DidNotReceive().SolicitarModificacionAsync(
            Arg.Any<SolicitarModificacionDto>(), Arg.Any<int>());
    }

    [Fact]
    public async Task Solicitar_CuandoElServicioFalla_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IModificacionService>();
        service.SolicitarModificacionAsync(
                Arg.Any<SolicitarModificacionDto>(), Arg.Any<int>())
            .Returns(Task.FromException(new Exception("Solicitud duplicada")));
        var controlador = new ModificacionesController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.Solicitar(
            new SolicitarModificacionDto(1, "Cambiar fecha", null));

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Solicitud duplicada",
            ControllerTestHelper.Propiedad(badRequest.Value, "mensaje"));
    }
}
