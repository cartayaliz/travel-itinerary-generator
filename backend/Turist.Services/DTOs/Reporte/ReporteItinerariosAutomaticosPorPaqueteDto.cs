using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Reporte;

/// <summary>
/// Fila del reporte de itinerarios generados automáticamente para un paquete.
/// </summary>
/// <param name="ItinerarioID">Identificador del itinerario.</param>
/// <param name="NombreItinerario">Nombre del itinerario.</param>
/// <param name="FechaCreacion">Fecha en que se creó el itinerario.</param>
/// <param name="NombreCreador">Nombre del usuario que lo creó.</param>
/// <param name="CantidadActividades">Cantidad total de actividades del itinerario.</param>
/// <param name="ProporcionVisitas">Cantidad de actividades de tipo visita.</param>
/// <param name="ProporcionExcursiones">Cantidad de actividades de tipo excursión.</param>
/// <param name="ProporcionTalleres">Cantidad de actividades de tipo taller.</param>
/// <param name="CoberturaCategorias">Cantidad de categorías distintas cubiertas.</param>
/// <param name="CantidadSolicitada">Cantidad de actividades solicitadas originalmente.</param>
/// <param name="NivelEsfuerzoMaximo">Nivel máximo de esfuerzo solicitado.</param>
/// <param name="TiposActividadPermitidos">Tipos de actividad permitidos originalmente.</param>
/// <param name="CoberturaCategoriasMinima">Cobertura mínima de categorías solicitada.</param>
/// <param name="HoraInicio">Hora de inicio solicitada.</param>
/// <param name="HorarioCierre">Hora de cierre solicitada.</param>
public record ReporteItinerariosAutomaticosPorPaqueteDto(
    int ItinerarioID,
    string NombreItinerario,
    DateTime FechaCreacion,
    string NombreCreador,
    int? CantidadActividades,
    int? ProporcionVisitas,
    int? ProporcionExcursiones,
    int? ProporcionTalleres,
    int? CoberturaCategorias,
    int? CantidadSolicitada,
    NivelEsfuerzo? NivelEsfuerzoMaximo,
    List<TipoActividad> TiposActividadPermitidos,
    int? CoberturaCategoriasMinima,
    TimeOnly? HoraInicio,
    TimeOnly? HorarioCierre
);
