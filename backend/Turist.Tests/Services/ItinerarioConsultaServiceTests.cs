using NSubstitute;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Parada;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Services.Itinerarios;
using Xunit;
using static Turist.Tests.Common.ItinerarioTestData;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

/// <summary>
/// Tests de <see cref="ItinerarioConsultaService"/>: consultas de itinerarios.
/// </summary>
public class ItinerarioConsultaServiceTests
{
    private sealed record Servicio(
        IItinerarioRepository Itinerarios,
        IItinerarioParadasRepository Paradas,
        IGuiaRepository Guias,
        ItinerarioConsultaService Service);

    private static Servicio CrearServicio()
    {
        var itinerarios = Substitute.For<IItinerarioRepository>();
        var paradas = Substitute.For<IItinerarioParadasRepository>();
        var guias = Substitute.For<IGuiaRepository>();

        return new Servicio(
            itinerarios,
            paradas,
            guias,
            new ItinerarioConsultaService(itinerarios, paradas, guias));
    }

    [Fact]
    public async Task GetByGuiaIdAsync_MapeaElNombreDelGuia()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByGuiaIdAsync(1).Returns(Task.FromResult<IEnumerable<Itinerario>>(
        [
            CrearItinerario(1, "Ruta 1", 1)
        ]));
        s.Guias.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(CrearGuia(1, "Guía 1")));

        // Act
        var resultado = (await s.Service.GetByGuiaIdAsync(1)).ToList();

        // Assert
        var unico = Assert.Single(resultado);
        Assert.Equal(1, unico.ItinerarioID);
        Assert.Equal("Guía 1", unico.NombreGuia);
        Assert.Equal("EnRevision", unico.Estado);
    }

    [Fact]
    public async Task GetByTuristaIdAsync_MapeaElItinerarioConSusParadasOrdenadas()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta 1", 1);
        var act1 = CrearActividad(1, "Primera");
        var act2 = CrearActividad(2, "Segunda");
        itinerario.ItinerarioParadas =
        [
            CrearParadaEnItinerario(itinerario, act2, 2),
            CrearParadaEnItinerario(itinerario, act1, 1)
        ];
        s.Paradas.GetByTuristaIdWithParadasOrderedAsync(10)
            .Returns(Task.FromResult<IEnumerable<Itinerario>>([itinerario]));

        // Act
        var resultado = (await s.Service.GetByTuristaIdAsync(10)).ToList();

        // Assert
        var unico = Assert.Single(resultado);
        Assert.Equal(1, unico.ItinerarioID);
        Assert.Equal([1, 2], unico.Paradas.Select(p => p.Orden));
        Assert.Equal(["Primera", "Segunda"], unico.Paradas.Select(p => p.Parada.Nombre));
    }

    [Fact]
    public async Task GetParadasAsync_CuandoNoExiste_LanzaKeyNotFoundException()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.GetParadasAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Itinerario con ID 99 no encontrado", excepcion.Message);
    }

    [Fact]
    public async Task GetParadasAsync_DevuelveLasParadasOrdenadasYFiltradas()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1);
        var act1 = CrearActividad(1, "Primera");
        var act2 = CrearActividad(2, "Segunda");
        itinerario.ItinerarioParadas =
        [
            CrearParadaEnItinerario(itinerario, act2, 2),
            CrearParadaEnItinerario(itinerario, act1, 1)
        ];
        s.Paradas.GetByIdWithParadasAsync(1).Returns(Task.FromResult<Itinerario?>(itinerario));

        // Act
        var resultado = (await s.Service.GetParadasAsync(1)).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Equal("Primera", resultado[0].Nombre);
        Assert.Equal("Segunda", resultado[1].Nombre);
    }
}
