namespace Turist.Services.DTOs.Valoracion;

/// <summary>
/// Datos enviados por un turista autenticado para valorar un itinerario o una visita.
/// </summary>
/// <param name="ItinerarioID">Itinerario valorado; mutuamente excluyente con <paramref name="VisitaID"/>.</param>
/// <param name="VisitaID">Visita valorada; mutuamente excluyente con <paramref name="ItinerarioID"/>.</param>
/// <param name="Puntuacion">Puntuación entera entre 1 y 5.</param>
/// <param name="Comentario">Comentario libre del turista.</param>
public record ValorarDto(
    int? ItinerarioID,
    int? VisitaID,
    int Puntuacion,
    string Comentario
);
