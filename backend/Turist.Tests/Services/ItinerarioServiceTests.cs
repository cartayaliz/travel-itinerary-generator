using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Services.Itinerarios;
using Xunit;

namespace Turist.Tests.Services;

/// <summary>
/// Tests de la fachada <see cref="ItinerarioService"/>: comprueba que cada
/// operación se delega en el servicio enfocado correspondiente (patrón Facade).
/// </summary>
public class ItinerarioServiceTests
{
    private static ItinerarioResponseDto CrearDto(int id = 1) =>
        new(id, "Ruta 1", OrigenItinerario.Manual, new DateTime(2026, 1, 1),
            1, "Guía 1", 2, 1, 1, 0, 2, "EnRevision", "", false);

    private sealed record Fachada(
        IItinerarioCrudService Crud,
        IItinerarioConsultaService Consulta,
        IItinerarioAsignacionService Asignacion,
        IItinerarioGeneracionService Generacion,
        IItinerarioReemplazoService Reemplazo,
        ItinerarioService Service);

    private static Fachada CrearFachada()
    {
        var crud = Substitute.For<IItinerarioCrudService>();
        var consulta = Substitute.For<IItinerarioConsultaService>();
        var asignacion = Substitute.For<IItinerarioAsignacionService>();
        var generacion = Substitute.For<IItinerarioGeneracionService>();
        var reemplazo = Substitute.For<IItinerarioReemplazoService>();

        return new Fachada(
            crud,
            consulta,
            asignacion,
            generacion,
            reemplazo,
            new ItinerarioService(crud, consulta, asignacion, generacion, reemplazo));
    }

    [Fact]
    public async Task GetAllAsync_DelegaEnElServicioDeCrud()
    {
        // Arrange
        var f = CrearFachada();
        var esperado = new List<ItinerarioResponseDto> { CrearDto(1) };
        f.Crud.GetAllAsync().Returns(Task.FromResult<IEnumerable<ItinerarioResponseDto>>(esperado));

        // Act
        var resultado = await f.Service.GetAllAsync();

        // Assert
        Assert.Same(esperado, resultado);
        await f.Crud.Received(1).GetAllAsync();
        await f.Consulta.DidNotReceive().GetByGuiaIdAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task GetByIdAsync_DelegaEnElServicioDeCrud()
    {
        // Arrange
        var f = CrearFachada();
        var esperado = CrearDto(7);
        f.Crud.GetByIdAsync(7).Returns(Task.FromResult(esperado));

        // Act
        var resultado = await f.Service.GetByIdAsync(7);

        // Assert
        Assert.Same(esperado, resultado);
        await f.Crud.Received(1).GetByIdAsync(7);
    }

    [Fact]
    public async Task GetByGuiaIdAsync_DelegaEnElServicioDeConsulta()
    {
        // Arrange
        var f = CrearFachada();
        var esperado = new List<ItinerarioResponseDto> { CrearDto(3) };
        f.Consulta.GetByGuiaIdAsync(3).Returns(Task.FromResult<IEnumerable<ItinerarioResponseDto>>(esperado));

        // Act
        var resultado = await f.Service.GetByGuiaIdAsync(3);

        // Assert
        Assert.Same(esperado, resultado);
        await f.Consulta.Received(1).GetByGuiaIdAsync(3);
        await f.Crud.DidNotReceive().GetAllAsync();
    }

    [Fact]
    public async Task AsignarParadasAsync_DelegaEnElServicioDeAsignacion()
    {
        // Arrange
        var f = CrearFachada();
        var paradas = new List<AsignarParadaAItinerarioDto> { new(5, 1) };

        // Act
        await f.Service.AsignarParadasAsync(10, paradas);

        // Assert
        await f.Asignacion.Received(1).AsignarParadasAsync(10, paradas);
        await f.Crud.DidNotReceive().CreateAsync(Arg.Any<ItinerarioCreateDto>());
    }

    [Fact]
    public async Task GenerarItinerarioAutomaticoAsync_DelegaEnElServicioDeGeneracion()
    {
        // Arrange
        var f = CrearFachada();
        var dto = new ItineraryGenerationParametersDto(3, null, [], 1, 1, null, null);
        var esperado = new Itinerario { ItinerarioID = 42 };
        f.Generacion.GenerarItinerarioAutomaticoAsync(dto).Returns(Task.FromResult(esperado));

        // Act
        var resultado = await f.Service.GenerarItinerarioAutomaticoAsync(dto);

        // Assert
        Assert.Same(esperado, resultado);
        await f.Generacion.Received(1).GenerarItinerarioAutomaticoAsync(dto);
    }

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_DelegaEnElServicioDeReemplazo()
    {
        // Arrange
        var f = CrearFachada();
        var dto = new CancelarParadaItinerarioDto(1, 2);
        var esperado = new CancelarParadaRespuestaDto(2, 9, null!);
        f.Reemplazo.ReemplazarParadaCanceladaAsync(dto).Returns(Task.FromResult(esperado));

        // Act
        var resultado = await f.Service.ReemplazarParadaCanceladaAsync(dto);

        // Assert
        Assert.Same(esperado, resultado);
        await f.Reemplazo.Received(1).ReemplazarParadaCanceladaAsync(dto);
    }
}
