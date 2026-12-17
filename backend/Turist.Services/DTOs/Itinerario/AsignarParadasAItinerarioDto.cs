namespace Turist.Services.DTOs.Itinerario;

/// <summary>
/// Representa una parada con su número de orden dentro de un itinerario.
/// </summary>
/// <param name="ParadaID">Identificador de la parada.</param>
/// <param name="Orden">Posición de la parada dentro del itinerario, comenzando en 1.</param>
public record AsignarParadaAItinerarioDto(
    int ParadaID,
    int Orden
);
