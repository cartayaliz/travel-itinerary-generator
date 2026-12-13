using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Modificacion;

/// <summary>
/// Respuesta de un guía a una solicitud de modificación.
/// </summary>
/// <param name="Estado">Nuevo estado de la solicitud; debe ser aprobada o rechazada.</param>
public record ResponderModificacionDto(
    EstadoModificacion Estado
);
