namespace Turist.Domain.Models;

/// <summary>
/// Datos comunes a todos los usuarios del sistema.
/// </summary>
public abstract class Usuario
{
    /// <summary>
    /// Identificador único del usuario.
    /// </summary>
    public int UsuarioID { get; set; }

    /// <summary>
    /// Nombre completo del usuario.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Nombre de usuario único usado para iniciar sesión.
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Hash de la contraseña; nunca se almacena en texto plano.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;
}
