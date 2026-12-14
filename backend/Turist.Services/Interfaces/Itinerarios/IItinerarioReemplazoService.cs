using Turist.Services.DTOs.Itinerario;

namespace Turist.Services.Interfaces.Itinerarios;

/// <summary>
/// Sustitución de paradas canceladas por alternativas de la red de transporte.
/// Es una de las caras de la fachada <see cref="IItinerarioService"/>.
/// </summary>
public interface IItinerarioReemplazoService
{
    /// <summary>
    /// Reemplaza una parada cancelada por la mejor alternativa del grafo.
    /// </summary>
    /// <param name="dto">Itinerario, parada cancelada y límites de búsqueda.</param>
    /// <returns>El itinerario actualizado y la parada de reemplazo.</returns>
    /// <exception cref="KeyNotFoundException">Si el itinerario no existe.</exception>
    /// <exception cref="InvalidOperationException">
    /// Si la parada no pertenece al itinerario o no hay alternativa disponible.
    /// </exception>
    Task<CancelarParadaRespuestaDto> ReemplazarParadaCanceladaAsync(CancelarParadaItinerarioDto dto);
}
