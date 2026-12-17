using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace Turist.Services.Services;

/// <summary>
/// Utilidades para almacenar en caché distribuida valores serializados en JSON.
/// </summary>
public static class CacheHelper
{
    /// <summary>
    /// Obtiene un valor de la caché o lo calcula con <paramref name="factory"/> y lo guarda.
    /// Si la caché falla, registra la incidencia y continúa con la consulta a la fuente.
    /// </summary>
    /// <typeparam name="T">Tipo del valor almacenado.</typeparam>
    /// <param name="cache">Caché distribuida donde se busca y guarda el valor.</param>
    /// <param name="key">Clave de la entrada de caché.</param>
    /// <param name="factory">Función que calcula el valor cuando no está en caché.</param>
    /// <param name="ttl">Tiempo de vida de la entrada cuando se guarda.</param>
    /// <param name="logger">Logger opcional para registrar fallos de caché.</param>
    /// <returns>El valor recuperado o calculado.</returns>
    public static async Task<T> GetOrCreateAsync<T>(
        this IDistributedCache cache,
        string key,
        Func<Task<T>> factory,
        TimeSpan ttl,
        ILogger? logger = null)
    {
        try
        {
            var json = await cache.GetStringAsync(key);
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
                    // Entrada inválida: se recalcula desde la fuente.
                }
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger?.LogWarning(ex, "Fallo al leer la caché para {CacheKey}. Se consulta la fuente.", key);
            return await factory();
        }

        var resultado = await factory();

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
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger?.LogWarning(ex, "Fallo al escribir la caché para {CacheKey}. Se devuelve el resultado calculado.", key);
        }

        return resultado;
    }
}
