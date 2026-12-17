using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Turist.Domain.Interfaces.Repositories;
using Turist.Services.DTOs.Reporte;
using Turist.Services.Interfaces;
using Turist.Services.Mappers;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IReporteService"/>: sirve los reportes RC-1 a RC-6
/// sobre <see cref="ReporteServiceBase"/> (caché + mapeo en plantilla), delegando
/// la conversión a DTO en <see cref="ReporteMapper"/>.
/// </summary>
/// <remarks>
/// Cada reporte se declara indicando su clave de caché, consulta al
/// repositorio, mapeador y tiempo de vida configurado.
/// Agregar un reporte nuevo no requiere modificar la lógica de caché ni
/// la de mapeo existente.
/// </remarks>
public class ReporteService : ReporteServiceBase, IReporteService
{
    /// <summary>Configuración de los tiempos de vida de cada reporte.</summary>
    private readonly ReporteCacheOptions _cacheOptions;

    /// <summary>Inicializa una nueva instancia de <see cref="ReporteService"/>.</summary>
    /// <param name="repository">Repositorio de consultas de reportes.</param>
    /// <param name="cache">Caché distribuida donde se almacenan los resultados.</param>
    /// <param name="cacheOptions">Configuración de los TTL de los reportes.</param>
    /// <param name="logger">Registro de incidencias de caché.</param>
    public ReporteService(
        IReporteRepository repository,
        IDistributedCache cache,
        IOptions<ReporteCacheOptions> cacheOptions,
        ILogger<ReporteService>? logger = null)
        : base(repository, cache, logger, cacheOptions)
    {
        _cacheOptions = cacheOptions.Value;
    }

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteItinerariosAutomaticosPorPaqueteDto>>
        GetItinerariosAutomaticosPorPaqueteAsync(int paqueteId) =>
        ObtenerReporteAsync(
            $"auto:{paqueteId}",
            () => Repository.GetAutomaticosByPaqueteIdAsync(paqueteId),
            ReporteMapper.ToItinerariosAutomaticos,
            _cacheOptions.RF01);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteActividadesUsadasDto>>
        GetActividadesMasUsadasAsync() =>
        ObtenerReporteAsync(
            "actividades-mas-usadas",
            Repository.GetActividadesMasUsadasAsync,
            ReporteMapper.ToActividadesUsadas,
            _cacheOptions.RF02);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteItinerariosPorRevisorDto>>
        GetItinerariosValidadosPorJefeAsync(int jefeId) =>
        ObtenerReporteAsync(
            $"validados:{jefeId}",
            () => Repository.GetItinerariosValidadosByJefeIdAsync(jefeId),
            ReporteMapper.ToItinerariosValidados,
            _cacheOptions.RF03);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteItinerariosPorRevisorDto>>
        GetItinerariosValidadosPorJefeUserNameAsync(string userName) =>
        ObtenerReporteAsync(
            $"validados-usuario:{userName.Trim().ToLowerInvariant()}",
            () => Repository.GetItinerariosValidadosByJefeUserNameAsync(userName),
            ReporteMapper.ToItinerariosValidados,
            _cacheOptions.RF03);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteSatisfaccionEsfuerzoDto>>
        GetSatisfaccionPorEsfuerzoAsync() =>
        ObtenerReporteAsync(
            "satisfaccion-esfuerzo",
            Repository.GetSatisfaccionPorEsfuerzoAsync,
            ReporteMapper.ToSatisfaccionEsfuerzo,
            _cacheOptions.RF04);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteComparacionPaquetesDto>>
        GetComparacionPaquetesAsync() =>
        ObtenerReporteAsync(
            "comparacion-paquetes",
            Repository.GetComparacionPaquetesAsync,
            ReporteMapper.ToComparacionPaquetes,
            _cacheOptions.RF05);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteCorrelacionEsfuerzoValoracionDto>>
        GetCorrelacionEsfuerzoValoracionAsync() =>
        ObtenerReporteAsync(
            "correlacion-esfuerzo-valoracion",
            Repository.GetCorrelacionEsfuerzoValoracionAsync,
            ReporteMapper.ToCorrelacionEsfuerzoValoracion,
            _cacheOptions.RF06);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteActividadAbandonoDto>>
        GetTop10ActividadesAbandonoAsync() =>
        ObtenerReporteAsync(
            "top-10-actividades-abandono",
            Repository.GetTop10ActividadesAbandonoAsync,
            ReporteMapper.ToActividadAbandono,
            _cacheOptions.RF07);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteComparacionModificacionDto>>
        GetComparacionModificacionesGrupoAsync() =>
        ObtenerReporteAsync(
            "comparacion-modificaciones-grupo",
            Repository.GetComparacionModificacionesGrupoAsync,
            ReporteMapper.ToComparacionModificacion,
            _cacheOptions.ComparacionModificacionesGrupo);
}
