using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Visita;

/// <summary>
/// Representación de una visita devuelta por la API.
/// </summary>
/// <param name="VisitaID">Identificador único de la visita.</param>
/// <param name="Fecha">Fecha y hora en que se realizó la visita.</param>
/// <param name="Estado">Estado de la visita.</param>
/// <param name="ItinerarioID">Identificador del itinerario visitado.</param>
/// <param name="TuristaUserName">Nombre de usuario del turista que realizó la visita.</param>
/// <param name="ParadaID">Identificador de la parada visitada.</param>
public record VisitaResponseDto(
    int VisitaID,
    DateTime Fecha,
    EstadoVisita Estado,
    int ItinerarioID,
    string TuristaUserName,
    int ParadaID
);
