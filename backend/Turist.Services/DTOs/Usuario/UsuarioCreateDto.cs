using Turist.Domain.Enums;

namespace Turist.Services.DTOs.Usuario;

/// <summary>
/// Datos necesarios para crear un usuario con su rol y sus campos opcionales.
/// </summary>
/// <param name="Nombre">Nombre completo del usuario.</param>
/// <param name="UserName">Nombre de usuario único usado para iniciar sesión.</param>
/// <param name="Password">Contraseña en texto plano que se almacenará como hash.</param>
/// <param name="TipoUsuario">Rol que determina los permisos del usuario.</param>
/// <param name="Especialidad">Especialidad del guía; solo aplica al rol <see cref="TipoUsuario.Guia"/>.</param>
/// <param name="Edad">Edad del turista en años; solo aplica al rol <see cref="TipoUsuario.Turista"/>.</param>
/// <param name="GrupoID">Identificador del grupo asignado; solo aplica al rol <see cref="TipoUsuario.Turista"/>.</param>
public record UsuarioCreateDto(
    string Nombre,
    string UserName,
    string Password,
    TipoUsuario TipoUsuario,

    // Campos opcionales (solo si es Guía)
    string? Especialidad,

    // Campos opcionales (solo si es Turista)
    int? Edad,
    int? GrupoID
);
