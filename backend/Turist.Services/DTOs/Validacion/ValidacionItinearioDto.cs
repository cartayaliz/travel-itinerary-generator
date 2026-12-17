using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Validacion;

/// <summary>
/// Datos enviados por un jefe de operaciones para validar un itinerario.
/// </summary>
/// <param name="Estado">Resultado de la validación.</param>
/// <param name="FechaValidacion">Fecha y hora en que se realizó la validación.</param>
/// <param name="Observaciones">Observaciones que justifican el resultado.</param>
/// <param name="ItinerarioID">Identificador del itinerario validado.</param>
public record ValidacionItinerarioDto(
    EstadoValidacion Estado,
    DateTime FechaValidacion,
    string Observaciones,
    int ItinerarioID
);
