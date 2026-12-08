using Turist.Services.DTOs.Parada;

namespace Turist.Services.DTOs.Itinerario;

// Una parada dentro del itinerario es su posición los datos de la parada q vienen del otro dto
public record ParadaEnItinerarioDto(
    int Orden,
    ParadaResponseDto Parada
);

// Itinerario del turista con sus paradas ordenadas
public record MiItinerarioDto(
    int ItinerarioID,
    string Nombre,
    DateTime FechaCreacion,
    int GuiaID,
    List<ParadaEnItinerarioDto> Paradas,
    string? GuiaNombre = null   // nombre del guía que creó el itinerario
);
