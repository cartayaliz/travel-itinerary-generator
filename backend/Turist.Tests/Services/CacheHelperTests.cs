using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Turist.Services.Services;
using Xunit;

namespace Turist.Tests.Services;

public record DatoCache(string Nombre, int Valor);

public class CacheHelperTests
{
    private sealed class FakeDistributedCache : IDistributedCache
    {
        private readonly Dictionary<string, byte[]> _valores = new();

        public int Lecturas { get; private set; }
        public int Escrituras { get; private set; }
        public DistributedCacheEntryOptions? UltimasOpciones { get; private set; }

        public void Sembrar(string key, string json)
        {
            _valores[key] = Encoding.UTF8.GetBytes(json);
        }

        public byte[]? Get(string key)
        {
            Lecturas++;
            return _valores.TryGetValue(key, out var valor) ? valor : null;
        }

        public Task<byte[]?> GetAsync(string key, CancellationToken token = default) =>
            Task.FromResult(Get(key));

        public void Set(string key, byte[] value, DistributedCacheEntryOptions options)
        {
            Escrituras++;
            UltimasOpciones = options;
            _valores[key] = value;
        }

        public Task SetAsync(
            string key,
            byte[] value,
            DistributedCacheEntryOptions options,
            CancellationToken token = default)
        {
            Set(key, value, options);
            return Task.CompletedTask;
        }

        public void Refresh(string key) { }

        public Task RefreshAsync(string key, CancellationToken token = default) =>
            Task.CompletedTask;

        public void Remove(string key) => _valores.Remove(key);

        public Task RemoveAsync(string key, CancellationToken token = default)
        {
            Remove(key);
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task GetOrCreateAsync_ConClaveInexistente_EjecutaFabricaYGuardaElResultado()
    {
        // Arrange
        var cache = new FakeDistributedCache();
        var ejecuciones = 0;

        Task<DatoCache> Fabrica()
        {
            ejecuciones++;
            return Task.FromResult(new DatoCache("Ana", 1));
        }

        // Act
        var primero = await cache.GetOrCreateAsync("dato", Fabrica, TimeSpan.FromMinutes(5));
        var segundo = await cache.GetOrCreateAsync("dato", Fabrica, TimeSpan.FromMinutes(5));

        // Assert
        Assert.Equal(new DatoCache("Ana", 1), primero);
        Assert.Equal(primero, segundo);
        Assert.Equal(1, ejecuciones);
        Assert.Equal(1, cache.Escrituras);
        Assert.Equal(TimeSpan.FromMinutes(5),
            cache.UltimasOpciones!.AbsoluteExpirationRelativeToNow);
    }

    [Fact]
    public async Task GetOrCreateAsync_ConValorEnCache_NoEjecutaLaFabrica()
    {
        // Arrange
        var cache = new FakeDistributedCache();
        cache.Sembrar("dato", JsonSerializer.Serialize(new DatoCache("Cache", 7)));

        Task<DatoCache> Fabrica()
        {
            throw new InvalidOperationException("No debería ejecutarse");
        }

        // Act
        var resultado = await cache.GetOrCreateAsync(
            "dato", Fabrica, TimeSpan.FromMinutes(1));

        // Assert
        Assert.Equal(new DatoCache("Cache", 7), resultado);
        Assert.Equal(0, cache.Escrituras);
    }

    [Fact]
    public async Task GetOrCreateAsync_ConJsonInvalido_RecalculaYReescribe()
    {
        // Arrange
        var cache = new FakeDistributedCache();
        cache.Sembrar("dato", "{esto no es json");

        // Act
        var resultado = await cache.GetOrCreateAsync(
            "dato",
            () => Task.FromResult(new DatoCache("Nuevo", 2)),
            TimeSpan.FromMinutes(1));

        // Assert
        Assert.Equal(new DatoCache("Nuevo", 2), resultado);
        Assert.Equal(1, cache.Escrituras);
    }

    [Fact]
    public async Task GetOrCreateAsync_ConJsonNulo_RecalculaYReescribe()
    {
        // Arrange
        var cache = new FakeDistributedCache();
        cache.Sembrar("dato", "null");

        // Act
        var resultado = await cache.GetOrCreateAsync(
            "dato",
            () => Task.FromResult(new DatoCache("Nuevo", 3)),
            TimeSpan.FromMinutes(1));

        // Assert
        Assert.Equal(new DatoCache("Nuevo", 3), resultado);
        Assert.Equal(1, cache.Escrituras);
    }

    [Fact]
    public async Task GetOrCreateAsync_UsaClavesIndependientes()
    {
        // Arrange
        var cache = new FakeDistributedCache();

        // Act
        var primero = await cache.GetOrCreateAsync(
            "clave-1", () => Task.FromResult(new DatoCache("Uno", 1)), TimeSpan.FromMinutes(1));
        var segundo = await cache.GetOrCreateAsync(
            "clave-2", () => Task.FromResult(new DatoCache("Dos", 2)), TimeSpan.FromMinutes(1));

        // Assert
        Assert.Equal("Uno", primero.Nombre);
        Assert.Equal("Dos", segundo.Nombre);
        Assert.Equal(2, cache.Escrituras);
        Assert.Equal(2, cache.Lecturas);
    }
}
