namespace Turist.Services.DTOs.Valoracion;

/// <summary>
/// Datos necesarios para crear una valoración.
/// </summary>
/// <param name="Comentario">Comentario libre del turista.</param>
/// <param name="Fecha">Fecha y hora en que se realizó la valoración.</param>
/// <param name="Puntuacion">Puntuación entera entre 1 y 5.</param>
/// <param name="TuristaID">Identificador del turista que valora.</param>
/// <param name="ItinerarioID">Itinerario valorado; mutuamente excluyente con <paramref name="VisitaID"/>.</param>
/// <param name="VisitaID">Visita valorada; mutuamente excluyente con <paramref name="ItinerarioID"/>.</param>
public record ValoracionCreateDto(
    string Comentario,
    DateTime Fecha,
    int Puntuacion,
    int TuristaID,
    int? ItinerarioID, // Opcional (Arco exclusivo)
    int? VisitaID      // Opcional (Arco exclusivo)
);
