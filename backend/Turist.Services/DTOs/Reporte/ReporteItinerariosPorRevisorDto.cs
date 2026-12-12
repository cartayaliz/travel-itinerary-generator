namespace Turist.Services.DTOs.Reporte;

/// <summary>
/// Fila del reporte de itinerarios validados por un jefe de operaciones.
/// </summary>
/// <param name="ItinerarioID">Identificador del itinerario.</param>
/// <param name="NombreItinerario">Nombre del itinerario.</param>
/// <param name="FechaCreacion">Fecha en que se creó el itinerario.</param>
/// <param name="FechaValidacion">Fecha en que se realizó la validación.</param>
/// <param name="Observaciones">Observaciones registradas durante la validación.</param>
/// <param name="EstadoValidacion">Resultado de la validación.</param>
public record ReporteItinerariosPorRevisorDto(
    int ItinerarioID,
    string NombreItinerario,
    DateTime FechaCreacion,
    DateTime FechaValidacion,
    string Observaciones,
    string EstadoValidacion
);
