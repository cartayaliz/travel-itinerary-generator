namespace Turist.Services.DTOs.Grupo;

/// <summary>
/// Representación de un grupo devuelta por la API.
/// </summary>
/// <param name="GrupoID">Identificador único del grupo.</param>
/// <param name="Nombre">Nombre visible del grupo.</param>
public record GrupoResponseDto(
    int GrupoID,
    string Nombre
);
