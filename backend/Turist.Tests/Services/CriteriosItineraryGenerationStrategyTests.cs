using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Graph;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Interfaces;
using Turist.Services.Services;
using Xunit;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

public class CriteriosItineraryGenerationStrategyTests
{
    private static Actividad CrearActividad(
        int id,
        TipoActividad tipo = TipoActividad.Visita,
        NivelEsfuerzo esfuerzo = NivelEsfuerzo.Medio,
        double latitud = 0,
        double longitud = 0) =>
        new()
        {
            ParadaID = id,
            Nombre = $"Actividad {id}",
            Tipo = tipo,
            NivelEsfuerzo = esfuerzo,
            CategoriaID = 1,
            GuiaID = 1,
            Latitud = latitud,
            Longitud = longitud
        };

    private static Atraccion CrearAtraccion(
        int id,
        TimeOnly apertura,
        TimeOnly cierre,
        double latitud = 0,
        double longitud = 0) =>
        new()
        {
            ParadaID = id,
            Nombre = $"Atracción {id}",
            CategoriaID = 1,
            GuiaID = 1,
            HorarioApertura = apertura,
            HorarioCierre = cierre,
            Latitud = latitud,
            Longitud = longitud
        };

    private static ItineraryGenerationParametersDto Parametros(
        int cantidadTotal = 5,
        NivelEsfuerzo? esfuerzoMaximo = null,
        List<TipoActividad>? tipos = null,
        TimeOnly? horaInicio = null,
        TimeOnly? horarioCierre = null) =>
        new(cantidadTotal, esfuerzoMaximo, tipos ?? [], 1, 1, horaInicio, horarioCierre);

    private static (IParadaRepository paradas, ITransportWebService transporte, CriteriosItineraryGenerationStrategy strategy) CrearEstrategia()
    {
        var paradas = Substitute.For<IParadaRepository>();
        var transporte = Substitute.For<ITransportWebService>();
        return (paradas, transporte, new CriteriosItineraryGenerationStrategy(paradas, transporte));
    }

    private static void ConfigurarGrafo(
        ITransportWebService transporte,
        int[] nodos,
        Dictionary<(int from, int to), double> pesos)
    {
        transporte.GetGraphNodeIds().Returns(nodos);
        transporte.TryGetShortestWeight(Arg.Any<int>(), Arg.Any<int>(), out Arg.Any<Weight>())
            .Returns(ci =>
            {
                var clave = (ci.ArgAt<int>(0), ci.ArgAt<int>(1));
                if (pesos.TryGetValue(clave, out var peso))
                {
                    ci[2] = new Weight(peso);
                    return true;
                }

                ci[2] = new Weight(0);
                return false;
            });
    }

    [Fact]
    public async Task GenerateAsync_SinParadas_LanzaExcepcion()
    {
        // Arrange
        var (paradas, _, strategy) = CrearEstrategia();
        paradas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>([]));

