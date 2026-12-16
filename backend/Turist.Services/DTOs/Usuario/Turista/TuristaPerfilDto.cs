namespace Turist.Services.DTOs.Usuario.Turista;

/// <summary>Compañero del grupo de viaje visible para el turista autenticado.</summary>
public record TuristaGrupoMiembroDto(int UsuarioID, string Nombre, string UserName);

/// <summary>Perfil del turista autenticado, con el grupo y sus integrantes.</summary>
public record TuristaPerfilDto(
    int UsuarioID,
    string Nombre,
    string UserName,
    int Edad,
    int? GrupoID,
    string? GrupoNombre,
    IReadOnlyList<TuristaGrupoMiembroDto> CompanerosDeGrupo
);