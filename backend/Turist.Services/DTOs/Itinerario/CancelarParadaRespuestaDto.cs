namespace Turist.Services.DTOs.Itinerario;
public record CancelarParadaRespuestaDto(
    int ParadaCanceladaId,
    int NuevaParadaId,
    ItinerarioResponseDto Itinerario
);