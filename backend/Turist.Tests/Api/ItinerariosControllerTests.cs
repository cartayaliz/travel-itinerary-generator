using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Domain.Enums;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.DTOs.Parada;
using Turist.Services.Interfaces;
using Turist.Services.Interfaces.Itinerarios;
using Xunit;

namespace Turist.Tests.Api;

public class ItinerariosControllerTests
{
    private static ItinerarioResponseDto CrearDto(int id = 1) =>
        new(id, "Ruta 1", OrigenItinerario.Manual, new DateTime(2026, 1, 1),
            1, "Guía 1", 2, 1, 1, 0, 2, "Pendiente", "", false);

    private static ItinerarioCreateDto CrearCreateDto() =>
        new("Ruta 1", OrigenItinerario.Manual, 1, 2, 1, 1, 0, 2);

    private static ParadaResponseDto CrearParadaDto(int id = 1) =>
        new(id, "Tour Catedral", 23.1, -82.4, 1, 1, TipoParada.Actividad,
            null, null, "Visita", "Medio", new TimeOnly(9, 0), 60);

    private static ItinerariosController CrearControlador(IItinerarioService service) =>
        new ItinerariosController(service).ConUsuario(1, "GuiaTuristico");

    [Fact]
    public async Task GetAll_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var itinerarios = new[] { CrearDto(1), CrearDto(2) };
        service.GetAllAsync().Returns(
            Task.FromResult<IEnumerable<ItinerarioResponseDto>>(itinerarios));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(itinerarios, ok.Value);
    }

    [Fact]
    public async Task GetAll_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<ItinerarioResponseDto>>(new Exception("fallo")));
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
        var service = Substitute.For<IItinerarioService>();
        service.GetByIdAsync(1).Returns(Task.FromResult(CrearDto()));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal("Ruta 1", Assert.IsType<ItinerarioResponseDto>(ok.Value).Nombre);
    }

    [Fact]
    public async Task GetById_CuandoElServicioFalla_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<ItinerarioResponseDto>(new KeyNotFoundException("Itinerario no encontrado")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetById(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado.Result);
        Assert.Equal("Itinerario no encontrado", notFound.Value);
    }

    [Fact]
    public async Task GetParadas_CuandoExiste_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var paradas = new[] { CrearParadaDto() };
        service.GetParadasAsync(1).Returns(
            Task.FromResult<IEnumerable<ParadaResponseDto>>(paradas));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetParadas(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(paradas, ok.Value);
    }

    [Fact]
    public async Task GetParadas_CuandoNoExiste_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetParadasAsync(99).Returns(
            Task.FromException<IEnumerable<ParadaResponseDto>>(
                new KeyNotFoundException("Itinerario no encontrado")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetParadas(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado.Result);
        Assert.Equal("Itinerario no encontrado", notFound.Value);
    }

    [Fact]
    public async Task GetParadas_CuandoElServicioFalla_DevuelveError500()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetParadasAsync(1).Returns(
            Task.FromException<IEnumerable<ParadaResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GetParadas(1);

        // Assert
        var error = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public async Task Create_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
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
        var service = Substitute.For<IItinerarioService>();
        service.CreateAsync(Arg.Any<ItinerarioCreateDto>()).Returns(
            Task.FromException(new Exception("Guía inexistente")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Create(CrearCreateDto());

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Guía inexistente", badRequest.Value);
    }

    [Fact]
    public async Task Update_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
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
        var service = Substitute.For<IItinerarioService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<ItinerarioCreateDto>()).Returns(
            Task.FromException(new Exception("No existe")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Update(99, CrearCreateDto());

        // Assert
        Assert.IsType<BadRequestObjectResult>(resultado);
    }

    [Fact]
    public async Task Update_CuandoNoExiste_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<ItinerarioCreateDto>()).Returns(
            Task.FromException(new KeyNotFoundException("Itinerario no encontrado.")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Update(99, CrearCreateDto());

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        Assert.Equal("Itinerario no encontrado.", notFound.Value);
    }

    [Fact]
    public async Task Delete_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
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
        var service = Substitute.For<IItinerarioService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new KeyNotFoundException("Itinerario no encontrado")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Delete(99);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        Assert.Equal("Itinerario no encontrado", notFound.Value);
    }

    [Fact]
    public async Task AsignarParadas_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var dto = new List<AsignarParadaAItinerarioDto> { new(1, 1) };
        service.AsignarParadasAsync(1, dto).Returns(Task.CompletedTask);
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarParadas(1, dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).AsignarParadasAsync(1, dto);
    }

    [Fact]
    public async Task AsignarParadas_CuandoElServicioFalla_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.AsignarParadasAsync(Arg.Any<int>(), Arg.Any<List<AsignarParadaAItinerarioDto>>())
            .Returns(Task.FromException(new Exception("Parada inexistente")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarParadas(1, [new(99, 1)]);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Parada inexistente", badRequest.Value);
    }

    [Fact]
    public async Task AsignarPaquetes_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var dto = new List<AsignarPaqueteAItinerarioDto> { new(1) };
        service.AsignarPaquetesAsync(1, dto).Returns(Task.CompletedTask);
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarPaquetes(1, dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).AsignarPaquetesAsync(1, dto);
    }

    [Fact]
    public async Task AsignarPaquetes_CuandoElServicioFalla_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.AsignarPaquetesAsync(Arg.Any<int>(), Arg.Any<List<AsignarPaqueteAItinerarioDto>>())
            .Returns(Task.FromException(new Exception("Paquete inexistente")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarPaquetes(1, [new(99)]);

        // Assert
        Assert.IsType<BadRequestObjectResult>(resultado);
    }

    [Fact]
    public async Task AsignarPaquetes_CuandoElGuiaNoEstaAutorizado_DevuelveForbidden()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.AsignarPaquetesAsync(Arg.Any<int>(), Arg.Any<List<AsignarPaqueteAItinerarioDto>>())
            .Returns(Task.FromException(
                new UnauthorizedAccessException("El guía con ID 3 no está autorizado para el paquete 8.")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarPaquetes(1, [new(8)]);

        // Assert
        var forbidden = Assert.IsType<ObjectResult>(resultado);
        Assert.Equal(StatusCodes.Status403Forbidden, forbidden.StatusCode);
        Assert.Equal("El guía con ID 3 no está autorizado para el paquete 8.", forbidden.Value);
    }

    [Fact]
    public async Task AsignarTuristas_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var dto = new List<AsignarTuristaAItinerarioDto> { new(10, new DateTime(2026, 1, 5)) };
        service.AsignarTuristasAsync(1, dto).Returns(Task.CompletedTask);
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarTuristas(1, dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).AsignarTuristasAsync(1, dto);
    }

    [Fact]
    public async Task AsignarTuristas_CuandoNoExisteElItinerario_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.AsignarTuristasAsync(Arg.Any<int>(), Arg.Any<List<AsignarTuristaAItinerarioDto>>())
            .Returns(Task.FromException(new KeyNotFoundException("Itinerario no encontrado")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarTuristas(
            99, [new(10, new DateTime(2026, 1, 5))]);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        Assert.Equal("Itinerario no encontrado", notFound.Value);
    }

    [Fact]
    public async Task AsignarTuristas_CuandoLaOperacionEsInvalida_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.AsignarTuristasAsync(Arg.Any<int>(), Arg.Any<List<AsignarTuristaAItinerarioDto>>())
            .Returns(Task.FromException(new InvalidOperationException("Turista no válido")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarTuristas(
            1, [new(99, new DateTime(2026, 1, 5))]);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("Turista no válido", badRequest.Value);
    }

    [Fact]
    public async Task GenerarAutomatico_CuandoElServicioResponde_DevuelveElItinerarioMapeado()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var dto = new ItineraryGenerationParametersDto(
            2, NivelEsfuerzo.Medio, [TipoActividad.Visita], 1, 1,
            new TimeOnly(9, 0), new TimeOnly(17, 0));
        var itinerario = new Itinerario
        {
            ItinerarioID = 5,
            Nombre = "Ruta Generada",
            GuiaID = 1,
            Origen = OrigenItinerario.Automatico,
            FechaCreacion = new DateTime(2026, 1, 1)
        };
        service.GenerarItinerarioAutomaticoAsync(dto).Returns(Task.FromResult(itinerario));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.GenerarAutomatico(dto);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado);
        var respuesta = Assert.IsType<ItinerarioResponseDto>(ok.Value);
        Assert.Equal(5, respuesta.ItinerarioID);
        Assert.Equal("Ruta Generada", respuesta.Nombre);
        Assert.Equal("Pendiente", respuesta.Estado);
    }

    [Fact]
    public async Task GenerarAutomatico_CuandoLaOperacionEsInvalida_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GenerarItinerarioAutomaticoAsync(Arg.Any<ItineraryGenerationParametersDto>())
            .Returns(Task.FromException<Itinerario>(
                new InvalidOperationException("No hay paradas suficientes")));
        var controlador = CrearControlador(service);
        var dto = new ItineraryGenerationParametersDto(
            2, NivelEsfuerzo.Medio, [TipoActividad.Visita], 1, 1,
            new TimeOnly(9, 0), new TimeOnly(17, 0));

        // Act
        var resultado = await controlador.GenerarAutomatico(dto);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("No hay paradas suficientes",
            ControllerTestHelper.Propiedad(badRequest.Value, "mensaje"));
    }

    [Fact]
    public async Task GenerarAutomatico_CuandoLaCantidadEsInvalida_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GenerarItinerarioAutomaticoAsync(Arg.Any<ItineraryGenerationParametersDto>())
            .Returns(Task.FromException<Itinerario>(
                new ArgumentException("La cantidad total debe ser mayor a cero.")));
        var controlador = CrearControlador(service);
        var dto = new ItineraryGenerationParametersDto(
            0, NivelEsfuerzo.Medio, [TipoActividad.Visita], 1, 1,
            new TimeOnly(9, 0), new TimeOnly(17, 0));

        // Act
        var resultado = await controlador.GenerarAutomatico(dto);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("La cantidad total debe ser mayor a cero.",
            ControllerTestHelper.Propiedad(badRequest.Value, "mensaje"));
    }

    [Fact]
    public async Task GetMisItinerarios_ConTuristaAutenticado_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var itinerarios = new[]
        {
            new MiItinerarioDto(1, "Ruta 1", new DateTime(2026, 1, 1), 1, [])
        };
        service.GetByTuristaIdAsync(10).Returns(
            Task.FromResult<IEnumerable<MiItinerarioDto>>(itinerarios));
        var controlador = new ItinerariosController(service).ConUsuario(10, "Turista");

        // Act
        var resultado = await controlador.GetMisItinerarios();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(itinerarios, ok.Value);
        await service.Received(1).GetByTuristaIdAsync(10);
    }

    [Fact]
    public async Task GetMisItinerarios_SinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var controlador = new ItinerariosController(service).SinAutenticar();

        // Act
        var resultado = await controlador.GetMisItinerarios();

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(resultado.Result);
        Assert.Contains("No se pudo identificar",
            (string)ControllerTestHelper.Propiedad(unauthorized.Value, "mensaje")!);
        await service.DidNotReceive().GetByTuristaIdAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task CancelarParada_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var dto = new CancelarParadaItinerarioDto(1, 2);
        var respuesta = new CancelarParadaRespuestaDto(2, 3, CrearDto());
        service.ReemplazarParadaCanceladaAsync(dto).Returns(Task.FromResult(respuesta));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.CancelarParada(dto);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado);
        Assert.Same(respuesta, ok.Value);
    }

    [Fact]
    public async Task CancelarParada_CuandoNoExiste_DevuelveNotFound()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.ReemplazarParadaCanceladaAsync(Arg.Any<CancelarParadaItinerarioDto>())
            .Returns(Task.FromException<CancelarParadaRespuestaDto>(
                new KeyNotFoundException("Parada no encontrada")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.CancelarParada(
            new CancelarParadaItinerarioDto(1, 99));

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        Assert.Equal("Parada no encontrada",
            ControllerTestHelper.Propiedad(notFound.Value, "message"));
    }

    [Fact]
    public async Task CancelarParada_CuandoNoHayAlternativa_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.ReemplazarParadaCanceladaAsync(Arg.Any<CancelarParadaItinerarioDto>())
            .Returns(Task.FromException<CancelarParadaRespuestaDto>(
                new InvalidOperationException("No hay alternativas disponibles")));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.CancelarParada(
            new CancelarParadaItinerarioDto(1, 2));

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        Assert.Equal("No hay alternativas disponibles",
            ControllerTestHelper.Propiedad(badRequest.Value, "message"));
    }

    [Fact]
    public async Task GetMisItinerariosGuia_ConGuiaAutenticado_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var itinerarios = new[] { CrearDto(1) };
        service.GetByGuiaIdAsync(7).Returns(
            Task.FromResult<IEnumerable<ItinerarioResponseDto>>(itinerarios));
        var controlador = new ItinerariosController(service).ConUsuario(7, "GuiaTuristico");

        // Act
        var resultado = await controlador.GetMisItinerariosGuia();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Same(itinerarios, ok.Value);
        await service.Received(1).GetByGuiaIdAsync(7);
    }

    [Fact]
    public async Task GetMisItinerariosGuia_SinIdentificador_DevuelveUnauthorized()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var controlador = new ItinerariosController(service).SinAutenticar();

        // Act
        var resultado = await controlador.GetMisItinerariosGuia();

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(resultado.Result);
        Assert.Contains("No se pudo identificar",
            (string)ControllerTestHelper.Propiedad(unauthorized.Value, "mensaje")!);
        await service.DidNotReceive().GetByGuiaIdAsync(Arg.Any<int>());
    }
}
