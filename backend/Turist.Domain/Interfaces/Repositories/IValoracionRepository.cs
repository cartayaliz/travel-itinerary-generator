using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para las valoraciones de visitas e itinerarios.
/// </summary>
public interface IValoracionRepository
{
    /// <summary>
    /// Obtiene todas las valoraciones registradas.
    /// </summary>
    /// <returns>Colección de valoraciones; vacía si no hay ninguna.</returns>
    Task<IEnumerable<Valoracion>> GetAllAsync();

    /// <summary>
    /// Obtiene una valoración por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la valoración.</param>
    /// <returns>La valoración encontrada o <c>null</c> si no existe.</returns>
    Task<Valoracion?> GetByIdAsync(int id);

    /// <summary>
    /// Agrega una nueva valoración y persiste los cambios.
    /// </summary>
    /// <param name="valoracion">Valoración a agregar.</param>
    Task AddAsync(Valoracion valoracion);

    /// <summary>
    /// Actualiza una valoración existente y persiste los cambios.
    /// </summary>
    /// <param name="valoracion">Valoración con los valores actualizados.</param>
    Task UpdateAsync(Valoracion valoracion);

    /// <summary>
    /// Elimina una valoración y persiste los cambios.
    /// </summary>
    /// <param name="valoracion">Valoración a eliminar.</param>
    Task DeleteAsync(Valoracion valoracion);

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
