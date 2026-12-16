using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para los grupos de turistas.
/// </summary>
public interface IGrupoRepository : ICrudRepository<Grupo>
{
    /// <summary>
    /// Comprueba si existe un grupo con el mismo nombre, ignorando mayúsculas y espacios exteriores.
    /// </summary>
    /// <param name="nombre">Nombre que se desea comprobar.</param>
    /// <param name="excluirId">Identificador que se excluye al actualizar un grupo.</param>
    Task<bool> ExistsByNameAsync(string nombre, int? excluirId = null);
}
