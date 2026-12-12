using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para los paquetes turísticos y sus categorías.
/// </summary>
public interface IPaqueteTuristicoRepository
{
    /// <summary>
    /// Obtiene todos los paquetes turísticos registrados.
    /// </summary>
    /// <returns>Colección de paquetes; vacía si no hay ninguno.</returns>
    Task<IEnumerable<PaqueteTuristico>> GetAllAsync();

    /// <summary>
    /// Obtiene un paquete turístico por su identificador.
    /// </summary>
    /// <param name="id">Identificador del paquete.</param>
    /// <returns>El paquete encontrado o <c>null</c> si no existe.</returns>
    Task<PaqueteTuristico?> GetByIdAsync(int id);

    /// <summary>
    /// Agrega un nuevo paquete turístico y persiste los cambios.
    /// </summary>
    /// <param name="paquete">Paquete a agregar.</param>
    Task AddAsync(PaqueteTuristico paquete);

    /// <summary>
    /// Actualiza un paquete turístico existente y persiste los cambios.
    /// </summary>
    /// <param name="paquete">Paquete con los valores actualizados.</param>
    Task UpdateAsync(PaqueteTuristico paquete);

    /// <summary>
    /// Elimina un paquete turístico y persiste los cambios.
    /// </summary>
    /// <param name="paquete">Paquete a eliminar.</param>
    Task DeleteAsync(PaqueteTuristico paquete);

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
    /// Filtra los paquetes para los que un guía está autorizado.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    /// <param name="paqueteIds">Identificadores de paquetes a comprobar.</param>
    /// <returns>Subconjunto de <paramref name="paqueteIds"/> autorizados para el guía.</returns>
    Task<List<int>> ObtenerIdsAutorizadosParaGuiaAsync(int guiaId, List<int> paqueteIds);
}
