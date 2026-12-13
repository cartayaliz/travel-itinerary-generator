using Turist.Domain.Models;
namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para las paradas de itinerarios (actividades y atracciones).
/// </summary>
public interface IParadaRepository : ICrudRepository<Parada>
{
    /// <summary>
    /// Obtiene las paradas que pertenecen a una categoría.
    /// </summary>
    /// <param name="categoriaId">Identificador de la categoría.</param>
    /// <returns>Paradas de la categoría; vacía si no hay coincidencias.</returns>
    Task<IEnumerable<Parada>> GetByCategoryAsync(int categoriaId);
}
