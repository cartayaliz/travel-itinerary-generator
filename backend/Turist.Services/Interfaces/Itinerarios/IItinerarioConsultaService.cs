using Turist.Services.DTOs.Itinerario;
using Turist.Services.DTOs.Parada;

namespace Turist.Services.Interfaces.Itinerarios;

/// <summary>
/// Consultas de solo lectura de itinerarios: por guía, por turista y sus paradas.
/// Es una de las caras de la fachada <see cref="IItinerarioService"/>.
/// </summary>
public interface IItinerarioConsultaService
{
    /// <summary>
    /// Obtiene los itinerarios creados por un guía, con su estado de validación actual.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    /// <returns>Itinerarios del guía; vacía si no tiene ninguno.</returns>
    Task<IEnumerable<ItinerarioResponseDto>> GetByGuiaIdAsync(int guiaId);

    /// <summary>
    /// Obtiene los itinerarios asignados a un turista, con sus paradas ordenadas.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns>Itinerarios del turista; vacía si no tiene ninguno.</returns>
    Task<IEnumerable<MiItinerarioDto>> GetByTuristaIdAsync(int turistaId);

    /// <summary>
    /// Obtiene las paradas de un itinerario en su orden de visita.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <returns>Paradas ordenadas del itinerario.</returns>
    /// <exception cref="KeyNotFoundException">Si el itinerario no existe.</exception>
    Task<IEnumerable<ParadaResponseDto>> GetParadasAsync(int itinerarioId);
}
