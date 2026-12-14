using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Consultas de itinerarios enriquecidas con sus paradas (lectura y reemplazo
/// de una parada conservando el orden).
/// </summary>
/// <remarks>
/// Interfaz estrecha (ISP): los servicios de consulta y de reemplazo de
/// paradas dependen de esta familia y no ven el CRUD ni las consultas de
/// validaciones de los itinerarios.
/// </remarks>
public interface IItinerarioParadasRepository
{
    /// <summary>
    /// Obtiene un itinerario incluyendo sus paradas.
    /// </summary>
    /// <param name="id">Identificador del itinerario.</param>
    /// <returns>El itinerario con sus paradas o <c>null</c> si no existe.</returns>
    Task<Itinerario?> GetByIdWithParadasAsync(int id);

    /// <summary>
    /// Obtiene todos los itinerarios con sus paradas ordenadas por el campo <c>Orden</c>.
    /// </summary>
    /// <returns>Itinerarios con <see cref="Itinerario.ItinerarioParadas"/> ordenado.</returns>
    Task<IEnumerable<Itinerario>> GetAllWithParadasOrderedAsync();

    /// <summary>
    /// Obtiene los itinerarios de un turista con sus paradas ordenadas.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns>Itinerarios del turista; vacía si no tiene ninguno.</returns>
    Task<IEnumerable<Itinerario>> GetByTuristaIdWithParadasOrderedAsync(int turistaId);

    /// <summary>
    /// Reemplaza una parada del itinerario por otra, conservando su posición.
    /// </summary>
    /// <param name="itinerario">Itinerario afectado.</param>
    /// <param name="itemAnterior">Relación de la parada que se retira.</param>
    /// <param name="itemNuevo">Relación de la parada que se incorpora.</param>
    Task ReemplazarParadaAsync(
        Itinerario itinerario,
        Itinerario_Parada itemAnterior,
        Itinerario_Parada itemNuevo);
}
