using Turist.Services.DTOs.Reporte;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de generación de reportes del sistema.
/// Los resultados se almacenan en caché durante 10 minutos.
/// </summary>
public interface IReporteService
{
    /// <summary>
    /// Obtiene los itinerarios generados automáticamente para un paquete.
    /// </summary>
    /// <param name="paqueteId">Identificador del paquete.</param>
    /// <returns>Itinerarios automáticos del paquete.</returns>
    Task<IEnumerable<ReporteItinerariosAutomaticosPorPaqueteDto>> GetItinerariosAutomaticosPorPaqueteAsync(int paqueteId);

    /// <summary>
    /// Obtiene las actividades más utilizadas en los itinerarios.
    /// </summary>
    /// <returns>Actividades ordenadas por cantidad de usos.</returns>
    Task<IEnumerable<ReporteActividadesUsadasDto>> GetActividadesMasUsadasAsync();

    /// <summary>
    /// Obtiene los itinerarios validados por un jefe de operaciones.
    /// </summary>
    /// <param name="jefeId">Identificador del jefe.</param>
    /// <returns>Itinerarios validados por el jefe.</returns>
    Task<IEnumerable<ReporteItinerariosPorRevisorDto>> GetItinerariosValidadosPorJefeAsync(int jefeId);

    /// <summary>
    /// Obtiene los itinerarios validados por el nombre de usuario del jefe de operaciones.
    /// </summary>
    /// <param name="userName">Nombre de usuario único del jefe.</param>
    /// <returns>Itinerarios validados por el jefe.</returns>
    Task<IEnumerable<ReporteItinerariosPorRevisorDto>> GetItinerariosValidadosPorJefeUserNameAsync(string userName);

    /// <summary>
    /// Obtiene la satisfacción promedio agrupada por nivel de esfuerzo.
    /// </summary>
    /// <returns>Satisfacción por nivel de esfuerzo.</returns>
    Task<IEnumerable<ReporteSatisfaccionEsfuerzoDto>> GetSatisfaccionPorEsfuerzoAsync();

    /// <summary>
    /// Compara los paquetes turísticos por itinerarios, paradas y distribución.
    /// </summary>
    /// <returns>Comparación entre paquetes.</returns>
    Task<IEnumerable<ReporteComparacionPaquetesDto>> GetComparacionPaquetesAsync();

    /// <summary>
    /// Obtiene la correlación entre esfuerzo y valoración promedio.
    /// </summary>
    /// <returns>Correlación esfuerzo–valoración.</returns>
    Task<IEnumerable<ReporteCorrelacionEsfuerzoValoracionDto>> GetCorrelacionEsfuerzoValoracionAsync();

    /// <summary>
    /// Obtiene las 10 actividades con mayor tasa de abandono.
    /// </summary>
    /// <returns>Top 10 de actividades por abandono.</returns>
    Task<IEnumerable<ReporteActividadAbandonoDto>> GetTop10ActividadesAbandonoAsync();

    /// <summary>
    /// Compara las modificaciones por turista con el promedio de su grupo.
    /// </summary>
    /// <returns>Comparación de modificaciones por turista.</returns>
    Task<IEnumerable<ReporteComparacionModificacionDto>> GetComparacionModificacionesGrupoAsync();
}
