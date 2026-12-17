using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Itinerario;

/// <summary>
/// Parámetros usados para generar un itinerario automáticamente.
/// </summary>
/// <param name="CantidadTotal">Cantidad de paradas que debe contener el itinerario.</param>
/// <param name="NivelEsfuerzoMaximo">Nivel de esfuerzo máximo permitido; nulo significa sin límite.</param>
/// <param name="TiposActividadPermitidos">Tipos de actividad que pueden incluirse.</param>
/// <param name="CoberturaCategoriasMinima">Cantidad mínima de categorías distintas a cubrir.</param>
/// <param name="GuiaID">Identificador del guía responsable.</param>
/// <param name="HoraInicio">Hora de inicio permitida para las actividades; puede ser nula.</param>
/// <param name="HorarioCierre">Hora de cierre permitida para las actividades; puede ser nula.</param>
/// <param name="PaquetesID">Identificadores de los paquetes asociados al itinerario generado.</param>
public record ItineraryGenerationParametersDto(
    int CantidadTotal,
    NivelEsfuerzo? NivelEsfuerzoMaximo,
    List<TipoActividad> TiposActividadPermitidos,
    int CoberturaCategoriasMinima,
    int GuiaID,
    TimeOnly? HoraInicio,
    TimeOnly? HorarioCierre,
    List<int> PaquetesID
);
