namespace Turist.Services.DTOs.Usuario.Jefe;

/// <summary>
/// Representación de un jefe de operaciones devuelta por la API.
/// </summary>
/// <param name="UsuarioID">Identificador único del jefe de operaciones.</param>
/// <param name="Nombre">Nombre completo del jefe de operaciones.</param>
/// <param name="UserName">Nombre de usuario usado para iniciar sesión.</param>
public record JefeResponseDto(
    int UsuarioID,
    string Nombre,
    string UserName
);
