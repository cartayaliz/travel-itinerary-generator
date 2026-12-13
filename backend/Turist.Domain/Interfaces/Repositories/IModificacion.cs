using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para las solicitudes de modificación de itinerarios.
/// </summary>
public interface IModificacionRepository : ICrudRepository<Modificacion>
{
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
