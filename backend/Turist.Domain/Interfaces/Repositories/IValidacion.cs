using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para las validaciones de itinerarios.
/// </summary>
public interface IValidacionRepository : ICrudRepository<Validacion>
{
    /// <summary>
    /// Elimina todas las validaciones de un itinerario (p. ej. al volver a
    /// editar el guía, para que quede en estado EnRevision).
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario cuyas validaciones se eliminan.</param>
    Task EliminarValidacionesPorItinerarioIdAsync(int itinerarioId);
    /// <summary>
    /// Obtiene el nombre de usuario de un jefe de operaciones.
    /// </summary>
    /// <param name="jefeId">Identificador del jefe de operaciones.</param>
    /// <returns>El nombre de usuario o null si no existe.</returns>
    Task<string?> ObtenerUserNameJefeAsync(int jefeId);
}

