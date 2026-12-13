namespace Turist.Services.DTOs.Validacion;

/// <summary>
/// Información de un itinerario preparada para la vista de validaciones.
/// </summary>
/// <param name="ItinerarioID">Identificador del itinerario.</param>
/// <param name="Nombre">Nombre del itinerario.</param>
/// <param name="GuiaID">Identificador del guía que lo creó.</param>
/// <param name="NombreGuia">Nombre del guía, si se conoce.</param>
/// <param name="Estado">Estado de validación actual.</param>
/// <param name="Observaciones">Observaciones de la última validación.</param>
/// <param name="FechaCreacion">Fecha en que se creó el itinerario.</param>
/// <param name="FueEditadoPorGuia">Indica si el itinerario fue editado por el guía y requiere revisión.</param>
public record ItinerarioParaValidarDto(
    int ItinerarioID,
    string Nombre,
    int GuiaID,
    string? NombreGuia,
    string Estado,
    string Observaciones,
    DateTime FechaCreacion,
    bool FueEditadoPorGuia
);

