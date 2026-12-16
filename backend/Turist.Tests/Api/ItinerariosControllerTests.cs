using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Domain.Enums;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.DTOs.Parada;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Services.Interfaces.Itinerarios;
using Xunit;

namespace Turist.Tests.Api;

public class ItinerariosControllerTests
{
    private static ItinerarioResponseDto CrearDto(int id = 1) =>
        new(id, "Ruta 1", OrigenItinerario.Manual, new DateTime(2026, 1, 1),
            1, "Guía 1", 2, 1, 1, 0, 2, "EnRevision", "", false);

    private static ItinerarioCreateDto CrearCreateDto() =>
        new("Ruta 1", OrigenItinerario.Manual, 1, 2, 1, 1, 0, 2);

    private static ParadaResponseDto CrearParadaDto(int id = 1) =>
        new(id, "Tour Catedral", 23.1, -82.4, 1, 1, TipoParada.Actividad,
            null, null, "Visita", "Medio", new TimeOnly(9, 0), 60);

    private static ItinerariosController CrearControlador(IItinerarioService service) =>
        new ItinerariosController(service).ConUsuario(1, "GuiaTuristico");

    private static ItinerariosController CrearControladorJefe(IItinerarioService service) =>
        new ItinerariosController(service).ConUsuario(1, "JefeOperaciones");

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
    public async Task GetAll_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetAllAsync().Returns(
            Task.FromException<IEnumerable<ItinerarioResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => controlador.GetAll());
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
    public async Task GetById_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetByIdAsync(99).Returns(
            Task.FromException<ItinerarioResponseDto>(
                new EntidadNoEncontradaException("Itinerario no encontrado")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.GetById(99));
        Assert.Equal("Itinerario no encontrado", excepcion.Message);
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
    public async Task GetParadas_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetParadasAsync(99).Returns(
            Task.FromException<IEnumerable<ParadaResponseDto>>(
                new EntidadNoEncontradaException("Itinerario no encontrado")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.GetParadas(99));
        Assert.Equal("Itinerario no encontrado", excepcion.Message);
    }

    [Fact]
    public async Task GetParadas_CuandoHayErrorInesperado_PropagaLaExcepcion()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetParadasAsync(1).Returns(
            Task.FromException<IEnumerable<ParadaResponseDto>>(new Exception("fallo")));
        var controlador = CrearControlador(service);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => controlador.GetParadas(1));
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
    public async Task Create_CuandoHayReglaDeNegocio_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.CreateAsync(Arg.Any<ItinerarioCreateDto>()).Returns(
            Task.FromException(new ReglaDeNegocioException("Guía inexistente")));
        var controlador = CrearControlador(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.Create(CrearCreateDto()));
        Assert.Equal("Guía inexistente", excepcion.Message);
    }

    [Fact]
    public async Task Update_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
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
        var service = Substitute.For<IItinerarioService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<ItinerarioCreateDto>()).Returns(
            Task.FromException(new EntidadNoEncontradaException("No existe")));
        var controlador = CrearControladorJefe(service);

        // Act & Assert
        await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Update(99, CrearCreateDto()));
    }

    [Fact]
    public async Task Update_CuandoElItinerarioNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.UpdateAsync(Arg.Any<int>(), Arg.Any<ItinerarioCreateDto>()).Returns(
            Task.FromException(new EntidadNoEncontradaException("Itinerario no encontrado.")));
        var controlador = CrearControladorJefe(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Update(99, CrearCreateDto()));
        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task Delete_CuandoElServicioResponde_DevuelveNoContent()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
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
        var service = Substitute.For<IItinerarioService>();
        service.DeleteAsync(99).Returns(
            Task.FromException(new EntidadNoEncontradaException("Itinerario no encontrado")));
        var controlador = CrearControladorJefe(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.Delete(99));
        Assert.Equal("Itinerario no encontrado", excepcion.Message);
    }

    [Fact]
    public async Task AsignarParadas_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var dto = new List<AsignarParadaAItinerarioDto> { new(1, 1) };
        service.AsignarParadasAsync(1, dto).Returns(Task.CompletedTask);
        var controlador = CrearControladorJefe(service);

        // Act
        var resultado = await controlador.AsignarParadas(1, dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).AsignarParadasAsync(1, dto);
    }

    [Fact]
    public async Task AsignarParadas_CuandoHayReglaDeNegocio_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.AsignarParadasAsync(Arg.Any<int>(), Arg.Any<List<AsignarParadaAItinerarioDto>>())
            .Returns(Task.FromException(new ReglaDeNegocioException("Parada inexistente")));
        var controlador = CrearControladorJefe(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.AsignarParadas(1, [new(99, 1)]));
        Assert.Equal("Parada inexistente", excepcion.Message);
    }

    [Fact]
    public async Task AsignarPaquetes_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var dto = new List<AsignarPaqueteAItinerarioDto> { new(1) };
        service.AsignarPaquetesAsync(1, dto).Returns(Task.CompletedTask);
        var controlador = CrearControladorJefe(service);

        // Act
        var resultado = await controlador.AsignarPaquetes(1, dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).AsignarPaquetesAsync(1, dto);
    }

    [Fact]
    public async Task AsignarPaquetes_CuandoHayReglaDeNegocio_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.AsignarPaquetesAsync(Arg.Any<int>(), Arg.Any<List<AsignarPaqueteAItinerarioDto>>())
            .Returns(Task.FromException(new ReglaDeNegocioException("Paquete inexistente")));
        var controlador = CrearControladorJefe(service);

        // Act & Assert
        await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.AsignarPaquetes(1, [new(99)]));
    }

    [Fact]
    public async Task AsignarPaquetes_CuandoElGuiaNoEstaAutorizado_PropagaNoAutorizado()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.AsignarPaquetesAsync(Arg.Any<int>(), Arg.Any<List<AsignarPaqueteAItinerarioDto>>())
            .Returns(Task.FromException(
                new NoAutorizadoException("El guía con ID 3 no está autorizado para el paquete 8.")));
        var controlador = CrearControladorJefe(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<NoAutorizadoException>(
            () => controlador.AsignarPaquetes(1, [new(8)]));
        Assert.Equal("El guía con ID 3 no está autorizado para el paquete 8.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarTuristas_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var dto = new List<AsignarTuristaAItinerarioDto> { new(10, new DateTime(2026, 1, 5)) };
        service.AsignarTuristasAsync(1, dto).Returns(Task.CompletedTask);
        var controlador = CrearControladorJefe(service);

        // Act
        var resultado = await controlador.AsignarTuristas(1, dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).AsignarTuristasAsync(1, dto);
    }

    [Fact]
    public async Task AsignarTuristas_CuandoNoExisteElItinerario_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.AsignarTuristasAsync(Arg.Any<int>(), Arg.Any<List<AsignarTuristaAItinerarioDto>>())
            .Returns(Task.FromException(new EntidadNoEncontradaException("Itinerario no encontrado")));
        var controlador = CrearControladorJefe(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.AsignarTuristas(
                99, [new(10, new DateTime(2026, 1, 5))]));
        Assert.Equal("Itinerario no encontrado", excepcion.Message);
    }

    [Fact]
    public async Task AsignarTuristas_CuandoLaOperacionEsInvalida_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.AsignarTuristasAsync(Arg.Any<int>(), Arg.Any<List<AsignarTuristaAItinerarioDto>>())
            .Returns(Task.FromException(new ReglaDeNegocioException("Turista no válido")));
        var controlador = CrearControladorJefe(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.AsignarTuristas(
                1, [new(99, new DateTime(2026, 1, 5))]));
        Assert.Equal("Turista no válido", excepcion.Message);
    }

    [Fact]
    public async Task AsignarTuristas_CuandoSeIndicaElGrupo_LosParametrosLleganAlServicio()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var dto = new List<AsignarTuristaAItinerarioDto> { new(10, new DateTime(2026, 1, 5)) };
        service.AsignarTuristasAsync(1, dto, 5, "Familia").Returns(Task.CompletedTask);
        var controlador = CrearControladorJefe(service);

        // Act
        var resultado = await controlador.AsignarTuristas(
            1, dto, grupoId: 5, nombreGrupo: "Familia");

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).AsignarTuristasAsync(1, dto, 5, "Familia");
    }

    [Fact]
    public async Task AsignarTuristas_SinGrupo_LlamaAlServicioSinParametrosDeGrupo()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var dto = new List<AsignarTuristaAItinerarioDto> { new(10, new DateTime(2026, 1, 5)) };
        service.AsignarTuristasAsync(1, dto, null, null).Returns(Task.CompletedTask);
        var controlador = CrearControladorJefe(service);

        // Act
        var resultado = await controlador.AsignarTuristas(1, dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).AsignarTuristasAsync(1, dto, null, null);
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
        Assert.Equal("EnRevision", respuesta.Estado);
    }

    [Fact]
    public async Task GenerarAutomatico_CuandoLaOperacionEsInvalida_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GenerarItinerarioAutomaticoAsync(Arg.Any<ItineraryGenerationParametersDto>())
            .Returns(Task.FromException<Itinerario>(
                new ReglaDeNegocioException("No hay paradas suficientes")));
        var controlador = CrearControlador(service);
        var dto = new ItineraryGenerationParametersDto(
            2, NivelEsfuerzo.Medio, [TipoActividad.Visita], 1, 1,
            new TimeOnly(9, 0), new TimeOnly(17, 0));

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.GenerarAutomatico(dto));
        Assert.Equal("No hay paradas suficientes", excepcion.Message);
    }

    [Fact]
    public async Task GenerarAutomatico_CuandoLaCantidadEsInvalida_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GenerarItinerarioAutomaticoAsync(Arg.Any<ItineraryGenerationParametersDto>())
            .Returns(Task.FromException<Itinerario>(
                new ReglaDeNegocioException("La cantidad total debe ser mayor a cero.")));
        var controlador = CrearControlador(service);
        var dto = new ItineraryGenerationParametersDto(
            0, NivelEsfuerzo.Medio, [TipoActividad.Visita], 1, 1,
            new TimeOnly(9, 0), new TimeOnly(17, 0));

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.GenerarAutomatico(dto));
        Assert.Equal("La cantidad total debe ser mayor a cero.", excepcion.Message);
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
    public async Task GetMisItinerarios_SinIdentificador_PropagaUnauthorizedAccessException()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var controlador = new ItinerariosController(service).SinAutenticar();

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => controlador.GetMisItinerarios());
        Assert.Contains("No se pudo identificar", excepcion.Message);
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
        var controlador = CrearControladorJefe(service);

        // Act
        var resultado = await controlador.CancelarParada(dto);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado);
        Assert.Same(respuesta, ok.Value);
    }

    [Fact]
    public async Task CancelarParada_CuandoNoExiste_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.ReemplazarParadaCanceladaAsync(Arg.Any<CancelarParadaItinerarioDto>())
            .Returns(Task.FromException<CancelarParadaRespuestaDto>(
                new EntidadNoEncontradaException("Parada no encontrada")));
        var controlador = CrearControladorJefe(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.CancelarParada(
                new CancelarParadaItinerarioDto(1, 99)));
        Assert.Equal("Parada no encontrada", excepcion.Message);
    }

    [Fact]
    public async Task CancelarParada_CuandoNoHayAlternativa_PropagaReglaDeNegocio()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.ReemplazarParadaCanceladaAsync(Arg.Any<CancelarParadaItinerarioDto>())
            .Returns(Task.FromException<CancelarParadaRespuestaDto>(
                new ReglaDeNegocioException("No hay alternativas disponibles")));
        var controlador = CrearControladorJefe(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => controlador.CancelarParada(
                new CancelarParadaItinerarioDto(1, 2)));
        Assert.Equal("No hay alternativas disponibles", excepcion.Message);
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
    public async Task GetMisItinerariosGuia_SinIdentificador_PropagaUnauthorizedAccessException()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var controlador = new ItinerariosController(service).SinAutenticar();

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => controlador.GetMisItinerariosGuia());
        Assert.Contains("No se pudo identificar", excepcion.Message);
        await service.DidNotReceive().GetByGuiaIdAsync(Arg.Any<int>());
    }

    // ==========================================
    // Autorización por propiedad e identidad del claim
    // ==========================================

    [Fact]
    public async Task Update_CuandoElItinerarioEsDeOtroGuia_DevuelveForbid()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetByIdAsync(2).Returns(Task.FromResult(CrearDto(2) with { GuiaID = 2 }));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Update(2, CrearCreateDto());

        // Assert
        Assert.IsType<ForbidResult>(resultado);
        await service.DidNotReceive().UpdateAsync(
            Arg.Any<int>(), Arg.Any<ItinerarioCreateDto>());
    }

    [Fact]
    public async Task Delete_CuandoElItinerarioEsDeOtroGuia_DevuelveForbid()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetByIdAsync(2).Returns(Task.FromResult(CrearDto(2) with { GuiaID = 2 }));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Delete(2);

        // Assert
        Assert.IsType<ForbidResult>(resultado);
        await service.DidNotReceive().DeleteAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task AsignarParadas_CuandoElItinerarioEsDeOtroGuia_DevuelveForbid()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetByIdAsync(2).Returns(Task.FromResult(CrearDto(2) with { GuiaID = 2 }));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarParadas(2, [new(1, 1)]);

        // Assert
        Assert.IsType<ForbidResult>(resultado);
        await service.DidNotReceive().AsignarParadasAsync(
            Arg.Any<int>(), Arg.Any<List<AsignarParadaAItinerarioDto>>());
    }

    [Fact]
    public async Task AsignarPaquetes_CuandoElItinerarioEsDeOtroGuia_DevuelveForbid()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetByIdAsync(2).Returns(Task.FromResult(CrearDto(2) with { GuiaID = 2 }));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarPaquetes(2, [new(1)]);

        // Assert
        Assert.IsType<ForbidResult>(resultado);
        await service.DidNotReceive().AsignarPaquetesAsync(
            Arg.Any<int>(), Arg.Any<List<AsignarPaqueteAItinerarioDto>>());
    }

    [Fact]
    public async Task AsignarTuristas_CuandoElItinerarioEsDeOtroGuia_DevuelveForbid()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetByIdAsync(2).Returns(Task.FromResult(CrearDto(2) with { GuiaID = 2 }));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.AsignarTuristas(
            2, [new(10, new DateTime(2026, 1, 5))]);

        // Assert
        Assert.IsType<ForbidResult>(resultado);
        await service.DidNotReceive().AsignarTuristasAsync(
            Arg.Any<int>(), Arg.Any<List<AsignarTuristaAItinerarioDto>>());
    }

    [Fact]
    public async Task DesasignarTuristas_CuandoElServicioResponde_DevuelveOk()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.DesasignarTuristasAsync(1, Arg.Any<List<int>>())
            .Returns(Task.CompletedTask);
        var controlador = CrearControladorJefe(service);

        // Act
        var resultado = await controlador.DesasignarTuristas(1, [10, 11]);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado);
        await service.Received(1).DesasignarTuristasAsync(1, Arg.Is<List<int>>(
            ids => ids.SequenceEqual(new[] { 10, 11 })));
    }

    [Fact]
    public async Task DesasignarTuristas_CuandoNoEnvíaIds_DevuelveBadRequest()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        var controlador = CrearControladorJefe(service);

        // Act
        var resultado = await controlador.DesasignarTuristas(1, []);

        // Assert
        Assert.IsType<BadRequestObjectResult>(resultado);
        await service.DidNotReceive().DesasignarTuristasAsync(
            Arg.Any<int>(), Arg.Any<List<int>>());
    }

    [Fact]
    public async Task DesasignarTuristas_CuandoNoExisteElItinerario_PropagaEntidadNoEncontrada()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.DesasignarTuristasAsync(Arg.Any<int>(), Arg.Any<List<int>>())
            .Returns(Task.FromException(new EntidadNoEncontradaException("Itinerario no encontrado")));
        var controlador = CrearControladorJefe(service);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => controlador.DesasignarTuristas(99, [10]));
        Assert.Equal("Itinerario no encontrado", excepcion.Message);
    }

    [Fact]
    public async Task DesasignarTuristas_CuandoElItinerarioEsDeOtroGuia_DevuelveForbid()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetByIdAsync(2).Returns(Task.FromResult(CrearDto(2) with { GuiaID = 2 }));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.DesasignarTuristas(2, [10]);

        // Assert
        Assert.IsType<ForbidResult>(resultado);
        await service.DidNotReceive().DesasignarTuristasAsync(
            Arg.Any<int>(), Arg.Any<List<int>>());
    }

    [Fact]
    public async Task CancelarParada_CuandoElItinerarioEsDeOtroGuia_DevuelveForbid()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetByIdAsync(2).Returns(Task.FromResult(CrearDto(2) with { GuiaID = 2 }));
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.CancelarParada(
            new CancelarParadaItinerarioDto(2, 1));

        // Assert
        Assert.IsType<ForbidResult>(resultado);
        await service.DidNotReceive().ReemplazarParadaCanceladaAsync(
            Arg.Any<CancelarParadaItinerarioDto>());
    }

    [Fact]
    public async Task Update_CuandoElItinerarioEsDelGuia_DevuelveNoContentYFuerzaSuIdentificador()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
        service.GetByIdAsync(1).Returns(Task.FromResult(CrearDto(1)));
        var dto = CrearCreateDto() with { GuiaID = 99 };
        var controlador = CrearControlador(service);

        // Act
        var resultado = await controlador.Update(1, dto);

        // Assert
        Assert.IsType<NoContentResult>(resultado);
        await service.Received(1).UpdateAsync(1, dto with { GuiaID = 1 });
    }

    [Fact]
    public async Task Create_ComoGuia_FuerzaSuIdentificador()
    {
        // Arrange
        var service = Substitute.For<IItinerarioService>();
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
        var service = Substitute.For<IItinerarioService>();
        var dto = CrearCreateDto() with { GuiaID = 99 };
        var controlador = CrearControladorJefe(service);

        // Act
        await controlador.Create(dto);

        // Assert
        await service.Received(1).CreateAsync(dto);
    }
}
