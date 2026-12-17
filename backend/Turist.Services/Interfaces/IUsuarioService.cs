using Turist.Services.DTOs.Usuario;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de consulta y administración de usuarios.
/// </summary>
public interface IUsuarioService
{
    /// <summary>
    /// Obtiene todos los usuarios registrados.
    /// </summary>
    /// <returns>Colección de usuarios; vacía si no hay ninguno.</returns>
    Task<IEnumerable<UsuarioResponseDto>> GetAllAsync();

    /// <summary>
    /// Obtiene un usuario por su identificador.
    /// </summary>
    /// <param name="id">Identificador del usuario.</param>
    /// <returns>El usuario encontrado.</returns>
    /// <exception cref="Exception">Si el usuario no existe.</exception>
    Task<UsuarioResponseDto> GetByIdAsync(int id);

    /// <summary>
    /// Elimina un usuario existente.
    /// </summary>
    /// <param name="id">Identificador del usuario.</param>
    /// <exception cref="Exception">Si el usuario no existe.</exception>
    Task DeleteAsync(int id);
}
