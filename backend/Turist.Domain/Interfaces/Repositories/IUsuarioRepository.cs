using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia comunes para todos los usuarios del sistema.
/// </summary>
public interface IUsuarioRepository
{
    /// <summary>
    /// Obtiene todos los usuarios registrados.
    /// </summary>
    /// <returns>Colección de usuarios; vacía si no hay ninguno.</returns>
    Task<IEnumerable<Usuario>> GetAllAsync();

    /// <summary>
    /// Obtiene un usuario por su identificador.
    /// </summary>
    /// <param name="id">Identificador del usuario.</param>
    /// <returns>El usuario encontrado o <c>null</c> si no existe.</returns>
    Task<Usuario?> GetByIdAsync(int id);

    /// <summary>
    /// Agrega un nuevo usuario y persiste los cambios.
    /// </summary>
    /// <param name="usuario">Usuario a agregar.</param>
    Task AddAsync(Usuario usuario);

    /// <summary>
    /// Actualiza un usuario existente y persiste los cambios.
    /// </summary>
    /// <param name="usuario">Usuario con los valores actualizados.</param>
    Task UpdateAsync(Usuario usuario);

    /// <summary>
    /// Elimina un usuario y persiste los cambios.
    /// </summary>
    /// <param name="usuario">Usuario a eliminar.</param>
    Task DeleteAsync(Usuario usuario);
}
