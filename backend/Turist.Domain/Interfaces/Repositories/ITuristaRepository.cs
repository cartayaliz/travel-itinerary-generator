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
    /// Elimina todas las asignaciones de paquetes de un turista.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    Task LimpiarPaquetesAsync(int turistaId);

    /// <summary>
    /// Asigna un conjunto de paquetes a turistas.
    /// </summary>
    /// <param name="paquetes">Relaciones turista–paquete a persistir.</param>
    Task AsignarPaquetesAsync(List<Turista_Paquete> paquetes);
}
