namespace Turist.Services.DTOs.Itinerario;

/// <summary>
/// Resultado de reemplazar una parada cancelada por una alternativa.
/// </summary>
/// <param name="ParadaCanceladaId">Identificador de la parada que se retiró.</param>
/// <param name="NuevaParadaId">Identificador de la parada que ocupa su lugar.</param>
/// <param name="Itinerario">Estado actualizado del itinerario.</param>
public record CancelarParadaRespuestaDto(
    int ParadaCanceladaId,
    int NuevaParadaId,
    ItinerarioResponseDto Itinerario
);
