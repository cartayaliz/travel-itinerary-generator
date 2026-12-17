namespace Turist.Services.DTOs.Usuario.Jefe;

/// <summary>
/// Datos necesarios para registrar un jefe de operaciones.
/// </summary>
/// <param name="Nombre">Nombre completo del jefe de operaciones.</param>
/// <param name="UserName">Nombre de usuario único usado para iniciar sesión.</param>
/// <param name="Password">Contraseña en texto plano que se almacenará como hash.</param>
public record JefeCreateDto(
    string Nombre,
    string UserName,
    string Password
);
