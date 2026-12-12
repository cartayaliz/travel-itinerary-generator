using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para las solicitudes de modificación de itinerarios.
/// </summary>
public interface IModificacionRepository
{
    /// <summary>
    /// Obtiene todas las modificaciones registradas.
    /// </summary>
    /// <returns>Colección de modificaciones; vacía si no hay ninguna.</returns>
    Task<IEnumerable<Modificacion>> GetAllAsync();

    /// <summary>
    /// Obtiene una modificación por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la modificación.</param>
    /// <returns>La modificación encontrada o <c>null</c> si no existe.</returns>
    Task<Modificacion?> GetByIdAsync(int id);

    /// <summary>
    /// Agrega una nueva modificación y persiste los cambios.
    /// </summary>
    /// <param name="modificacion">Modificación a agregar.</param>
    Task AddAsync(Modificacion modificacion);

    /// <summary>
    /// Actualiza una modificación existente y persiste los cambios.
    /// </summary>
    /// <param name="modificacion">Modificación con los valores actualizados.</param>
    Task UpdateAsync(Modificacion modificacion);

    /// <summary>
    /// Elimina una modificación y persiste los cambios.
    /// </summary>
    /// <param name="modificacion">Modificación a eliminar.</param>
    Task DeleteAsync(Modificacion modificacion);

    /// <summary>
    /// Obtiene las modificaciones solicitadas por un turista.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns>Modificaciones del turista; vacía si no tiene ninguna.</returns>
    Task<IEnumerable<Modificacion>> GetByTuristaIdAsync(int turistaId);

    /// <summary>
    /// Obtiene las modificaciones asociadas a un guía.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    /// <returns>Modificaciones del guía; vacía si no tiene ninguna.</returns>
    Task<IEnumerable<Modificacion>> GetByGuiaIdAsync(int guiaId);
}
