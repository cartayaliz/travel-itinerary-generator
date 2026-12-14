using Turist.Domain.Reportes;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Consultas de reportes sobre actividades (uso y abandono).
/// </summary>
/// <remarks>
/// Interfaz estrecha (ISP): agrupa solo las consultas de la familia
/// "actividades" para que los consumidores no dependan de los demás reportes.
/// </remarks>
public interface IReporteActividadRepository
{
    /// <summary>
    /// Obtiene las actividades más utilizadas, con su categoría, esfuerzo y cantidad de usos.
    /// </summary>
    /// <returns>Actividades ordenadas por cantidad de usos.</returns>
    Task<IEnumerable<ReporteActividad>> GetActividadesMasUsadasAsync();

    /// <summary>
    /// Obtiene las 10 actividades con mayor tasa de abandono.
    /// </summary>
    /// <returns>Top 10 de actividades por abandono.</returns>
    Task<IEnumerable<ReporteActividadAbandono>> GetTop10ActividadesAbandonoAsync();
}
