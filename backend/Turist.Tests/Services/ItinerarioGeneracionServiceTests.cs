using Microsoft.Extensions.Caching.Distributed;
using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Interfaces;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Services.Itinerarios;
using Turist.Services.Exceptions;
using Xunit;
using static Turist.Tests.Common.ItinerarioTestData;

namespace Turist.Tests.Services;

/// <summary>
/// Tests de <see cref="ItinerarioGeneracionService"/>: generación automática de itinerarios.
/// </summary>
public class ItinerarioGeneracionServiceTests
{
    private sealed record Servicio(
        IItinerarioRepository Itinerarios,
        IItineraryGenerationStrategy Estrategia,
        IItinerarioAsignacionRepository Asignaciones,
        IGuiaRepository Guias,
        IDistributedCache Cache,
        IUnitOfWork UnitOfWork,
        ItinerarioGeneracionService Service);

    private static Servicio CrearServicio()
    {
        var itinerarios = Substitute.For<IItinerarioRepository>();
        var estrategia = Substitute.For<IItineraryGenerationStrategy>();
        var asignaciones = Substitute.For<IItinerarioAsignacionRepository>();
        var guias = Substitute.For<IGuiaRepository>();
        var cache = Substitute.For<IDistributedCache>();
        var unitOfWork = Substitute.For<IUnitOfWork>();

        // Simula una autorización válida para los paquetes de las pruebas.
        guias.IsAuthorizedForPackageAsync(
                Arg.Any<int>(),
                Arg.Any<int>())
            .Returns(true);

        // Ejecuta la operación recibida dentro de la transacción simulada.
        unitOfWork
            .ExecuteInTransactionAsync(Arg.Any<Func<Task>>())
            .Returns(callInfo => callInfo.Arg<Func<Task>>()());

        var service = new ItinerarioGeneracionService(
            estrategia,
            itinerarios,
            asignaciones,
            guias,
            cache,
            unitOfWork);

        return new Servicio(
            itinerarios,
            estrategia,
            asignaciones,
            guias,
            cache,
            unitOfWork,
            service);
    }

    [Fact]
    public async Task GenerarItinerarioAutomaticoAsync_ConCantidadInvalida_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.GenerarItinerarioAutomaticoAsync(Parametros(0));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("La cantidad total debe ser mayor a cero.", excepcion.Message);
    }

    [Fact]
    public async Task GenerarItinerarioAutomaticoAsync_SinActividades_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();
        s.Estrategia.GenerateAsync(Arg.Any<ItineraryGenerationParametersDto>())
            .Returns(Task.FromResult<IEnumerable<Parada>>([]));

        // Act
        var accion = () => s.Service.GenerarItinerarioAutomaticoAsync(Parametros());

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("No hay actividades que cumplan con los criterios.", excepcion.Message);
    }

    [Fact]
    public async Task GenerarItinerarioAutomaticoAsync_CalculaMetricasYOrdenaLasParadas()
    {
        // Arrange
        var s = CrearServicio();
        var dto = Parametros(3, 2);

        Parada[] seleccion =
        [
            CrearActividad(1, "Visita", TipoActividad.Visita, categoriaId: 1),
            CrearActividad(2, "Excursión", TipoActividad.Excursion, categoriaId: 2),
            CrearActividad(3, "Taller", TipoActividad.Taller, categoriaId: 1)
        ];

        s.Estrategia.GenerateAsync(dto)
            .Returns(Task.FromResult<IEnumerable<Parada>>(seleccion));

        var antes = DateTime.UtcNow;

        // Act
        var resultado = await s.Service.GenerarItinerarioAutomaticoAsync(dto);

        // Assert
        Assert.StartsWith("Itinerario Automático -", resultado.Nombre);
        Assert.Equal(OrigenItinerario.Automatico, resultado.Origen);
        Assert.Equal(2, resultado.GuiaID);
        Assert.Equal(3, resultado.CantidadActividades);
        Assert.Equal(1, resultado.ProporcionVisitas);
        Assert.Equal(1, resultado.ProporcionExcursiones);
        Assert.Equal(1, resultado.ProporcionTalleres);
        Assert.Equal(2, resultado.CoberturaCategorias);
        Assert.Equal([1, 2, 3], resultado.ItinerarioParadas.Select(p => p.Orden));
        Assert.Equal([1, 2, 3], resultado.ItinerarioParadas.Select(p => p.ParadaID));
        Assert.InRange(resultado.FechaCreacion, antes, DateTime.UtcNow);

        await s.Itinerarios.Received(1).AddAsync(Arg.Is<Itinerario>(i =>
            i.ItinerarioParadas.Count == 3 &&
            i.ItinerarioParadas.All(p => ReferenceEquals(p.Itinerario, i))));
    }
}
