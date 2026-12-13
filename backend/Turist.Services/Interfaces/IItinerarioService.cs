using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.DTOs.Parada;
namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de gestión de itinerarios: creación, asignaciones, generación automática
/// y reemplazo de paradas canceladas.
/// </summary>
/// <remarks>
/// Al actualizar un itinerario con <see cref="ICrudService{ItinerarioResponseDto, ItinerarioCreateDto}.UpdateAsync"/>
/// se marca como editado por el guía y se descartan sus validaciones previas para que el jefe
/// de operaciones lo revise de nuevo.
/// </remarks>
public interface IItinerarioService : ICrudService<ItinerarioResponseDto, ItinerarioCreateDto>
{
    /// <summary>
    /// Genera automáticamente un itinerario a partir de los criterios indicados.
    /// </summary>
    /// <param name="dto">Filtros y cantidad de paradas deseadas.</param>
    /// <returns>El itinerario generado y persistido.</returns>
    /// <exception cref="InvalidOperationException">
    /// Si no hay paradas registradas o ninguna cumple los criterios.
    /// </exception>
    Task<Itinerario> GenerarItinerarioAutomaticoAsync(ItineraryGenerationParametersDto dto);

    /// <summary>
    /// Asigna paquetes turísticos a un itinerario.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="paquetes">Paquetes a asignar.</param>
    Task AsignarPaquetesAsync(int itinerarioId, List<AsignarPaqueteAItinerarioDto> paquetes);

    /// <summary>
    /// Asigna turistas a un itinerario.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="turistas">Turistas a asignar.</param>
    Task AsignarTuristasAsync(int itinerarioId, List<AsignarTuristaAItinerarioDto> turistas);

    /// <summary>
    /// Asigna y ordena paradas dentro de un itinerario.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="paradas">Paradas con su orden.</param>
    Task AsignarParadasAsync(int itinerarioId, List<AsignarParadaAItinerarioDto> paradas);

    /// <summary>
    /// Obtiene los itinerarios asignados a un turista.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns>Itinerarios del turista; vacía si no tiene ninguno.</returns>
    Task<IEnumerable<MiItinerarioDto>> GetByTuristaIdAsync(int turistaId);

    /// <summary>
    /// Obtiene las paradas de un itinerario en su orden de visita.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <returns>Paradas ordenadas del itinerario.</returns>
    Task<IEnumerable<ParadaResponseDto>> GetParadasAsync(int itinerarioId);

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

    /// <summary>
    /// Obtiene los itinerarios creados por un guía.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    /// <returns>Itinerarios del guía; vacía si no tiene ninguno.</returns>
    Task<IEnumerable<ItinerarioResponseDto>> GetByGuiaIdAsync(int guiaId);
}
