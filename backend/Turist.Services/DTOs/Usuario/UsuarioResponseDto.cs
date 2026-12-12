using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Usuario;

/// <summary>
/// Representación de un usuario devuelta por la API.
/// </summary>
/// <param name="UsuarioID">Identificador único del usuario.</param>
/// <param name="Nombre">Nombre completo del usuario.</param>
/// <param name="UserName">Nombre de usuario usado para iniciar sesión.</param>
/// <param name="TipoUsuario">Rol del usuario dentro del sistema.</param>
public record UsuarioResponseDto(
    int UsuarioID,
    string Nombre,
    string UserName,
    TipoUsuario TipoUsuario
);
