using Turist.Domain.Reportes;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Consultas de reportes sobre itinerarios (generación automática y revisión).
/// </summary>
/// <remarks>
/// Interfaz estrecha (ISP): agrupa solo las consultas de la familia
/// "itinerarios" para que los consumidores no dependan de los demás reportes.
/// </remarks>
public interface IReporteItinerarioRepository
{
    /// <summary>
    /// Obtiene los itinerarios generados automáticamente para un paquete.
    /// </summary>
    /// <param name="paqueteId">Identificador del paquete.</param>
    /// <returns>Itinerarios automáticos del paquete.</returns>
    Task<IEnumerable<ReporteItinerario>> GetAutomaticosByPaqueteIdAsync(int paqueteId);

    /// <summary>
    /// Obtiene los itinerarios validados por un jefe de operaciones.
    /// </summary>
    /// <param name="jefeId">Identificador del jefe.</param>
    /// <returns>Itinerarios validados por el jefe.</returns>
    Task<IEnumerable<ReporteItinerarioRevisor>> GetItinerariosValidadosByJefeIdAsync(int jefeId);


    /// <summary>
    /// Obtiene los itinerarios validados por el nombre de usuario del jefe de operaciones.
    /// </summary>
    /// <param name="userName">Nombre de usuario único del jefe.</param>
    /// <returns>Itinerarios validados por el jefe.</returns>
    Task<IEnumerable<ReporteItinerarioRevisor>> GetItinerariosValidadosByJefeUserNameAsync(string userName);

}
