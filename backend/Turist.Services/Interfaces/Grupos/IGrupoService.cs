using Turist.Services.DTOs.Grupo;
using Turist.Services.Interfaces;

namespace Turist.Services.Interfaces.Grupos;

/// <summary>
/// Fachada de gestión de grupos: reúne las operaciones CRUD y los cambios de membresía.
/// </summary>
public interface IGrupoService :
    ICrudService<GrupoResponseDto, GrupoCreateDto>,
    IGrupoCrudService
{
    /// <summary>
    /// Reemplaza la membresía: los seleccionados se incorporan y los omitidos salen.
    /// </summary>
    /// <param name="grupoId">Identificador del grupo a modificar.</param>
    /// <param name="turistaIds">Nueva lista completa de miembros.</param>
    Task ReemplazarMiembrosAsync(int grupoId, List<int> turistaIds);
}
