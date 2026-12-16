using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia específicas para los turistas.
/// </summary>
public interface ITuristaRepository : IUsuarioRepository
{
    /// <summary>
    /// Obtiene el turista junto con los miembros de su grupo de viaje.
    /// </summary>
    /// <param name="id">Identificador del turista.</param>
    Task<Usuario?> GetByIdWithGroupMembersAsync(int id);

    /// <summary>
    /// Obtiene los turistas que pertenecen al grupo indicado.
    /// </summary>
    /// <param name="grupoId">Identificador del grupo.</param>
    Task<IEnumerable<Turista>> GetByGroupIdAsync(int grupoId);

    /// <summary>
    /// Obtiene únicamente los turistas cuyos identificadores están en la lista indicada.
    /// </summary>
    /// <param name="ids">Identificadores de los turistas.</param>
    Task<IEnumerable<Turista>> GetByIdsAsync(IEnumerable<int> ids);

    /// <summary>
    /// Persiste los cambios de varios turistas en una sola operación.
    /// </summary>
    /// <param name="turistas">Turistas que se actualizarán.</param>
    Task UpdateRangeAsync(IEnumerable<Turista> turistas);

    /// <summary>
    /// Elimina todas las asignaciones de paquetes de un turista.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    Task LimpiarPaquetesAsync(int turistaId);

    /// <summary>
    /// Asigna un conjunto de paquetes a turistas.
    /// </summary>
    /// <param name="paquetes">Relaciones turista–paquete a persistir.</param>
    Task AsignarPaquetesAsync(List<Turista_Paquete> paquetes);


    /// <summary>
    /// Busca un turista por su nombre de usuario.
    /// </summary>
    /// <param name="userName">Nombre de usuario del turista.</param>
    /// <returns>El turista, o null si no existe.</returns>
    Task<Turista?> GetByUserNameAsync(string userName);
}
