namespace Turist.Services.DTOs.Auth;

/// <summary>
/// Credenciales enviadas por un usuario para iniciar sesión.
/// </summary>
/// <param name="UserName">Nombre de usuario registrado.</param>
/// <param name="Password">Contraseña en texto plano que se validará contra el hash almacenado.</param>
public record LoginDto(
    string UserName,
    string Password
);
