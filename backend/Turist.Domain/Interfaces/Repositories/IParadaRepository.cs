using Turist.Domain.Models;
namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para las paradas de itinerarios (actividades y atracciones).
/// </summary>
public interface IParadaRepository
{
    /// <summary>
    /// Obtiene todas las paradas registradas.
    /// </summary>
    /// <returns>Colección de paradas; vacía si no hay ninguna.</returns>
    Task<IEnumerable<Parada>> GetAllAsync();

    /// <summary>
    /// Obtiene una parada por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la parada.</param>
    /// <returns>La parada encontrada o <c>null</c> si no existe.</returns>
    Task<Parada?> GetByIdAsync(int id);

    /// <summary>
    /// Agrega una nueva parada y persiste los cambios.
    /// </summary>
    /// <param name="parada">Parada a agregar.</param>
    Task AddAsync(Parada parada);

    /// <summary>
    /// Actualiza una parada existente y persiste los cambios.
    /// </summary>
    /// <param name="parada">Parada con los valores actualizados.</param>
    Task UpdateAsync(Parada parada);

    /// <summary>
    /// Elimina una parada y persiste los cambios.
    /// </summary>
    /// <param name="parada">Parada a eliminar.</param>
    Task DeleteAsync(Parada parada);

    /// <summary>
    /// Obtiene las paradas que pertenecen a una categoría.
    /// </summary>
    /// <param name="categoriaId">Identificador de la categoría.</param>
    /// <returns>Paradas de la categoría; vacía si no hay coincidencias.</returns>
    Task<IEnumerable<Parada>> GetByCategoryAsync(int categoriaId);
}
