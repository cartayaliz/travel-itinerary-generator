using Microsoft.Extensions.Caching.Distributed;
using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Parada;
using Turist.Services.Exceptions;
using Turist.Services.Services;
using Xunit;

namespace Turist.Tests.Services;

public class ParadaServiceTests
{
    private const string ClaveCacheRF02 = "reportes:actividades-mas-usadas";

    private static Atraccion CrearAtraccion(int id = 1, string nombre = "Estatua") =>
        new()
        {
            ParadaID = id,
            Nombre = nombre,
            Latitud = 23.1,
            Longitud = -82.4,
            CategoriaID = 1,
            GuiaID = 2,
            HorarioApertura = new TimeOnly(9, 0),
            HorarioCierre = new TimeOnly(17, 0)
        };

    private static Actividad CrearActividad(int id = 2, string nombre = "Tour Catedral") =>
        new()
        {
            ParadaID = id,
            Nombre = nombre,
            Latitud = 23.2,
            Longitud = -82.3,
            CategoriaID = 1,
            GuiaID = 2,
            Tipo = TipoActividad.Visita,
            NivelEsfuerzo = NivelEsfuerzo.Medio,
            HoraInicio = new TimeOnly(10, 0),
            DuracionMinutos = 60
        };

    private static ParadaCreateDto DtoAtraccion(string nombre = "Estatua") =>
        new(nombre, 23.1, -82.4, 1, 2, TipoParada.Atraccion,
            new TimeOnly(9, 0), new TimeOnly(17, 0),
            null, null, null, null);

    private static ParadaCreateDto DtoActividad(string nombre = "Tour") =>
        new(nombre, 23.2, -82.3, 1, 2, TipoParada.Actividad,
            null, null,
            "Excursion", "Alto", new TimeOnly(10, 30), 90);

    private static (IParadaRepository Repositorio, IDistributedCache Cache, ParadaService Service)
        CrearServicio()
    {
        var repositorio = Substitute.For<IParadaRepository>();
        var cache = Substitute.For<IDistributedCache>();

        var service = new ParadaService(repositorio, cache);

        return (repositorio, cache, service);
    }

    [Fact]
    public async Task GetAllAsync_MapeaAtraccionesYActividades()
    {
        var (repositorio, _, service) = CrearServicio();

        repositorio.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
        [
            CrearAtraccion(1, "Estatua"),
            CrearActividad(2, "Tour Catedral")
        ]));

        var resultado = (await service.GetAllAsync()).ToList();

        Assert.Equal(2, resultado.Count);

        var atraccion = Assert.Single(resultado, p => p.ParadaID == 1);
        Assert.Equal(TipoParada.Atraccion, atraccion.TipoParada);
        Assert.Equal(new TimeOnly(9, 0), atraccion.HorarioApertura);
        Assert.Null(atraccion.TipoActividad);

        var actividad = Assert.Single(resultado, p => p.ParadaID == 2);
        Assert.Equal(TipoParada.Actividad, actividad.TipoParada);
        Assert.Equal("Visita", actividad.TipoActividad);
        Assert.Equal("Medio", actividad.NivelEsfuerzo);
        Assert.Equal(60, actividad.DuracionMinutos);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDto()
    {
        var (repositorio, _, service) = CrearServicio();

        repositorio.GetByIdAsync(1).Returns(
            Task.FromResult<Parada?>(CrearAtraccion(1, "Estatua")));

        var resultado = await service.GetByIdAsync(1);

        Assert.Equal(1, resultado.ParadaID);
        Assert.Equal("Estatua", resultado.Nombre);
        Assert.Equal(TipoParada.Atraccion, resultado.TipoParada);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        var (_, _, service) = CrearServicio();

        var accion = () => service.GetByIdAsync(99);

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Parada no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConNombreDuplicado_LanzaExcepcion()
    {
        var (repositorio, cache, service) = CrearServicio();

        repositorio.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
        [
            CrearAtraccion(1, "Estatua")
        ]));

        var accion = () => service.CreateAsync(DtoAtraccion("ESTATUA"));

        await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);

        await repositorio.DidNotReceive().AddAsync(Arg.Any<Parada>());
        await cache.DidNotReceive().RemoveAsync(
            ClaveCacheRF02, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_ConAtraccion_AgregaLaEntidadMapeada()
    {
        var (repositorio, _, service) = CrearServicio();

        repositorio.GetAllAsync().Returns(
            Task.FromResult<IEnumerable<Parada>>([]));

        await service.CreateAsync(DtoAtraccion("Estatua"));

        await repositorio.Received(1).AddAsync(Arg.Is<Parada>(p =>
            p is Atraccion &&
            p.Nombre == "Estatua" &&
            p.Latitud == 23.1 &&
            p.Longitud == -82.4 &&
            p.CategoriaID == 1 &&
            p.GuiaID == 2 &&
            ((Atraccion)p).HorarioApertura == new TimeOnly(9, 0)));
    }

    [Fact]
    public async Task CreateAsync_ConActividad_AgregaLaEntidadConTipoYEsfuerzo()
    {
        var (repositorio, _, service) = CrearServicio();

        repositorio.GetAllAsync().Returns(
            Task.FromResult<IEnumerable<Parada>>([]));

        await service.CreateAsync(DtoActividad("Tour"));

        await repositorio.Received(1).AddAsync(Arg.Is<Parada>(p =>
            p is Actividad &&
            ((Actividad)p).Tipo == TipoActividad.Excursion &&
            ((Actividad)p).NivelEsfuerzo == NivelEsfuerzo.Alto &&
            ((Actividad)p).HoraInicio == new TimeOnly(10, 30) &&
            ((Actividad)p).DuracionMinutos == 90));
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaLaEntidadEInvalidaCache()
    {
        var (repositorio, cache, service) = CrearServicio();

        var actividad = CrearActividad(2, "Antigua");
        repositorio.GetByIdAsync(2).Returns(
            Task.FromResult<Parada?>(actividad));

        await service.UpdateAsync(2, DtoActividad("Nueva"));

        Assert.Equal("Nueva", actividad.Nombre);
        Assert.Equal(TipoActividad.Excursion, actividad.Tipo);
        Assert.Equal(NivelEsfuerzo.Alto, actividad.NivelEsfuerzo);

        await repositorio.Received(1).UpdateAsync(actividad);

        await cache.Received(1).RemoveAsync(
            ClaveCacheRF02, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcionSinInvalidarCache()
    {
        var (repositorio, cache, service) = CrearServicio();

        var accion = () => service.UpdateAsync(99, DtoAtraccion());

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);

        Assert.Equal("Parada no encontrada.", excepcion.Message);

        await cache.DidNotReceive().RemoveAsync(
            ClaveCacheRF02, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaLaParadaEInvalidaCache()
    {
        var (repositorio, cache, service) = CrearServicio();

        var parada = CrearAtraccion(1);
        repositorio.GetByIdAsync(1).Returns(
            Task.FromResult<Parada?>(parada));

        await service.DeleteAsync(1);

        await repositorio.Received(1).DeleteAsync(parada);

        await cache.Received(1).RemoveAsync(
            ClaveCacheRF02, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcionSinInvalidarCache()
    {
        var (repositorio, cache, service) = CrearServicio();

        var accion = () => service.DeleteAsync(99);

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);

        Assert.Equal("Parada no encontrada.", excepcion.Message);

        await cache.DidNotReceive().RemoveAsync(
            ClaveCacheRF02, Arg.Any<CancellationToken>());
    }
}
