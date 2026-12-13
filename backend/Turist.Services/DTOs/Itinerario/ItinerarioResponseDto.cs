using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Itinerario;

/// <summary>
/// Representación de un itinerario devuelta por la API.
/// </summary>
/// <param name="ItinerarioID">Identificador único del itinerario.</param>
/// <param name="Nombre">Nombre descriptivo del itinerario.</param>
/// <param name="Origen">Indica si el itinerario se creó manualmente o de forma automática.</param>
/// <param name="FechaCreacion">Fecha en que se creó el itinerario.</param>
/// <param name="GuiaID">Identificador del guía responsable.</param>
/// <param name="NombreGuia">Nombre del guía responsable, si se conoce.</param>
/// <param name="CantidadActividades">Cantidad total de actividades; puede ser nula.</param>
/// <param name="ProporcionVisitas">Cantidad de actividades de tipo visita; puede ser nula.</param>
/// <param name="ProporcionExcursiones">Cantidad de actividades de tipo excursión; puede ser nula.</param>
/// <param name="ProporcionTalleres">Cantidad de actividades de tipo taller; puede ser nula.</param>
/// <param name="CoberturaCategorias">Cantidad de categorías distintas cubiertas; puede ser nula.</param>
/// <param name="Estado">Estado de la última validación, o <c>Pendiente</c> si no existe.</param>
/// <param name="Observaciones">Observaciones de la última validación, o cadena vacía si no existe.</param>
/// <param name="FueEditadoPorGuia">Indica si el itinerario fue editado por el guía y está pendiente de revisión.</param>
public record ItinerarioResponseDto(
    int ItinerarioID,
    string Nombre,
    OrigenItinerario Origen,
    DateTime FechaCreacion,
    int GuiaID,
    string? NombreGuia,
    int? CantidadActividades,
    int? ProporcionVisitas,
    int? ProporcionExcursiones,
    int? ProporcionTalleres,
    int? CoberturaCategorias,
    string? Estado,
    string? Observaciones,
    bool FueEditadoPorGuia
);

