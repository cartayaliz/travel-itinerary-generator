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
public record ReporteItinerariosAutomaticosPorPaqueteDto(
    int ItinerarioID,
    string NombreItinerario,
    DateTime FechaCreacion,
    string NombreCreador,
    int? CantidadActividades,
    int? ProporcionVisitas,
    int? ProporcionExcursiones,
    int? ProporcionTalleres,
    int? CoberturaCategorias
);