        // Act
        var accion = () => strategy.GenerateAsync(Parametros());

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("No hay paradas registradas en el sistema.", excepcion.Message);
    }

    [Fact]
    public async Task GenerateAsync_SinCoincidencias_LanzaExcepcion()
    {
        // Arrange
        var (paradas, _, strategy) = CrearEstrategia();
        paradas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
        [
            CrearActividad(1, esfuerzo: NivelEsfuerzo.Alto)
        ]));

        // Act
        var accion = () => strategy.GenerateAsync(Parametros(esfuerzoMaximo: NivelEsfuerzo.Bajo));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("Ninguna parada cumple con los criterios especificados.", excepcion.Message);
    }

    [Fact]
    public async Task GenerateAsync_FiltraPorTipoDeActividad()
    {
        // Arrange
        var (paradas, transporte, strategy) = CrearEstrategia();
        paradas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
        [
            CrearActividad(1, TipoActividad.Visita),
            CrearActividad(2, TipoActividad.Excursion, longitud: 0.01),
            CrearActividad(3, TipoActividad.Taller, longitud: 0.02)
        ]));
        ConfigurarGrafo(transporte, [], []);

        // Act
        var resultado = (await strategy.GenerateAsync(
            Parametros(tipos: [TipoActividad.Excursion]))).ToList();

        // Assert
        var unica = Assert.Single(resultado);
        Assert.Equal(2, unica.ParadaID);
        await transporte.Received(1).LoadAsync();
    }

    [Fact]
    public async Task GenerateAsync_FiltraPorNivelDeEsfuerzoMaximo()
    {
        // Arrange
        var (paradas, transporte, strategy) = CrearEstrategia();
        paradas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
        [
            CrearActividad(1, esfuerzo: NivelEsfuerzo.Bajo, longitud: 0),
            CrearActividad(2, esfuerzo: NivelEsfuerzo.Medio, longitud: 0.01),
            CrearActividad(3, esfuerzo: NivelEsfuerzo.Alto, longitud: 0.02)
        ]));
        ConfigurarGrafo(transporte, [], []);

        // Act
        var resultado = (await strategy.GenerateAsync(
            Parametros(esfuerzoMaximo: NivelEsfuerzo.Medio))).ToList();

        // Assert
        Assert.Equal([1, 2], resultado.Select(p => p.ParadaID));
    }

    [Fact]
    public async Task GenerateAsync_FiltraAtraccionesPorHorario()
    {
        // Arrange
        var (paradas, transporte, strategy) = CrearEstrategia();
        paradas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
        [
            // Abre después del cierre solicitado
            CrearAtraccion(1, new TimeOnly(20, 0), new TimeOnly(23, 0), longitud: 0),
            // Cierra antes del cierre solicitado
            CrearAtraccion(2, new TimeOnly(9, 0), new TimeOnly(16, 0), longitud: 0.01),
            // Cumple el horario
            CrearAtraccion(3, new TimeOnly(9, 0), new TimeOnly(18, 0), longitud: 0.02)
        ]));
        ConfigurarGrafo(transporte, [], []);

        // Act
        var resultado = (await strategy.GenerateAsync(Parametros(
            horaInicio: new TimeOnly(9, 0),
            horarioCierre: new TimeOnly(17, 0)))).ToList();

        // Assert
        var unica = Assert.Single(resultado);
        Assert.Equal(3, unica.ParadaID);
    }

    [Fact]
    public async Task GenerateAsync_OrdenaPorMenorPesoEnElGrafo()
    {
        // Arrange
        var (paradas, transporte, strategy) = CrearEstrategia();
        paradas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
        [
            CrearActividad(1),
            CrearActividad(2, longitud: 0.01),
            CrearActividad(3, longitud: 0.02)
        ]));
        ConfigurarGrafo(
            transporte,
            [1, 2, 3],
            new Dictionary<(int from, int to), double>
            {
                [(1, 2)] = 5,
                [(1, 3)] = 2,
                [(2, 3)] = 10,
                [(3, 2)] = 1
            });

        // Act
        var resultado = (await strategy.GenerateAsync(Parametros(3))).ToList();

        // Assert
        Assert.Equal([1, 3, 2], resultado.Select(p => p.ParadaID));
        await transporte.Received(1).LoadAsync();
    }

    [Fact]
    public async Task GenerateAsync_RespetaLaCantidadTotalSolicitada()
    {
        // Arrange
        var (paradas, transporte, strategy) = CrearEstrategia();
        paradas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
        [
            CrearActividad(1),
            CrearActividad(2, longitud: 0.01),
            CrearActividad(3, longitud: 0.02)
        ]));
        ConfigurarGrafo(transporte, [], []);

        // Act
        var resultado = (await strategy.GenerateAsync(Parametros(2))).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Equal([1, 2], resultado.Select(p => p.ParadaID));
    }

    [Fact]
    public async Task GenerateAsync_EligeComoInicioUnaParadaDelGrafo()
    {
        // Arrange
        var (paradas, transporte, strategy) = CrearEstrategia();
        paradas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
        [
            CrearActividad(9),
            CrearActividad(1, longitud: 0.01)
        ]));
        ConfigurarGrafo(transporte, [1], []);

        // Act
        var resultado = (await strategy.GenerateAsync(Parametros(1))).ToList();

        // Assert
        var unica = Assert.Single(resultado);
        Assert.Equal(1, unica.ParadaID);
    }

    [Fact]
    public async Task GenerateAsync_DeduplicaParadasPorIdentificador()
    {
        // Arrange
        var (paradas, transporte, strategy) = CrearEstrategia();
        var repetida = CrearActividad(1);
        paradas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
        [
            repetida,
            repetida,
            CrearActividad(2, longitud: 0.01)
        ]));
        ConfigurarGrafo(transporte, [], []);

        // Act
        var resultado = (await strategy.GenerateAsync(Parametros(5))).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Equal([1, 2], resultado.Select(p => p.ParadaID));
    }

    [Fact]
    public async Task GenerateAsync_CuandoNoHayCamino_UsaLaParadaMasCercana()
    {
        // Arrange
        var (paradas, transporte, strategy) = CrearEstrategia();
        paradas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
        [
            CrearActividad(1, latitud: 0, longitud: 0),
            CrearActividad(2, latitud: 0, longitud: 0.01),
            CrearActividad(3, latitud: 10, longitud: 10)
        ]));
        ConfigurarGrafo(transporte, [], []);

        // Act
        var resultado = (await strategy.GenerateAsync(Parametros(3))).ToList();

        // Assert
        Assert.Equal([1, 2, 3], resultado.Select(p => p.ParadaID));
    }
}
