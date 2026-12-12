using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para los guías turísticos y sus paquetes autorizados.
/// </summary>
public interface IGuiaRepository : IUsuarioRepository
{
    /// <summary>
    /// Comprueba si un guía está autorizado para trabajar con un paquete turístico.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    /// <param name="paqueteId">Identificador del paquete.</param>
    /// <returns><c>true</c> si el guía tiene autorización; en caso contrario, <c>false</c>.</returns>
    Task<bool> IsAuthorizedForPackageAsync(int guiaId, int paqueteId);

    /// <summary>
    /// Elimina todas las autorizaciones de paquetes de un guía.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    Task LimpiarPaquetesAutorizadosAsync(int guiaId);

    /// <summary>
    /// Asigna un conjunto de paquetes autorizados a los guías indicados.
    /// </summary>
    /// <param name="paquetes">Relaciones guía–paquete a persistir.</param>
    Task AsignarPaquetesAutorizadosAsync(List<Guia_Paquete> paquetes);
}
