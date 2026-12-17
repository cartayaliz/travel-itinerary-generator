namespace Turist.Services.DTOs.Grupo;

/// <summary>
/// Miembros que deben quedar en un grupo tras un reemplazo completo
/// (los que falten quedan sin grupo y los indicados se mueven a este).
/// </summary>
/// <param name="TuristaIds">Identificadores de los turistas del grupo.</param>
public record GrupoMiembrosDto(
    List<int> TuristaIds
);
