namespace Turist.Services.DTOs.Validacion;

/**
 * Información de un itinerario preparada para la vista de validaciones.
 */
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