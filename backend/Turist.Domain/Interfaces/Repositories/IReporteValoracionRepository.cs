using Turist.Domain.Reportes;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Consultas de reportes sobre valoraciones (satisfacción y correlación).
/// </summary>
/// <remarks>
/// Interfaz estrecha (ISP): agrupa solo las consultas de la familia
/// "valoraciones" para que los consumidores no dependan de los demás reportes.
/// </remarks>
public interface IReporteValoracionRepository
{
    /// <summary>
    /// Obtiene el promedio de valoración agrupado por nivel de esfuerzo.
    /// </summary>
    /// <returns>Satisfacción por nivel de esfuerzo.</returns>
    Task<IEnumerable<ReporteSatisfaccion>> GetSatisfaccionPorEsfuerzoAsync();

    /// <summary>
    /// Obtiene la correlación entre el nivel de esfuerzo y la valoración promedio.
    /// </summary>
    /// <returns>Correlación esfuerzo–valoración por paquete.</returns>
    Task<IEnumerable<ReporteCorrelacionEsfuerzoValoracion>> GetCorrelacionEsfuerzoValoracionAsync();
}
