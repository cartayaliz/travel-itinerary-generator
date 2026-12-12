using Turist.Domain.Enums;
using Turist.Services.DTOs.Modificacion;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de solicitudes de modificación de itinerarios y su respuesta por parte del guía.
/// </summary>
public interface IModificacionService : ICrudService<ModificacionResponseDto, ModificacionCreateDto>
{
    /// <summary>
    /// Obtiene las modificaciones solicitadas por un turista.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns>Modificaciones del turista; vacía si no tiene ninguna.</returns>
    Task<IEnumerable<ModificacionResponseDto>> GetByTuristaIdAsync(int turistaId);

    /// <summary>
    /// Obtiene las modificaciones asociadas a un guía.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    /// <returns>Modificaciones del guía; vacía si no tiene ninguna.</returns>
    Task<IEnumerable<ModificacionResponseDto>> GetByGuiaIdAsync(int guiaId);

    /// <summary>
    /// Registra la respuesta de un guía a una solicitud de modificación.
    /// </summary>
    /// <param name="modificacionID">Identificador de la modificación.</param>
    /// <param name="guiaID">Identificador del guía que responde.</param>
    /// <param name="estado">Estado resultante de la solicitud.</param>
    Task ResponderModificacionGuiaAsync(
        int modificacionID,
        int guiaID,
        EstadoModificacion estado);

    /// <summary>
    /// Crea una solicitud de modificación para un itinerario en nombre de un turista.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <param name="turistaId">Identificador del turista solicitante.</param>
    Task SolicitarModificacionAsync(SolicitarModificacionDto dto, int turistaId);
}
