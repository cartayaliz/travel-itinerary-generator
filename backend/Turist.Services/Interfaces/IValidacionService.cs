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
    /// <remarks>
    /// Al registrar la validación se limpia la marca <c>FueEditadoPorGuia</c> del itinerario.
    /// </remarks>
    Task ValidacionJefeDeOperaciones(int jefeId, ValidacionItinerarioDto dto);

    /// <summary>
    /// Obtiene los itinerarios pendientes de validación.
    /// </summary>
    /// <returns>
    /// Itinerarios que requieren revisión, indicando si cada uno fue editado por el guía.
    /// </returns>
    Task<IEnumerable<ItinerarioParaValidarDto>> ObtenerItinerariosParaValidarAsync();
}
