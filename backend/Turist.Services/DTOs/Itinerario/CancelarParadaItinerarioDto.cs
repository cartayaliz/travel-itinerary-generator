namespace Turist.Services.DTOs.Itinerario;

public record CancelarParadaItinerarioDto(
    int ItinerarioId,
    int ParadaCanceladaId,
    double MaxDistanciaKm = 15.0,
    int MaxAlternativas = 5
);