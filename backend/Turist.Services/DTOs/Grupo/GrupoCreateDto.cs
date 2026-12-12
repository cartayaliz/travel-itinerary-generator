namespace Turist.Services.DTOs.Grupo;

/// <summary>
/// Datos necesarios para crear un grupo de turistas.
/// </summary>
/// <param name="Nombre">Nombre visible del grupo.</param>
public record GrupoCreateDto(
    string Nombre
);
