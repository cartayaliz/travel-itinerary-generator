using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para las validaciones de itinerarios.
/// </summary>
public interface IValidacionRepository
{
    /// <summary>
    /// Obtiene todas las validaciones registradas.
    /// </summary>
    /// <returns>Colección de validaciones; vacía si no hay ninguna.</returns>
    Task<IEnumerable<Validacion>> GetAllAsync();

    /// <summary>
    /// Obtiene una validación por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la validación.</param>
    /// <returns>La validación encontrada o <c>null</c> si no existe.</returns>
    Task<Validacion?> GetByIdAsync(int id);

    /// <summary>
    /// Agrega una nueva validación y persiste los cambios.
    /// </summary>
    /// <param name="validacion">Validación a agregar.</param>
    Task AddAsync(Validacion validacion);

    /// <summary>
    /// Actualiza una validación existente y persiste los cambios.
    /// </summary>
    /// <param name="validacion">Validación con los valores actualizados.</param>
    Task UpdateAsync(Validacion validacion);

    /// <summary>
    /// Elimina una validación y persiste los cambios.
    /// </summary>
    /// <param name="validacion">Validación a eliminar.</param>
    Task DeleteAsync(Validacion validacion);

    /// <summary>
    /// Elimina todas las validaciones de un itinerario (p. ej. al volver a
    /// editar el guía, para que quede en estado Pendiente).
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario cuyas validaciones se eliminan.</param>
    Task EliminarValidacionesPorItinerarioIdAsync(int itinerarioId);
}

