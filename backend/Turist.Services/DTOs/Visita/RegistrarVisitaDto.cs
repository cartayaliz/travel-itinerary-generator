using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Visita;

/// <summary>
/// Datos para registrar la visita de un turista a una parada de un itinerario.
/// </summary>
/// <param name="ItinerarioID">Identificador del itinerario visitado.</param>
/// <param name="TuristaID">Identificador del turista que realiza la visita.</param>
/// <param name="ParadaID">Identificador de la parada visitada.</param>
/// <param name="Estado">Estado con el que se registra la visita.</param>
public record RegistrarVisitaDto(
    int ItinerarioID,
    int TuristaID,
    int ParadaID,
    EstadoVisita Estado
);
