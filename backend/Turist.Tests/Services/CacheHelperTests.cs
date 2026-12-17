using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Turist.Services.Services;
using StackExchange.Redis;
using Xunit;

namespace Turist.Tests.Services;

public record DatoCache(string Nombre, int Valor);

public class CacheHelperTests
{
    private sealed class FakeDistributedCache : IDistributedCache
    {
        private readonly Dictionary<string, byte[]> _valores = new();
        private readonly Dictionary<string, DateTimeOffset?> _expiraciones = new();

        public int Lecturas { get; private set; }
        public int Escrituras { get; private set; }

        public DistributedCacheEntryOptions? UltimasOpciones { get; private set; }

        public bool FallarAlLeer { get; set; }
        public bool FallarAlEscribir { get; set; }
        public Exception? ExcepcionLectura { get; set; }
        public Exception? ExcepcionEscritura { get; set; }

        public void Sembrar(string key, string json)
        {
            _valores[key] = Encoding.UTF8.GetBytes(json);
            _expiraciones[key] = null;
        }

        public byte[]? Get(string key)
        {
            Lecturas++;

            if (FallarAlLeer)
                throw ExcepcionLectura ?? new RedisException("Error simulado al leer Redis.");

            if (!_valores.TryGetValue(key, out var valor))
                return null;

            if (_expiraciones.TryGetValue(key, out var expiracion) &&
                expiracion.HasValue &&
                expiracion.Value <= DateTimeOffset.UtcNow)
            {
                Remove(key);
                return null;
            }

            return valor;
        }

        public Task<byte[]?> GetAsync(string key, CancellationToken token = default) =>
            Task.FromResult(Get(key));

        public void Set(
            string key,
            byte[] value,
            DistributedCacheEntryOptions options)
        {
            Escrituras++;

            if (FallarAlEscribir)
                throw ExcepcionEscritura ?? new RedisException("Error simulado al guardar en Redis.");

            UltimasOpciones = options;
            _valores[key] = value;

            _expiraciones[key] = options.AbsoluteExpirationRelativeToNow.HasValue
                ? DateTimeOffset.UtcNow.Add(
                    options.AbsoluteExpirationRelativeToNow.Value)
                : options.AbsoluteExpiration;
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

        public Task RefreshAsync(
            string key,
            CancellationToken token = default) =>
            Task.CompletedTask;

        public void Remove(string key)
        {
            _valores.Remove(key);
            _expiraciones.Remove(key);
        }

        public Task RemoveAsync(
            string key,
            CancellationToken token = default)
        {
            Remove(key);
            return Task.CompletedTask;
        }
    }

    private sealed class CapturaLogger : ILogger
    {
        public List<(LogLevel Nivel, Exception? Excepcion, string Mensaje)> Entradas { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
            => Entradas.Add((logLevel, exception, formatter(state, exception)));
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
    [Fact]
    public async Task GetOrCreateAsync_CuandoRedisFallaAlLeer_EjecutaLaFabrica()
    {
        // Arrange
        var cache = new FakeDistributedCache
        {
            FallarAlLeer = true
        };

        var ejecuciones = 0;

        Task<DatoCache> Fabrica()
        {
            ejecuciones++;
            return Task.FromResult(new DatoCache("PostgreSQL", 10));
        }

        // Act
        var resultado = await cache.GetOrCreateAsync(
            "dato",
            Fabrica,
            TimeSpan.FromMinutes(5));

        // Assert
        Assert.Equal(new DatoCache("PostgreSQL", 10), resultado);
        Assert.Equal(1, ejecuciones);
        Assert.Equal(0, cache.Escrituras);
    }

    [Fact]
    public async Task GetOrCreateAsync_CuandoRedisFallaAlEscribir_DevuelveElResultado()
    {
        // Arrange
        var cache = new FakeDistributedCache
        {
            FallarAlEscribir = true
        };

        var ejecuciones = 0;

        Task<DatoCache> Fabrica()
        {
            ejecuciones++;
            return Task.FromResult(new DatoCache("PostgreSQL", 20));
        }

        // Act
        var resultado = await cache.GetOrCreateAsync(
            "dato",
            Fabrica,
            TimeSpan.FromMinutes(5));

        // Assert
        Assert.Equal(new DatoCache("PostgreSQL", 20), resultado);
        Assert.Equal(1, ejecuciones);
        Assert.Equal(1, cache.Escrituras);
    }

    [Fact]
    public async Task GetOrCreateAsync_CuandoFallaConExcepcionNoRedis_UsaFabricaYLoguea()
    {
        // Arrange
        var cache = new FakeDistributedCache
        {
            FallarAlLeer = true,
            ExcepcionLectura = new InvalidOperationException("conexion rota")
        };
        var logger = new CapturaLogger();
        var ejecuciones = 0;

        // Act
        var resultado = await cache.GetOrCreateAsync(
            "dato",
            () => { ejecuciones++; return Task.FromResult(new DatoCache("BD", 7)); },
            TimeSpan.FromMinutes(5),
            logger);

        // Assert
        Assert.Equal(new DatoCache("BD", 7), resultado);
        Assert.Equal(1, ejecuciones);
        var entrada = Assert.Single(logger.Entradas);
        Assert.Equal(LogLevel.Warning, entrada.Nivel);
        Assert.Contains("dato", entrada.Mensaje);
    }

    [Fact]
    public async Task GetOrCreateAsync_CuandoSeCancela_PropagaOperacionCancelada()
    {
        // Arrange
        var cache = new FakeDistributedCache
        {
            FallarAlLeer = true,
            ExcepcionLectura = new OperationCanceledException("cancelado")
        };

        // Act / Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            cache.GetOrCreateAsync(
                "dato",
                () => Task.FromResult(new DatoCache("BD", 1)),
                TimeSpan.FromMinutes(5)));
    }

    [Fact]
    public async Task GetOrCreateAsync_CuandoLaEntradaExpira_EjecutaNuevamenteLaFabrica()
    {
        // Arrange
        var cache = new FakeDistributedCache();
        var ejecuciones = 0;

        Task<DatoCache> Fabrica()
        {
            ejecuciones++;

            return Task.FromResult(
                new DatoCache("Consulta " + ejecuciones, ejecuciones));
        }

        // Act
        var primero = await cache.GetOrCreateAsync(
            "dato",
            Fabrica,
            TimeSpan.FromMilliseconds(100));

        await Task.Delay(200);

        var segundo = await cache.GetOrCreateAsync(
            "dato",
            Fabrica,
            TimeSpan.FromMinutes(1));

        // Assert
        Assert.Equal(1, primero.Valor);
        Assert.Equal(2, segundo.Valor);
        Assert.Equal(2, ejecuciones);
        Assert.Equal(2, cache.Escrituras);
    }
}
