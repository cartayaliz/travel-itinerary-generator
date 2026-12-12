using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Validacion;

/// <summary>
/// Representación de una validación devuelta por la API.
/// </summary>
/// <param name="ValidacionID">Identificador único de la validación.</param>
/// <param name="Estado">Resultado de la validación.</param>
/// <param name="FechaValidacion">Fecha y hora en que se realizó la validación.</param>
/// <param name="Observaciones">Observaciones que justifican el resultado.</param>
/// <param name="ItinerarioID">Identificador del itinerario validado.</param>
/// <param name="JefeID">Identificador del jefe de operaciones que validó.</param>
public record ValidacionResponseDto(
    int ValidacionID,
    EstadoValidacion Estado,
    DateTime FechaValidacion,
    string Observaciones,
    int ItinerarioID,
    int JefeID
);
