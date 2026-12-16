using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para los paquetes turísticos y sus categorías.
/// </summary>
public interface IPaqueteTuristicoRepository : ICrudRepository<PaqueteTuristico>
{
    /// <summary>
    /// Elimina todas las categorías asociadas a un paquete.
    /// </summary>
    /// <param name="paqueteId">Identificador del paquete.</param>
    Task LimpiarCategoriasAsync(int paqueteId);

    /// <summary>
    /// Asigna categorías a paquetes y persiste los cambios.
    /// </summary>
    /// <param name="categorias">Relaciones paquete–categoría a persistir.</param>
    Task AsignarCategoriasAsync(List<Paquete_Categoria> categorias);

    /// <summary>
    /// Busca un paquete por nombre, sin distinguir mayúsculas.
    /// </summary>
    /// <param name="nombre">Nombre del paquete.</param>
    /// <returns>El paquete, o null si no existe.</returns>
    Task<PaqueteTuristico?> GetByNombreAsync(string nombre);
}
