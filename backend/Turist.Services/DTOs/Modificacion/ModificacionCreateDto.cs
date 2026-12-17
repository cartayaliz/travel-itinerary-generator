using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Modificacion;

/// <summary>
/// Datos necesarios para crear una solicitud de modificación.
/// </summary>
/// <param name="FechaSolicitud">Fecha y hora en que se registró la solicitud.</param>
/// <param name="FechaRespuesta">Fecha y hora de la respuesta; nula mientras esté pendiente.</param>
/// <param name="Estado">Estado actual de la solicitud.</param>
/// <param name="Resultado">Detalle o resultado de la gestión; puede ser nulo.</param>
/// <param name="ItinerarioID">Identificador del itinerario afectado.</param>
/// <param name="TuristaID">Identificador del turista que solicita el cambio.</param>
/// <param name="GuiaID">Identificador del guía que atiende la solicitud; puede ser nulo.</param>
public record ModificacionCreateDto(
    DateTime FechaSolicitud,
    DateTime? FechaRespuesta,
    EstadoModificacion Estado,
    string? Resultado,
    int ItinerarioID,
    int TuristaID,
    int? GuiaID
);
