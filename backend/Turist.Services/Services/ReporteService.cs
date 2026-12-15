using Microsoft.Extensions.Caching.Distributed;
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
/// Cada reporte se declara en una línea: clave de caché, consulta al
/// repositorio y mapeador. Agregar un reporte nuevo no toca la lógica de
/// caché ni la de mapeo existente.
/// </remarks>
public class ReporteService : ReporteServiceBase, IReporteService
{
    /// <summary>Inicializa una nueva instancia de <see cref="ReporteService"/>.</summary>
    /// <param name="repository">Repositorio de consultas de reportes.</param>
    /// <param name="cache">Caché distribuida donde se almacenan los resultados.</param>
    public ReporteService(IReporteRepository repository, IDistributedCache cache)
        : base(repository, cache)
    {
    }

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteItinerariosAutomaticosPorPaqueteDto>>
        GetItinerariosAutomaticosPorPaqueteAsync(int paqueteId) =>
        ObtenerReporteAsync(
            $"auto:{paqueteId}",
            () => Repository.GetAutomaticosByPaqueteIdAsync(paqueteId),
            ReporteMapper.ToItinerariosAutomaticos);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteActividadesUsadasDto>> GetActividadesMasUsadasAsync() =>
        ObtenerReporteAsync(
            "actividades-mas-usadas",
            Repository.GetActividadesMasUsadasAsync,
            ReporteMapper.ToActividadesUsadas);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteItinerariosPorRevisorDto>> GetItinerariosValidadosPorJefeAsync(int jefeId) =>
        ObtenerReporteAsync(
            $"validados:{jefeId}",
            () => Repository.GetItinerariosValidadosByJefeIdAsync(jefeId),
            ReporteMapper.ToItinerariosValidados);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteItinerariosPorRevisorDto>> GetItinerariosValidadosPorJefeUserNameAsync(string userName) =>
    ObtenerReporteAsync(
        $"validados-usuario:{userName.Trim().ToLowerInvariant()}",
        () => Repository.GetItinerariosValidadosByJefeUserNameAsync(userName),
        ReporteMapper.ToItinerariosValidados);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteSatisfaccionEsfuerzoDto>> GetSatisfaccionPorEsfuerzoAsync() =>
        ObtenerReporteAsync(
            "satisfaccion-esfuerzo",
            Repository.GetSatisfaccionPorEsfuerzoAsync,
            ReporteMapper.ToSatisfaccionEsfuerzo);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteComparacionPaquetesDto>> GetComparacionPaquetesAsync() =>
        ObtenerReporteAsync(
            "comparacion-paquetes",
            Repository.GetComparacionPaquetesAsync,
            ReporteMapper.ToComparacionPaquetes);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteCorrelacionEsfuerzoValoracionDto>>
        GetCorrelacionEsfuerzoValoracionAsync() =>
        ObtenerReporteAsync(
            "correlacion-esfuerzo-valoracion",
            Repository.GetCorrelacionEsfuerzoValoracionAsync,
            ReporteMapper.ToCorrelacionEsfuerzoValoracion);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteActividadAbandonoDto>> GetTop10ActividadesAbandonoAsync() =>
        ObtenerReporteAsync(
            "top-10-actividades-abandono",
            Repository.GetTop10ActividadesAbandonoAsync,
            ReporteMapper.ToActividadAbandono);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteComparacionModificacionDto>>
        GetComparacionModificacionesGrupoAsync() =>
        ObtenerReporteAsync(
            "comparacion-modificaciones-grupo",
            Repository.GetComparacionModificacionesGrupoAsync,
            ReporteMapper.ToComparacionModificacion);
}
