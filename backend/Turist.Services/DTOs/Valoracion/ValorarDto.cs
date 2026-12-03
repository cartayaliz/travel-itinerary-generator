namespace Turist.Services.DTOs.Valoracion;

public record ValorarDto(
    int? ItinerarioID,
    int? VisitaID,
    int Puntuacion,
    string Comentario
);