namespace Turist.Services.DTOs.Modificacion;

/// <summary>
/// Datos enviados por un turista para solicitar un cambio en un itinerario.
/// </summary>
/// <param name="ItinerarioID">Identificador del itinerario que se desea modificar.</param>
/// <param name="Motivo">Detalle de la modificación solicitada.</param>
/// <param name="GuiaID">Identificador del guía de apoyo que solicita; puede ser nulo.</param>
public record SolicitarModificacionDto(
    int ItinerarioID,
    string Motivo, // El resultado o detalle de lo que pide
    int? GuiaID    // Opcional: el guía de apoyo que solicita
);
