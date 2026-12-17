namespace Turist.Services.DTOs.Itinerario;

/// <summary>
/// Datos para cancelar una parada de un itinerario y buscar una alternativa.
/// </summary>
/// <param name="ItinerarioId">Identificador del itinerario afectado.</param>
/// <param name="ParadaCanceladaId">Identificador de la parada que se cancela.</param>
/// <param name="MaxDistanciaKm">Distancia máxima de búsqueda en kilómetros.</param>
/// <param name="MaxAlternativas">Cantidad máxima de paradas alternativas a proponer.</param>
public record CancelarParadaItinerarioDto(
    int ItinerarioId,
    int ParadaCanceladaId,
    double MaxDistanciaKm = 15.0,
    int MaxAlternativas = 5
);
