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
    /// Filtra los paquetes para los que un guía está autorizado.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    /// <param name="paqueteIds">Identificadores de paquetes a comprobar.</param>
    /// <returns>Subconjunto de <paramref name="paqueteIds"/> autorizados para el guía.</returns>
    Task<List<int>> ObtenerIdsAutorizadosParaGuiaAsync(int guiaId, List<int> paqueteIds);
}
