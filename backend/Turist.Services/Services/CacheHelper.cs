using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using System.Text.Json;

namespace Turist.Services.Services;

/// <summary>
/// Utilidades para almacenar en caché distribuida valores serializados en JSON.
/// </summary>
public static class CacheHelper
{
    /// <summary>
    /// Obtiene un valor de la caché o lo calcula con factory y lo guarda.
    /// Si Redis falla, ejecuta directamente la consulta.
    /// </summary>
    public static async Task<T> GetOrCreateAsync<T>(
        this IDistributedCache cache,
        string key,
        Func<Task<T>> factory,
        TimeSpan ttl)
    {
        string? json;

        // Intentar recuperar el valor desde Redis.
        try
        {
            json = await cache.GetStringAsync(key);
        }
        catch (RedisException)
        {
            return await factory();
        }

        if (json is not null)
        {
            try
            {
                var guardado = JsonSerializer.Deserialize<T>(json);

                if (guardado is not null)
                    return guardado;
            }
            catch (JsonException)
            {
                // Entrada inválida: se recalcula desde PostgreSQL.
            }
        }

        // Si no existe en caché, consultar PostgreSQL.
        var resultado = await factory();

        // Intentar guardar el resultado en Redis.
        try
        {
            await cache.SetStringAsync(
                key,
                JsonSerializer.Serialize(resultado),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = ttl
                });
        }
        catch (RedisException)
        {
            // Redis no está disponible, pero el resultado sigue siendo válido.
        }

        return resultado;
    }
}
