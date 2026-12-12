using Turist.Domain.Reportes;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Consultas de solo lectura utilizadas por los reportes del sistema.
/// </summary>
public interface IReporteRepository
{
    /// <summary>
    /// Obtiene las actividades más utilizadas, con su categoría, esfuerzo y cantidad de usos.
    /// </summary>
    /// <returns>Actividades ordenadas por cantidad de usos.</returns>
    Task<IEnumerable<ReporteActividad>> GetActividadesMasUsadasAsync();

    /// <summary>
    /// Obtiene el promedio de valoración agrupado por nivel de esfuerzo.
    /// </summary>
    /// <returns>Satisfacción por nivel de esfuerzo.</returns>
    Task<IEnumerable<ReporteSatisfaccion>> GetSatisfaccionPorEsfuerzoAsync();

    /// <summary>
    /// Compara los paquetes turísticos por cantidad de itinerarios, paradas y distribución.
    /// </summary>
    /// <returns>Comparación entre paquetes.</returns>
    Task<IEnumerable<ReporteComparacionInterPaquete>> GetComparacionPaquetesAsync();

    /// <summary>
    /// Obtiene los itinerarios generados automáticamente para un paquete.
    /// </summary>
    /// <param name="paqueteId">Identificador del paquete.</param>
    /// <returns>Itinerarios automáticos del paquete.</returns>
    Task<IEnumerable<ReporteItinerario>> GetAutomaticosByPaqueteIdAsync(int paqueteId);

    /// <summary>
    /// Obtiene los itinerarios validados por un jefe de operaciones.
    /// </summary>
    /// <param name="jefeId">Identificador del jefe.</param>
    /// <returns>Itinerarios validados por el jefe.</returns>
    Task<IEnumerable<ReporteItinerarioRevisor>> GetItinerariosValidadosByJefeIdAsync(int jefeId);

    /// <summary>
    /// Obtiene la correlación entre el nivel de esfuerzo y la valoración promedio.
    /// </summary>
    /// <returns>Correlación esfuerzo–valoración por paquete.</returns>
    Task<IEnumerable<ReporteCorrelacionEsfuerzoValoracion>> GetCorrelacionEsfuerzoValoracionAsync();

    /// <summary>
    /// Obtiene las 10 actividades con mayor tasa de abandono.
    /// </summary>
    /// <returns>Top 10 de actividades por abandono.</returns>
    Task<IEnumerable<ReporteActividadAbandono>> GetTop10ActividadesAbandonoAsync();

    /// <summary>
    /// Compara las modificaciones solicitadas por cada turista con el promedio de su grupo.
    /// </summary>
    /// <returns>Comparación de modificaciones por turista.</returns>
    Task<IEnumerable<ReporteComparacionModificacion>> GetComparacionModificacionesGrupoAsync();
}
