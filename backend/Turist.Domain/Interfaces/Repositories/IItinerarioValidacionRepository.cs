using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Consultas de itinerarios enriquecidas con sus validaciones (lectura para
/// el flujo del jefe de operaciones).
/// </summary>
/// <remarks>
/// Interfaz estrecha (ISP): los servicios de CRUD y de validaciones dependen
/// de esta familia y no ven las consultas de paradas de los itinerarios.
/// </remarks>
public interface IItinerarioValidacionRepository
{
    /// <summary>
    /// Obtiene un itinerario incluyendo sus validaciones.
    /// </summary>
    /// <param name="id">Identificador del itinerario.</param>
    /// <returns>El itinerario con sus validaciones o <c>null</c> si no existe.</returns>
    Task<Itinerario?> GetByIdWithValidacionesAsync(int id);

    /// <summary>
    /// Obtiene todos los itinerarios incluyendo su última validación.
    /// </summary>
    /// <returns>Itinerarios con la información de su última validación.</returns>
    Task<IEnumerable<Itinerario>> GetAllWithUltimaValidacionAsync();
}
