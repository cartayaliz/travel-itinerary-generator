using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones básicas de persistencia de los itinerarios: CRUD y consultas
/// transversales (por guía y asignación de turistas).
/// </summary>
/// <remarks>
/// Las familias enriquecidas viven en interfaces estrechas aparte (ISP):
/// <see cref="IItinerarioParadasRepository"/> (lecturas con paradas),
/// <see cref="IItinerarioValidacionRepository"/> (lecturas con validaciones) y
/// <see cref="IItinerarioAsignacionRepository"/> (relaciones N:M).
/// </remarks>
public interface IItinerarioRepository : ICrudRepository<Itinerario>
{
    /// <summary>
    /// Comprueba si un turista está asignado a un itinerario.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns><c>true</c> si existe la asignación; en caso contrario, <c>false</c>.</returns>
    Task<bool> IsTuristaAssignedAsync(int itinerarioId, int turistaId);

    /// <summary>
    /// Obtiene los itinerarios creados por un guía.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    /// <returns>Itinerarios del guía; vacía si no tiene ninguno.</returns>
    Task<IEnumerable<Itinerario>> GetByGuiaIdAsync(int guiaId);

    /// <summary>
    /// Obtiene los turistas asignados a un itinerario.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <returns>Lista de turistas asignados.</returns>
    Task<IEnumerable<Turista>> GetTuristasAsignadosAsync(int itinerarioId);
}
