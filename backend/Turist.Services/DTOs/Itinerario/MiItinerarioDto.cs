using Turist.Services.DTOs.Parada;

namespace Turist.Services.DTOs.Itinerario;

/// <summary>
/// Una parada dentro del itinerario, con su posición y sus datos.
/// </summary>
/// <param name="Orden">Posición de la parada dentro del itinerario, comenzando en 1.</param>
/// <param name="Parada">Datos completos de la parada.</param>
public record ParadaEnItinerarioDto(
    int Orden,
    ParadaResponseDto Parada
);

/// <summary>
/// Itinerario asignado a un turista, con sus paradas ordenadas.
/// </summary>
/// <param name="ItinerarioID">Identificador único del itinerario.</param>
/// <param name="Nombre">Nombre descriptivo del itinerario.</param>
/// <param name="FechaCreacion">Fecha en que se creó el itinerario.</param>
/// <param name="GuiaID">Identificador del guía responsable.</param>
/// <param name="Paradas">Paradas del itinerario en orden de recorrido.</param>
/// <param name="GuiaNombre">Nombre del guía que creó el itinerario, si se conoce.</param>
public record MiItinerarioDto(
    int ItinerarioID,
    string Nombre,
    DateTime FechaCreacion,
    int GuiaID,
    List<ParadaEnItinerarioDto> Paradas,
    string? GuiaNombre = null
);
