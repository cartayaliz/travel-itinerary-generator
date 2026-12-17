using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Modificacion;

/// <summary>
/// Representación de una solicitud de modificación devuelta por la API.
/// </summary>
/// <param name="ModificacionID">Identificador único de la solicitud.</param>
/// <param name="FechaSolicitud">Fecha y hora en que se registró la solicitud.</param>
/// <param name="FechaRespuesta">Fecha y hora de la respuesta; nula mientras esté pendiente.</param>
/// <param name="Estado">Estado actual de la solicitud.</param>
/// <param name="Resultado">Detalle o resultado de la gestión; puede ser nulo.</param>
/// <param name="ItinerarioNombre">Nombre del itinerario afectado.</param>
/// <param name="TuristaUserName">Nombre de usuario del turista que solicitó el cambio.</param>
/// <param name="GuiaID">Identificador del guía que atiende la solicitud; puede ser nulo.</param>
public record ModificacionResponseDto(
    int ModificacionID,
    DateTime FechaSolicitud,
    DateTime? FechaRespuesta,
    EstadoModificacion Estado,
    string? Resultado,
    string ItinerarioNombre,
    string TuristaUserName,
    int? GuiaID
);
