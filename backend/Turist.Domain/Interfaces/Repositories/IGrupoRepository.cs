using Turist.Domain.Models;
namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para los grupos de turistas.
/// </summary>
public interface IGrupoRepository
{
    /// <summary>
    /// Obtiene todos los grupos registrados.
    /// </summary>
    /// <returns>Colección de grupos; vacía si no hay ninguno.</returns>
    Task<IEnumerable<Grupo>> GetAllAsync();

    /// <summary>
    /// Obtiene un grupo por su identificador.
    /// </summary>
    /// <param name="id">Identificador del grupo.</param>
    /// <returns>El grupo encontrado o <c>null</c> si no existe.</returns>
    Task<Grupo?> GetByIdAsync(int id);

    /// <summary>
    /// Agrega un nuevo grupo y persiste los cambios.
    /// </summary>
    /// <param name="grupo">Grupo a agregar.</param>
    Task AddAsync(Grupo grupo);

    /// <summary>
    /// Actualiza un grupo existente y persiste los cambios.
    /// </summary>
    /// <param name="grupo">Grupo con los valores actualizados.</param>
    Task UpdateAsync(Grupo grupo);

    /// <summary>
    /// Elimina un grupo y persiste los cambios.
    /// </summary>
    /// <param name="grupo">Grupo a eliminar.</param>
    Task DeleteAsync(Grupo grupo);
}
