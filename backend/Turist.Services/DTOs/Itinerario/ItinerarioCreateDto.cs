using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Itinerario;

/// <summary>
/// Datos necesarios para crear un itinerario.
/// </summary>
/// <param name="Nombre">Nombre descriptivo del itinerario.</param>
/// <param name="Origen">Indica si el itinerario se creó manualmente o de forma automática.</param>
/// <param name="GuiaID">Identificador del guía responsable.</param>
/// <param name="CantidadActividades">Cantidad total de actividades; puede ser nula.</param>
/// <param name="ProporcionVisitas">Cantidad de actividades de tipo visita; puede ser nula.</param>
/// <param name="ProporcionExcursiones">Cantidad de actividades de tipo excursión; puede ser nula.</param>
/// <param name="ProporcionTalleres">Cantidad de actividades de tipo taller; puede ser nula.</param>
/// <param name="CoberturaCategorias">Cantidad de categorías distintas cubiertas; puede ser nula.</param>
public record ItinerarioCreateDto(
    string Nombre,
    OrigenItinerario Origen,
    int GuiaID,
    int? CantidadActividades,
    int? ProporcionVisitas,
    int? ProporcionExcursiones,
    int? ProporcionTalleres,
    int? CoberturaCategorias
);
