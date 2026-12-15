namespace Turist.Services.DTOs.Usuario.Turista;

/// <summary>
/// Perfil del turista autenticado, incluido su grupo de viaje.
/// </summary>
/// <param name="UsuarioID">Identificador único del turista.</param>
/// <param name="Nombre">Nombre completo del turista.</param>
/// <param name="UserName">Nombre de usuario usado para iniciar sesión.</param>
/// <param name="Edad">Edad del turista en años.</param>
/// <param name="GrupoID">Identificador del grupo al que pertenece; puede ser nulo.</param>
/// <param name="GrupoNombre">Nombre visible del grupo; nulo si no pertenece a ninguno.</param>
public record TuristaPerfilDto(
    int UsuarioID,
    string Nombre,
    string UserName,
    int Edad,
    int? GrupoID,
    string? GrupoNombre
);
