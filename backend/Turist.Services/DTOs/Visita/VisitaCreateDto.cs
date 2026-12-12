using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Visita;

/// <summary>
/// Datos necesarios para crear una visita.
/// </summary>
/// <param name="Fecha">Fecha y hora en que se realiza la visita.</param>
/// <param name="Estado">Estado de la visita.</param>
/// <param name="ItinerarioID">Identificador del itinerario visitado.</param>
/// <param name="TuristaID">Identificador del turista que realiza la visita.</param>
/// <param name="ParadaID">Identificador de la parada visitada.</param>
public record VisitaCreateDto(
    DateTime Fecha,
    EstadoVisita Estado,
    int ItinerarioID,
    int TuristaID,
    int ParadaID
);
