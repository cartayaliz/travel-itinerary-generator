namespace Turist.Services.DTOs.Valoracion;

/// <summary>
/// Representación de una valoración devuelta por la API.
/// </summary>
/// <param name="ValoracionID">Identificador único de la valoración.</param>
/// <param name="Comentario">Comentario libre del turista.</param>
/// <param name="Fecha">Fecha y hora en que se realizó la valoración.</param>
/// <param name="Puntuacion">Puntuación entera entre 1 y 5.</param>
/// <param name="TuristaID">Identificador del turista que valoró.</param>
/// <param name="ItinerarioID">Itinerario valorado, si la valoración es de un itinerario.</param>
/// <param name="VisitaID">Visita valorada, si la valoración es de una visita.</param>
public record ValoracionResponseDto(
    int ValoracionID,
    string Comentario,
    DateTime Fecha,
    int Puntuacion,
    int TuristaID,
    int? ItinerarioID,
    int? VisitaID
);
