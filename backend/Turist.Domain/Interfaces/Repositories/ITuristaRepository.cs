using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para los turistas y sus paquetes contratados.
/// </summary>
public interface ITuristaRepository : IUsuarioRepository
{
    /// <summary>Obtiene el perfil y los miembros del grupo sin ampliar las consultas generales.</summary>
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
