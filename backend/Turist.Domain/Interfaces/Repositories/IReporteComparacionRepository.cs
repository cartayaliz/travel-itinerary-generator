using Turist.Domain.Reportes;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Consultas de reportes comparativos (paquetes y modificaciones por grupo).
/// </summary>
/// <remarks>
/// Interfaz estrecha (ISP): agrupa solo las consultas de la familia
/// "comparaciones" para que los consumidores no dependan de los demás reportes.
/// </remarks>
public interface IReporteComparacionRepository
{
    /// <summary>
    /// Compara los paquetes turísticos por cantidad de itinerarios, paradas y distribución.
    /// </summary>
    /// <returns>Comparación entre paquetes.</returns>
    Task<IEnumerable<ReporteComparacionInterPaquete>> GetComparacionPaquetesAsync();

    /// <summary>
    /// Compara las modificaciones solicitadas por cada turista con el promedio de su grupo.
    /// </summary>
    /// <returns>Comparación de modificaciones por turista.</returns>
    Task<IEnumerable<ReporteComparacionModificacion>> GetComparacionModificacionesGrupoAsync();
}
