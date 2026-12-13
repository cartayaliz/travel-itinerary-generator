using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para las valoraciones de visitas e itinerarios.
/// </summary>
public interface IValoracionRepository : ICrudRepository<Valoracion>
{
    /// <summary>
    /// Comprueba si un turista ya valoró una visita concreta.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <param name="visitaId">Identificador de la visita.</param>
    /// <returns><c>true</c> si ya existe la valoración; en caso contrario, <c>false</c>.</returns>
    Task<bool> ExisteValoracionDeVisitaAsync(int turistaId, int visitaId);

    /// <summary>
    /// Comprueba si un turista ya valoró un itinerario concreto.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <returns><c>true</c> si ya existe la valoración; en caso contrario, <c>false</c>.</returns>
    Task<bool> ExisteValoracionDeItinerarioAsync(int turistaId, int itinerarioId);

    /// <summary>
    /// Obtiene la valoración de una visita realizada por un turista.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <param name="visitaId">Identificador de la visita.</param>
    /// <returns>La valoración encontrada o <c>null</c> si no existe.</returns>
    Task<Valoracion?> GetByVisitaAndTuristaAsync(int turistaId, int visitaId);

    /// <summary>
    /// Obtiene la valoración de un itinerario realizada por un turista.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <returns>La valoración encontrada o <c>null</c> si no existe.</returns>
    Task<Valoracion?> GetByItinerarioAndTuristaAsync(int turistaId, int itinerarioId);

    /// <summary>
    /// Obtiene todas las valoraciones realizadas por un turista.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns>Valoraciones del turista; vacía si no tiene ninguna.</returns>
    Task<IEnumerable<Valoracion>> GetByTuristaIdAsync(int turistaId);
}
