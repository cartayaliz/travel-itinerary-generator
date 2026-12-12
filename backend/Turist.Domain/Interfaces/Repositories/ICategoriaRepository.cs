using Turist.Domain.Models;
namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para las categorías de paradas.
/// </summary>
public interface ICategoriaRepository
{
    /// <summary>
    /// Obtiene todas las categorías registradas.
    /// </summary>
    /// <returns>Colección de categorías; vacía si no hay ninguna.</returns>
    Task<IEnumerable<Categoria>> GetAllAsync();

    /// <summary>
    /// Obtiene una categoría por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la categoría.</param>
    /// <returns>La categoría encontrada o <c>null</c> si no existe.</returns>
    Task<Categoria?> GetByIdAsync(int id);

    /// <summary>
    /// Agrega una nueva categoría y persiste los cambios.
    /// </summary>
    /// <param name="categoria">Categoría a agregar.</param>
    Task AddAsync(Categoria categoria);

    /// <summary>
    /// Actualiza una categoría existente y persiste los cambios.
    /// </summary>
    /// <param name="categoria">Categoría con los valores actualizados.</param>
    Task UpdateAsync(Categoria categoria);

    /// <summary>
    /// Elimina una categoría y persiste los cambios.
    /// </summary>
    /// <param name="categoria">Categoría a eliminar.</param>
    Task DeleteAsync(Categoria categoria);
}
