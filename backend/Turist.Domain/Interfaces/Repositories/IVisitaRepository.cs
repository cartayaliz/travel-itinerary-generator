using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para las visitas de los turistas a las paradas.
/// </summary>
public interface IVisitaRepository
{
    /// <summary>
    /// Obtiene todas las visitas registradas.
    /// </summary>
    /// <returns>Colección de visitas; vacía si no hay ninguna.</returns>
    Task<IEnumerable<Visita>> GetAllAsync();

    /// <summary>
    /// Obtiene una visita por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la visita.</param>
    /// <returns>La visita encontrada o <c>null</c> si no existe.</returns>
    Task<Visita?> GetByIdAsync(int id);

    /// <summary>
    /// Agrega una nueva visita y persiste los cambios.
    /// </summary>
    /// <param name="visita">Visita a agregar.</param>
    Task AddAsync(Visita visita);

    /// <summary>
    /// Actualiza una visita existente y persiste los cambios.
    /// </summary>
    /// <param name="visita">Visita con los valores actualizados.</param>
    Task UpdateAsync(Visita visita);

    /// <summary>
    /// Elimina una visita y persiste los cambios.
    /// </summary>
    /// <param name="visita">Visita a eliminar.</param>
    Task DeleteAsync(Visita visita);

    /// <summary>
    /// Comprueba si un turista ya registró una visita a una parada en un itinerario.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <param name="paradaId">Identificador de la parada.</param>
    /// <returns><c>true</c> si la visita ya existe; en caso contrario, <c>false</c>.</returns>
    Task<bool> ExisteVisitaAsync(int itinerarioId, int turistaId, int paradaId);

    /// <summary>
    /// Obtiene las visitas realizadas por un turista.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns>Visitas del turista; vacía si no tiene ninguna.</returns>
    Task<IEnumerable<Visita>> GetByTuristaIdAsync(int turistaId);

    /// <summary>
    /// Obtiene las visitas de los itinerarios de un guía.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    /// <returns>Visitas de los itinerarios del guía; vacía si no hay ninguna.</returns>
    Task<IEnumerable<Visita>> GetByGuiaIdAsync(int guiaId);
}
