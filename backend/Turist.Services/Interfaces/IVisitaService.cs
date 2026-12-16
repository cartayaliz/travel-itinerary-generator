using Turist.Services.DTOs.Visita;
using Turist.Services.Exceptions;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de gestión de visitas de turistas a las paradas de un itinerario.
/// </summary>
public interface IVisitaService : ICrudService<VisitaResponseDto, VisitaCreateDto>
{
    /// <summary>
    /// Obtiene las visitas realizadas por un turista.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns>Visitas del turista; vacía si no tiene ninguna.</returns>
    Task<IEnumerable<VisitaResponseDto>> GetByTuristaIdAsync(int turistaId);

    /// <summary>
    /// Obtiene las visitas de los itinerarios de un guía.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    /// <returns>Visitas de los itinerarios del guía; vacía si no hay ninguna.</returns>
    Task<IEnumerable<VisitaResponseDto>> GetByGuiaIdAsync(int guiaId);

    /// <summary>
    /// Registra la visita de un turista a una parada.
    /// </summary>
    /// <param name="dto">Datos de la visita.</param>
    /// <param name="turistaId">Identificador del turista extraído del token.</param>
    /// <param name="guiaId">Identificador del guía que registra la visita; si se indica, se comprueba que el itinerario le pertenezca.</param>
    /// <exception cref="EntidadNoEncontradaException">Si el itinerario no existe.</exception>
    /// <exception cref="NoAutorizadoException">Si el guía intenta registrar una visita en un itinerario ajeno.</exception>
    /// <exception cref="ReglaDeNegocioException">Si el turista no está asignado o ya registró esa visita.</exception>
    Task RegistrarVisitaAsync(RegistrarVisitaDto dto, int turistaId, int? guiaId = null);
}
