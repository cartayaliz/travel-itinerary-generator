using Turist.Services.DTOs.Validacion;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de validación de itinerarios por parte del jefe de operaciones.
/// </summary>
public interface IValidacionService : ICrudService<ValidacionResponseDto, ValidacionCreateDto>
{
    /// <summary>
    /// Registra la decisión de un jefe de operaciones sobre un itinerario.
    /// </summary>
    /// <param name="jefeId">Identificador del jefe que valida.</param>
    /// <param name="dto">Itinerario, estado y observaciones de la validación.</param>
    Task ValidacionJefeDeOperaciones(int jefeId, ValidacionItinerarioDto dto);

    /// <summary>
    /// Obtiene los itinerarios pendientes de validación.
    /// </summary>
    /// <returns>Itinerarios que requieren revisión.</returns>
    Task<IEnumerable<ItinerarioParaValidarDto>> ObtenerItinerariosParaValidarAsync();
}
