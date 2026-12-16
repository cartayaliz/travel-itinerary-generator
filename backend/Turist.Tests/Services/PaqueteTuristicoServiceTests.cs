using Microsoft.Extensions.Caching.Distributed;
using NSubstitute;
using StackExchange.Redis;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Paquete;
using Turist.Services.Exceptions;
using Turist.Services.Services;
using Xunit;

namespace Turist.Tests.Services;

public class PaqueteTuristicoServiceTests
{
    private const string CacheKey = "reportes:comparacion-paquetes";

    private static PaqueteTuristico CrearPaquete(int id = 1, string nombre = "Pack 1") =>
        new() { PaqueteID = id, Nombre = nombre, Destino = "La Habana" };

    private static PaqueteTuristicoService CrearServicio(
        IPaqueteTuristicoRepository repositorio,
        IDistributedCache? cache = null)
    {
        cache ??= Substitute.For<IDistributedCache>();
        return new PaqueteTuristicoService(repositorio, cache);
    }

    [Fact]
    public async Task GetAllAsync_ConPaquetes_DevuelveTodosLosDtos()
    {
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        repositorio.GetAllAsync().Returns(Task.FromResult<IEnumerable<PaqueteTuristico>>(
        [
            CrearPaquete(1, "Pack 1"),
            CrearPaquete(2, "Pack 2")
        ]));

        var service = CrearServicio(repositorio);

        var resultado = (await service.GetAllAsync()).ToList();

        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, p => p.PaqueteID == 1 &&
            p.Nombre == "Pack 1" && p.Destino == "La Habana");
        Assert.Contains(resultado, p => p.PaqueteID == 2);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDto()
    {
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        repositorio.GetByIdAsync(3)
            .Returns(Task.FromResult<PaqueteTuristico?>(CrearPaquete(3, "Pack 3")));

        var service = CrearServicio(repositorio);

        var resultado = await service.GetByIdAsync(3);

        Assert.Equal(3, resultado.PaqueteID);
        Assert.Equal("Pack 3", resultado.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        var service = CrearServicio(
            Substitute.For<IPaqueteTuristicoRepository>());

        var accion = () => service.GetByIdAsync(99);

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Paquete no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaElPaqueteEInvalidaCache()
    {
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        var cache = Substitute.For<IDistributedCache>();
        var service = CrearServicio(repositorio, cache);

        await service.CreateAsync(new PaqueteCreateDto("Pack Nuevo", "Trinidad"));

        await repositorio.Received(1).AddAsync(Arg.Is<PaqueteTuristico>(p =>
            p.Nombre == "Pack Nuevo" && p.Destino == "Trinidad"));

        await cache.Received(1).RemoveAsync(
            CacheKey, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_CuandoRedisFalla_NoInterrumpeLaCreacion()
    {
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        var cache = Substitute.For<IDistributedCache>();

        cache.RemoveAsync(CacheKey, Arg.Any<CancellationToken>())
            .Returns(Task.FromException(
                new RedisException("Redis no disponible.")));

        var service = CrearServicio(repositorio, cache);

        await service.CreateAsync(new PaqueteCreateDto("Pack Nuevo", "Trinidad"));

        await repositorio.Received(1).AddAsync(
            Arg.Is<PaqueteTuristico>(p => p.Nombre == "Pack Nuevo"));
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaNombreDestinoEInvalidaCache()
    {
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        var paquete = CrearPaquete(1, "Antiguo");

        repositorio.GetByIdAsync(1)
            .Returns(Task.FromResult<PaqueteTuristico?>(paquete));

        var cache = Substitute.For<IDistributedCache>();
        var service = CrearServicio(repositorio, cache);

        await service.UpdateAsync(1, new PaqueteCreateDto("Nuevo", "Viñales"));

        Assert.Equal("Nuevo", paquete.Nombre);
        Assert.Equal("Viñales", paquete.Destino);

        await repositorio.Received(1).UpdateAsync(paquete);
        await cache.Received(1).RemoveAsync(
            CacheKey, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoRedisFalla_NoInterrumpeLaActualizacion()
    {
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        var paquete = CrearPaquete(1, "Antiguo");

        repositorio.GetByIdAsync(1)
            .Returns(Task.FromResult<PaqueteTuristico?>(paquete));

        var cache = Substitute.For<IDistributedCache>();

        cache.RemoveAsync(CacheKey, Arg.Any<CancellationToken>())
            .Returns(Task.FromException(
                new RedisException("Redis no disponible.")));

        var service = CrearServicio(repositorio, cache);

        await service.UpdateAsync(1, new PaqueteCreateDto("Nuevo", "Viñales"));

        Assert.Equal("Nuevo", paquete.Nombre);
        Assert.Equal("Viñales", paquete.Destino);
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcion()
    {
        var service = CrearServicio(
            Substitute.For<IPaqueteTuristicoRepository>());

        var accion = () => service.UpdateAsync(
            99, new PaqueteCreateDto("Nuevo", "Destino"));

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Paquete no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaElPaqueteEInvalidaCache()
    {
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        var paquete = CrearPaquete(1);

        repositorio.GetByIdAsync(1)
            .Returns(Task.FromResult<PaqueteTuristico?>(paquete));

        var cache = Substitute.For<IDistributedCache>();
        var service = CrearServicio(repositorio, cache);

        await service.DeleteAsync(1);

        await repositorio.Received(1).DeleteAsync(paquete);
        await cache.Received(1).RemoveAsync(
            CacheKey, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_CuandoRedisFalla_NoInterrumpeLaEliminacion()
    {
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        var paquete = CrearPaquete(1);

        repositorio.GetByIdAsync(1)
            .Returns(Task.FromResult<PaqueteTuristico?>(paquete));

        var cache = Substitute.For<IDistributedCache>();

        cache.RemoveAsync(CacheKey, Arg.Any<CancellationToken>())
            .Returns(Task.FromException(
                new RedisException("Redis no disponible.")));

        var service = CrearServicio(repositorio, cache);

        await service.DeleteAsync(1);

        await repositorio.Received(1).DeleteAsync(paquete);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        var service = CrearServicio(
            Substitute.For<IPaqueteTuristicoRepository>());

        var accion = () => service.DeleteAsync(99);

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Paquete no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarCategoriasAsync_LimpiaYVuelveAAsignarLasRelaciones()
    {
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        var service = CrearServicio(repositorio);

        await service.AsignarCategoriasAsync(5, [1, 2, 3]);

        await repositorio.Received(1).LimpiarCategoriasAsync(5);

        await repositorio.Received(1).AsignarCategoriasAsync(
            Arg.Is<List<Paquete_Categoria>>(lista =>
                lista.Count == 3 &&
                lista.All(r => r.PaqueteID == 5) &&
                lista.Select(r => r.CategoriaID)
                    .SequenceEqual(new[] { 1, 2, 3 })));
    }
}
