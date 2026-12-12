using Microsoft.Extensions.Caching.Distributed;
using Turist.Domain.Interfaces.Repositories;
using Turist.Services.DTOs.Reporte;
using Turist.Services.Interfaces;
using Turist.Services.Mappers;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IReporteService"/>: sirve los reportes RC-1 a RC-6
/// con caché distribuida, delegando la conversión a DTO en <see cref="ReporteMapper"/>.
/// </summary>
public class ReporteService : IReporteService
{
    private static readonly TimeSpan TiempoDeVida = TimeSpan.FromMinutes(10);

    private readonly IReporteRepository _repository;
    private readonly IDistributedCache _cache;

    /// <summary>Inicializa una nueva instancia de <see cref="ReporteService"/>.</summary>
    /// <param name="repository">Repositorio de consultas de reportes.</param>
    /// <param name="cache">Caché distribuida donde se almacenan los resultados.</param>
    public ReporteService(IReporteRepository repository, IDistributedCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ReporteItinerariosAutomaticosPorPaqueteDto>> GetItinerariosAutomaticosPorPaqueteAsync(int paqueteId)
    {
        var resultado = await _cache.GetOrCreateAsync(
            $"reportes:auto:{paqueteId}",
            async () => (await _repository.GetAutomaticosByPaqueteIdAsync(paqueteId))
                .Select(ReporteMapper.ToItinerariosAutomaticos)
                .ToList(),
            TiempoDeVida);

        return resultado;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ReporteActividadesUsadasDto>> GetActividadesMasUsadasAsync()
    {
        var resultado = await _cache.GetOrCreateAsync(
            "reportes:actividades-mas-usadas",
            async () => (await _repository.GetActividadesMasUsadasAsync())
                .Select(ReporteMapper.ToActividadesUsadas)
                .ToList(),
            TiempoDeVida);

        return resultado;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ReporteItinerariosPorRevisorDto>> GetItinerariosValidadosPorJefeAsync(int jefeId)
    {
        var resultado = await _cache.GetOrCreateAsync(
            $"reportes:validados:{jefeId}",
            async () => (await _repository.GetItinerariosValidadosByJefeIdAsync(jefeId))
                .Select(ReporteMapper.ToItinerariosValidados)
                .ToList(),
            TiempoDeVida);

        return resultado;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ReporteSatisfaccionEsfuerzoDto>> GetSatisfaccionPorEsfuerzoAsync()
    {
        var resultado = await _cache.GetOrCreateAsync(
            "reportes:satisfaccion-esfuerzo",
            async () => (await _repository.GetSatisfaccionPorEsfuerzoAsync())
                .Select(ReporteMapper.ToSatisfaccionEsfuerzo)
                .ToList(),
            TiempoDeVida);

        return resultado;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ReporteComparacionPaquetesDto>> GetComparacionPaquetesAsync()
    {
        var resultado = await _cache.GetOrCreateAsync(
            "reportes:comparacion-paquetes",
            async () => (await _repository.GetComparacionPaquetesAsync())
                .Select(ReporteMapper.ToComparacionPaquetes)
                .ToList(),
            TiempoDeVida);

        return resultado;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ReporteCorrelacionEsfuerzoValoracionDto>> GetCorrelacionEsfuerzoValoracionAsync()
    {
        var resultado = await _cache.GetOrCreateAsync(
            "reportes:correlacion-esfuerzo-valoracion",
            async () => (await _repository.GetCorrelacionEsfuerzoValoracionAsync())
                .Select(ReporteMapper.ToCorrelacionEsfuerzoValoracion)
                .ToList(),
            TiempoDeVida);

        return resultado;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ReporteActividadAbandonoDto>> GetTop10ActividadesAbandonoAsync()
    {
        var resultado = await _cache.GetOrCreateAsync(
            "reportes:top-10-actividades-abandono",
            async () => (await _repository.GetTop10ActividadesAbandonoAsync())
                .Select(ReporteMapper.ToActividadAbandono)
                .ToList(),
            TiempoDeVida);

        return resultado;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ReporteComparacionModificacionDto>> GetComparacionModificacionesGrupoAsync()
    {
        var resultado = await _cache.GetOrCreateAsync(
            "reportes:comparacion-modificaciones-grupo",
            async () => (await _repository.GetComparacionModificacionesGrupoAsync())
                .Select(ReporteMapper.ToComparacionModificacion)
                .ToList(),
            TiempoDeVida);

        return resultado;
    }
}
