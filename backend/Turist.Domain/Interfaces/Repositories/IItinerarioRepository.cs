using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de lectura de persistencia para los itinerarios (consultas
/// básicas y enriquecidas). Las relaciones N:M viven en
/// <see cref="IItinerarioAsignacionRepository"/> (ISP).
/// </summary>
public interface IItinerarioRepository : ICrudRepository<Itinerario>
{
    /// <summary>
    /// Obtiene todos los itinerarios con sus paradas ordenadas por el campo <c>Orden</c>.
    /// </summary>
    /// <returns>Itinerarios con <see cref="Itinerario.ItinerarioParadas"/> ordenado.</returns>
    Task<IEnumerable<Itinerario>> GetAllWithParadasOrderedAsync();

    /// <summary>
    /// Comprueba si un turista está asignado a un itinerario.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns><c>true</c> si existe la asignación; en caso contrario, <c>false</c>.</returns>
    Task<bool> IsTuristaAssignedAsync(int itinerarioId, int turistaId);

    /// <summary>
    /// Obtiene un itinerario incluyendo sus validaciones.
    /// </summary>
    /// <param name="id">Identificador del itinerario.</param>
    /// <returns>El itinerario con sus validaciones o <c>null</c> si no existe.</returns>
    Task<Itinerario?> GetByIdWithValidacionesAsync(int id);

    /// <summary>
    /// Obtiene los itinerarios de un turista con sus paradas ordenadas.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns>Itinerarios del turista; vacía si no tiene ninguno.</returns>
    Task<IEnumerable<Itinerario>> GetByTuristaIdWithParadasOrderedAsync(int turistaId);

    /// <summary>
    /// Obtiene un itinerario incluyendo sus paradas.
    /// </summary>
    /// <param name="id">Identificador del itinerario.</param>
    /// <returns>El itinerario con sus paradas o <c>null</c> si no existe.</returns>
    Task<Itinerario?> GetByIdWithParadasAsync(int id);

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

    /// <summary>
    /// Obtiene los itinerarios creados por un guía.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    /// <returns>Itinerarios del guía; vacía si no tiene ninguno.</returns>
    Task<IEnumerable<Itinerario>> GetByGuiaIdAsync(int guiaId);

    /// <summary>
    /// Obtiene todos los itinerarios incluyendo su última validación.
    /// </summary>
    /// <returns>Itinerarios con la información de su última validación.</returns>
    Task<IEnumerable<Itinerario>> GetAllWithUltimaValidacionAsync();
}
