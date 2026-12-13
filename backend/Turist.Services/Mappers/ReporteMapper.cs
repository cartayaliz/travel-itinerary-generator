using Turist.Domain.Reportes;
using Turist.Services.DTOs.Reporte;

namespace Turist.Services.Mappers;

/// <summary>
/// Convierte los modelos de reporte del dominio en los DTO que expone la API.
/// </summary>
public static class ReporteMapper
{
    /// <summary>Convierte un itinerario automático de un paquete en su DTO de reporte.</summary>
    /// <param name="m">Modelo de dominio a convertir.</param>
    /// <returns>DTO con los datos del itinerario y sus proporciones.</returns>
    public static ReporteItinerariosAutomaticosPorPaqueteDto ToItinerariosAutomaticos(ReporteItinerario m) =>
        new(m.ItinerarioID,
            m.Nombre,
            m.FechaCreacion,
            m.NombreCreador,
            m.CantidadActividades,
            m.ProporcionVisitas,
            m.ProporcionExcursiones,
            m.ProporcionTalleres,
            m.CoberturaCategorias);

    /// <summary>Convierte una actividad más usada en su DTO de reporte.</summary>
    /// <param name="m">Modelo de dominio a convertir.</param>
    /// <returns>DTO con nombre, categoría, esfuerzo y cantidad de usos.</returns>
    public static ReporteActividadesUsadasDto ToActividadesUsadas(ReporteActividad m) =>
        new(m.Nombre, m.Categoria, m.Esfuerzo, m.Cantidad);

    /// <summary>Convierte un itinerario validado por un revisor en su DTO de reporte.</summary>
    /// <param name="m">Modelo de dominio a convertir.</param>
    /// <returns>DTO con fechas de creación y validación, observaciones y estado.</returns>
    public static ReporteItinerariosPorRevisorDto ToItinerariosValidados(ReporteItinerarioRevisor m) =>
        new(m.ItinerarioID,
            m.NombreItinerario,
            m.FechaCreacion,
            m.FechaValidacion,
            m.Observaciones,
            m.EstadoValidacion);

    /// <summary>Convierte la satisfacción por nivel de esfuerzo en su DTO de reporte.</summary>
    /// <param name="m">Modelo de dominio a convertir.</param>
    /// <returns>DTO con actividad, esfuerzo, promedio y total de valoraciones.</returns>
    public static ReporteSatisfaccionEsfuerzoDto ToSatisfaccionEsfuerzo(ReporteSatisfaccion m) =>
        new(m.NombreActividad, m.Esfuerzo, m.Promedio, m.Total);

    /// <summary>Convierte la comparación entre paquetes en su DTO de reporte.</summary>
    /// <param name="m">Modelo de dominio a convertir.</param>
    /// <returns>DTO con totales y distribuciones por categoría y esfuerzo.</returns>
    public static ReporteComparacionPaquetesDto ToComparacionPaquetes(ReporteComparacionInterPaquete m) =>
        new(m.Paquete,
            m.TotalItinerarios,
            m.TotalParadas,
            m.DistribucionCategorias,
            m.DistribucionEsfuerzo);

    /// <summary>Convierte la correlación esfuerzo–valoración en su DTO de reporte.</summary>
    /// <param name="m">Modelo de dominio a convertir.</param>
    /// <returns>DTO con paquete, nivel de esfuerzo, promedio redondeado y total.</returns>
    public static ReporteCorrelacionEsfuerzoValoracionDto ToCorrelacionEsfuerzoValoracion(
        ReporteCorrelacionEsfuerzoValoracion m) =>
        new(m.NombrePaquete,
            m.NivelEsfuerzo,
            Math.Round(m.PromedioValoracion, 2),
            m.TotalValoraciones);

    /// <summary>Convierte una actividad con mayor tasa de abandono en su DTO de reporte.</summary>
    /// <param name="m">Modelo de dominio a convertir.</param>
    /// <returns>DTO con actividad, guía, paquete y tasas de abandono.</returns>
    public static ReporteActividadAbandonoDto ToActividadAbandono(ReporteActividadAbandono m) =>
        new(m.NombreActividad,
            m.NombreGuia,
            m.NombrePaquete,
            Math.Round(m.TasaAbandono, 2),
            m.TotalVisitas,
            m.VisitasAbandonadas);

    /// <summary>Convierte la comparación de modificaciones por turista en su DTO de reporte.</summary>
    /// <param name="m">Modelo de dominio a convertir.</param>
    /// <returns>DTO con turista, paquete y promedios comparados.</returns>
    public static ReporteComparacionModificacionDto ToComparacionModificacion(ReporteComparacionModificacion m) =>
        new(m.TuristaID,
            m.TuristaNombre,
            m.PaqueteNombre,
            m.PromedioTuristaModificado,
            m.PromedioGrupo);
}
