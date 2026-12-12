namespace Turist.Services.DTOs.Usuario.Turista;

/// <summary>
/// Representación de un turista devuelta por la API.
/// </summary>
/// <param name="UsuarioID">Identificador único del turista.</param>
/// <param name="Nombre">Nombre completo del turista.</param>
/// <param name="UserName">Nombre de usuario usado para iniciar sesión.</param>
/// <param name="Edad">Edad del turista en años.</param>
/// <param name="GrupoID">Identificador del grupo al que pertenece; puede ser nulo.</param>
public record TuristaResponseDto(
    int UsuarioID,
    string Nombre,
    string UserName,
    int Edad,
    int? GrupoID
);
