using Microsoft.Extensions.Caching.Distributed;
using NSubstitute;
using StackExchange.Redis;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Categoria;
using Turist.Services.Exceptions;
using Turist.Services.Services;
using Xunit;

namespace Turist.Tests.Services;

public class CategoriaServiceTests
{
    private const string CacheKey = "reportes:comparacion-paquetes";

    private static Categoria CrearCategoria(int id = 1, string nombre = "Cultural") =>
        new() { CategoriaID = id, Nombre = nombre };

    private static CategoriaService CrearServicio(
        FakeCategoriaRepository repositorio,
        IDistributedCache? cache = null)
    {
        cache ??= Substitute.For<IDistributedCache>();
        return new CategoriaService(repositorio, cache);
    }

    [Fact]
    public async Task GetAllAsync_ConCategorias_DevuelveTodosLosDtos()
    {
        var repositorio = new FakeCategoriaRepository();
        repositorio.Categorias.AddRange(
        [
            CrearCategoria(1, "Cultural"),
            CrearCategoria(2, "Aventura")
        ]);

        var service = CrearServicio(repositorio);

        var resultado = (await service.GetAllAsync()).ToList();

        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, c => c.CategoriaID == 1 && c.Nombre == "Cultural");
        Assert.Contains(resultado, c => c.CategoriaID == 2 && c.Nombre == "Aventura");
    }

    [Fact]
    public async Task GetAllAsync_SinCategorias_DevuelveColeccionVacia()
    {
        var service = CrearServicio(new FakeCategoriaRepository());

        var resultado = await service.GetAllAsync();

        Assert.Empty(resultado);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDtoMapeado()
    {
        var repositorio = new FakeCategoriaRepository();
        repositorio.Categorias.Add(CrearCategoria(7, "Gastronomía"));

        var service = CrearServicio(repositorio);

        var resultado = await service.GetByIdAsync(7);

        Assert.Equal(7, resultado.CategoriaID);
        Assert.Equal("Gastronomía", resultado.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        var service = CrearServicio(new FakeCategoriaRepository());

        var accion = () => service.GetByIdAsync(99);

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Categoría no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaLaCategoria()
    {
        var repositorio = new FakeCategoriaRepository();
        var cache = Substitute.For<IDistributedCache>();
        var service = CrearServicio(repositorio, cache);

        await service.CreateAsync(new CategoriaCreateDto("Gastronomía"));

        var creada = Assert.Single(repositorio.Categorias);
        Assert.Equal("Gastronomía", creada.Nombre);

        await cache.Received(1).RemoveAsync(
            CacheKey, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_CuandoRedisFalla_NoInterrumpeLaCreacion()
    {
        var repositorio = new FakeCategoriaRepository();
        var cache = Substitute.For<IDistributedCache>();

        cache.RemoveAsync(CacheKey, Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new RedisException("Redis no disponible.")));

        var service = CrearServicio(repositorio, cache);

        await service.CreateAsync(new CategoriaCreateDto("Gastronomía"));

        Assert.Single(repositorio.Categorias);
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaElNombre()
    {
        var repositorio = new FakeCategoriaRepository();
        var categoria = CrearCategoria(1, "Cultural");
        repositorio.Categorias.Add(categoria);

        var cache = Substitute.For<IDistributedCache>();
        var service = CrearServicio(repositorio, cache);

        await service.UpdateAsync(1, new CategoriaCreateDto("Histórico"));

        Assert.Equal("Histórico", categoria.Nombre);

        await cache.Received(1).RemoveAsync(
            CacheKey, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoRedisFalla_NoInterrumpeLaActualizacion()
    {
        var repositorio = new FakeCategoriaRepository();
        var categoria = CrearCategoria(1, "Cultural");
        repositorio.Categorias.Add(categoria);

        var cache = Substitute.For<IDistributedCache>();

        cache.RemoveAsync(CacheKey, Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new RedisException("Redis no disponible.")));

        var service = CrearServicio(repositorio, cache);

        await service.UpdateAsync(1, new CategoriaCreateDto("Histórico"));

        Assert.Equal("Histórico", categoria.Nombre);
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcion()
    {
        var service = CrearServicio(new FakeCategoriaRepository());

        var accion = () => service.UpdateAsync(99, new CategoriaCreateDto("Histórico"));

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Categoría no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaLaCategoria()
    {
        var repositorio = new FakeCategoriaRepository();
        repositorio.Categorias.Add(CrearCategoria(1, "Cultural"));

        var cache = Substitute.For<IDistributedCache>();
        var service = CrearServicio(repositorio, cache);

        await service.DeleteAsync(1);

        Assert.Empty(repositorio.Categorias);

        await cache.Received(1).RemoveAsync(
            CacheKey, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_CuandoRedisFalla_NoInterrumpeLaEliminacion()
    {
        var repositorio = new FakeCategoriaRepository();
        repositorio.Categorias.Add(CrearCategoria(1, "Cultural"));

        var cache = Substitute.For<IDistributedCache>();

        cache.RemoveAsync(CacheKey, Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new RedisException("Redis no disponible.")));

        var service = CrearServicio(repositorio, cache);

        await service.DeleteAsync(1);

        Assert.Empty(repositorio.Categorias);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        var service = CrearServicio(new FakeCategoriaRepository());

        var accion = () => service.DeleteAsync(99);

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Categoría no encontrada.", excepcion.Message);
    }

    private sealed class FakeCategoriaRepository : ICategoriaRepository
    {
        public List<Categoria> Categorias { get; } = [];

        public Task<IEnumerable<Categoria>> GetAllAsync() =>
            Task.FromResult<IEnumerable<Categoria>>(Categorias);

        public Task<Categoria?> GetByIdAsync(int id) =>
            Task.FromResult(Categorias.FirstOrDefault(c => c.CategoriaID == id));

        public Task AddAsync(Categoria categoria)
        {
            Categorias.Add(categoria);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Categoria categoria) =>
            Task.CompletedTask;

        public Task DeleteAsync(Categoria categoria)
        {
            Categorias.Remove(categoria);
            return Task.CompletedTask;
        }
    }
}
