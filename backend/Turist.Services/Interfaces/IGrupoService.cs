using Turist.Services.DTOs.Grupo;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de gestión de grupos de turistas.
/// </summary>
public interface IGrupoService : ICrudService<GrupoResponseDto, GrupoCreateDto>
{
    /// <summary>
    /// Reemplaza la membresía: los seleccionados se incorporan (trasladándose
    /// desde otro grupo si corresponde) y los omitidos salen.
    /// </summary>
    /// <param name="grupoId">Identificador del grupo a reemplazar.</param>
    /// <param name="turistaIds">Nueva lista completa de miembros.</param>
    /// <exception cref="Exceptions.EntidadNoEncontradaException">
    /// Si el grupo o alguno de los turistas indicados no existe.
    /// </exception>
    Task ReemplazarMiembrosAsync(int grupoId, List<int> turistaIds);
}
