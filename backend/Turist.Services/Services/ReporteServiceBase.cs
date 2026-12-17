using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Turist.Domain.Interfaces.Repositories;

namespace Turist.Services.Services;

/// <summary>
/// Base de los servicios de reportes (patrón Template Method): encapsula una
/// sola vez el flujo de caché compartido —buscar en caché, ejecutar la
/// consulta solo si hace falta, mapear a DTO y guardar— para que cada reporte
/// se declare como una línea parametrizada por su clave, su consulta,
/// su mapeador y su tiempo de vida.
/// </summary>
/// <remarks>
/// Añadir un reporte nuevo no requiere repetir la lógica de caché: basta con
/// llamar a <see cref="ObtenerReporteAsync{TEnt, TDto}"/> desde el servicio
/// concreto, indicando el TTL correspondiente. Si la caché está deshabilitada,
/// se consulta la base de datos directamente.
/// </remarks>
public abstract class ReporteServiceBase
{
    /// <summary>Inicializa la base con las dependencias compartidas.</summary>
    /// <param name="repository">Repositorio de consultas de reportes.</param>
    /// <param name="cache">Caché distribuida donde se almacenan los resultados.</param>
    /// <param name="logger">Registro de incidencias de caché; opcional para no forzarlo en las pruebas.</param>
    /// <param name="options">Configuración de caché; opcional para conservar los valores por defecto.</param>
    protected ReporteServiceBase(
        IReporteRepository repository,
        IDistributedCache cache,
        ILogger? logger = null,
        IOptions<ReporteCacheOptions>? options = null)
    {
        Repository = repository;
        Cache = cache;
        Logger = logger;
        OpcionesCache = options?.Value ?? new ReporteCacheOptions();
    }

    /// <summary>Repositorio de consultas de reportes.</summary>
    protected IReporteRepository Repository { get; }

    /// <summary>Caché distribuida compartida por todos los reportes.</summary>
    protected IDistributedCache Cache { get; }

    /// <summary>Registro de incidencias de caché (puede ser <c>null</c> en pruebas).</summary>
    protected ILogger? Logger { get; }

    /// <summary>Configuración de caché efectiva.</summary>
    protected ReporteCacheOptions OpcionesCache { get; }

    /// <summary>
    /// Obtiene un reporte con caché: devuelve el valor guardado si existe;
    /// si no, ejecuta <paramref name="consulta"/>, mapea cada fila con
    /// <paramref name="mapear"/>, guarda el resultado durante el TTL indicado
    /// y lo devuelve. Si la caché está deshabilitada, consulta la base de datos.
    /// </summary>
    /// <typeparam name="TEnt">Tipo de fila devuelta por el repositorio.</typeparam>
    /// <typeparam name="TDto">Tipo del DTO de respuesta del reporte.</typeparam>
    /// <param name="clave">Sufijo de la clave de caché (prefijo <c>reportes:</c>).</param>
    /// <param name="consulta">Consulta al repositorio a ejecutar en cache miss.</param>
    /// <param name="mapear">Conversor de fila de dominio a DTO.</param>
    /// <param name="ttlMinutos">Tiempo de vida de la entrada de caché en minutos.</param>
    /// <returns>Las filas del reporte.</returns>
    protected async Task<IEnumerable<TDto>> ObtenerReporteAsync<TEnt, TDto>(
        string clave,
        Func<Task<IEnumerable<TEnt>>> consulta,
        Func<TEnt, TDto> mapear,
        int ttlMinutos)
    {
        if (!OpcionesCache.Enabled)
            return (await consulta()).Select(mapear).ToList();

        var ttl = TimeSpan.FromMinutes(Math.Max(1, ttlMinutos));

        return await Cache.GetOrCreateAsync(
            $"reportes:{clave}",
            async () => (await consulta()).Select(mapear).ToList(),
            ttl,
            Logger);
    }

    /// <summary>
    /// Invalida una entrada específica de la caché de reportes.
    /// </summary>
    /// <param name="clave">Sufijo de la clave de caché que se desea eliminar.</param>
    protected Task InvalidarReporteAsync(string clave)
    {
        return Cache.RemoveAsync($"reportes:{clave}");
    }
}
