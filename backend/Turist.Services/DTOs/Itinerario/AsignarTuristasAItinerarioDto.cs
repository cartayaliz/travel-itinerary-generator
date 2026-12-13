namespace Turist.Services.DTOs.Itinerario;

/// <summary>
/// Asignación de un turista a un itinerario con su fecha de incorporación.
/// </summary>
/// <param name="TuristaID">Identificador del turista.</param>
/// <param name="FechaAsignacion">Fecha y hora en que el turista se incorpora al itinerario.</param>
public record AsignarTuristaAItinerarioDto(
    int TuristaID,
    DateTime FechaAsignacion
);
