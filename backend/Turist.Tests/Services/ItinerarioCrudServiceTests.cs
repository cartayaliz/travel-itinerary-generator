using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Services.Itinerarios;
using Turist.Tests.Common;
using Microsoft.Extensions.Caching.Distributed;
using Xunit;
using static Turist.Tests.Common.ItinerarioTestData;
using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

/// <summary>
/// Tests de <see cref="ItinerarioCrudService"/>: CRUD de itinerarios.
/// </summary>
public class ItinerarioCrudServiceTests
{
    private sealed record Servicio(
        IItinerarioRepository Itinerarios,
        IItinerarioValidacionRepository ItinerarioValidaciones,
        IGuiaRepository Guias,
        IValidacionRepository Validaciones,
        IDistributedCache Cache,
        ItinerarioCrudService Service);

    private static Servicio CrearServicio()
    {
        var itinerarios = Substitute.For<IItinerarioRepository>();
        var itinerarioValidaciones = Substitute.For<IItinerarioValidacionRepository>();
        var guias = Substitute.For<IGuiaRepository>();
        var validaciones = Substitute.For<IValidacionRepository>();
        var cache = Substitute.For<IDistributedCache>();

        return new Servicio(
            itinerarios,
            itinerarioValidaciones,
            guias,
            validaciones,
            cache,
            new ItinerarioCrudService(
                itinerarios,
                itinerarioValidaciones,
                guias,
                validaciones,
                cache));
    }

    // ==========================================
    // Consulta general
    // ==========================================

    [Fact]
    public async Task GetAllAsync_MapeaElNombreDelGuiaYEstadoPorDefecto()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetAllAsync().Returns(Task.FromResult<IEnumerable<Itinerario>>(
        [
            CrearItinerario(1, "Ruta 1", 1),
            CrearItinerario(2, "Ruta 2", 2)
        ]));
        s.Guias.GetAllAsync().Returns(Task.FromResult<IEnumerable<Usuario>>(
        [
            CrearGuia(1, "Guía 1")
        ]));

        // Act
        var resultado = (await s.Service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Equal("Guía 1", resultado[0].NombreGuia);
        Assert.All(resultado, i =>
        {
            Assert.Equal("EnRevision", i.Estado);
            Assert.Equal(string.Empty, i.Observaciones);
        });
        Assert.Null(resultado[1].NombreGuia);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_UsaLaUltimaValidacion()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta 1", 1);
        itinerario.Validaciones =
        [
            new Validacion
            {
                ValidacionID = 1,
                Estado = EstadoValidacion.Rechazado,
                FechaValidacion = new DateTime(2026, 1, 1),
                Observaciones = "Antigua"
            },
            new Validacion
            {
                ValidacionID = 2,
                Estado = EstadoValidacion.Aprobado,
                FechaValidacion = new DateTime(2026, 2, 1),
                Observaciones = "Reciente"
            }
        ];

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.Guias.GetByIdAsync(1)
            .Returns(Task.FromResult<Usuario?>(CrearGuia(1, "Guía 1")));

        // Act
        var resultado = await s.Service.GetByIdAsync(1);

        // Assert
        Assert.Equal("Aprobado", resultado.Estado);
        Assert.Equal("Reciente", resultado.Observaciones);
        Assert.Equal("Guía 1", resultado.NombreGuia);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaKeyNotFoundException()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.GetByIdAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }

    // ==========================================
    // Alta
    // ==========================================

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaElItinerario()
    {
        // Arrange
        var s = CrearServicio();
        var antes = DateTime.UtcNow;

        // Act
        await s.Service.CreateAsync(Dto("Nueva Ruta", 4));

        // Assert
        await s.Itinerarios.Received(1).AddAsync(Arg.Is<Itinerario>(i =>
            i.Nombre == "Nueva Ruta" &&
            i.Origen == OrigenItinerario.Automatico &&
            i.GuiaID == 4 &&
            i.CantidadActividades == 5 &&
            i.ProporcionVisitas == 2 &&
            i.ProporcionExcursiones == 2 &&
            i.ProporcionTalleres == 1 &&
            i.CoberturaCategorias == 3 &&
            i.FechaCreacion >= antes && i.FechaCreacion <= DateTime.UtcNow));
    }

    // ==========================================
    // Actualización
    // ==========================================

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaTodosLosCampos()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Antigua", 1);

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        // Act
        await s.Service.UpdateAsync(1, Dto("Nueva", 7));

        // Assert
        Assert.Equal("Nueva", itinerario.Nombre);
        Assert.Equal(OrigenItinerario.Automatico, itinerario.Origen);
        Assert.Equal(7, itinerario.GuiaID);
        Assert.Equal(5, itinerario.CantidadActividades);
        Assert.Equal(3, itinerario.CoberturaCategorias);
        Assert.True(itinerario.FueEditadoPorGuia);

        await s.Itinerarios.Received(1).UpdateAsync(itinerario);
        await s.Validaciones.Received(1).EliminarValidacionesPorItinerarioIdAsync(1);
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaKeyNotFoundException()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.UpdateAsync(99, Dto());

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }

    // ==========================================
    // Baja
    // ==========================================

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaElItinerario()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1);

        s.Itinerarios.GetByIdAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        s.ItinerarioValidaciones.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));

        // Act
        await s.Service.DeleteAsync(1);

        // Assert
        await s.Itinerarios.Received(1).DeleteAsync(itinerario);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaKeyNotFoundException()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.DeleteAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }
}
