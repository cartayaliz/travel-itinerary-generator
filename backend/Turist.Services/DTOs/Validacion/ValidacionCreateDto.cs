using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Validacion;

/// <summary>
/// Datos necesarios para registrar una validación de itinerario.
/// </summary>
/// <param name="Estado">Resultado de la validación.</param>
/// <param name="FechaValidacion">Fecha y hora en que se realizó la validación.</param>
/// <param name="Observaciones">Observaciones que justifican el resultado.</param>
/// <param name="ItinerarioID">Identificador del itinerario validado.</param>
/// <param name="JefeID">Identificador del jefe de operaciones que valida.</param>
public record ValidacionCreateDto(
    EstadoValidacion Estado,
    DateTime FechaValidacion,
    string Observaciones,
    int ItinerarioID,
    int JefeID
);
