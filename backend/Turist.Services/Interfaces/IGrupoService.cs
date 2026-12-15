using Turist.Services.DTOs.Grupo;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de gestión de grupos de turistas.
/// </summary>
public interface IGrupoService : ICrudService<GrupoResponseDto, GrupoCreateDto>
{
    /// <summary>
    /// Reemplaza los miembros del grupo: los turistas indicados pasan a
    /// pertenecer a él (aunque estuvieran en otro) y los actuales que no
    /// aparezcan quedan sin grupo.
    /// </summary>
    /// <param name="grupoId">Identificador del grupo a reemplazar.</param>
    /// <param name="turistaIds">Nueva lista completa de miembros.</param>
    /// <exception cref="Exceptions.EntidadNoEncontradaException">
    /// Si el grupo o alguno de los turistas indicados no existe.
    /// </exception>
    Task ReemplazarMiembrosAsync(int grupoId, List<int> turistaIds);
}
