using Turist.Services.DTOs.Grupo;

namespace Turist.Services.Interfaces.Grupos;

/// <summary>
/// Operaciones de consulta, creación y actualización de grupos.
/// La eliminación se resuelve mediante la gestión de membresía de la fachada.
/// </summary>
public interface IGrupoCrudService
{
    /// <summary>Obtiene todos los grupos.</summary>
    Task<IEnumerable<GrupoResponseDto>> GetAllAsync();

    /// <summary>Obtiene un grupo por su identificador.</summary>
    /// <param name="id">Identificador del grupo.</param>
    Task<GrupoResponseDto> GetByIdAsync(int id);

    /// <summary>Crea un grupo.</summary>
    /// <param name="dto">Datos del grupo.</param>
    Task CreateAsync(GrupoCreateDto dto);

    /// <summary>Actualiza los datos de un grupo existente.</summary>
    /// <param name="id">Identificador del grupo.</param>
    /// <param name="dto">Nuevos datos del grupo.</param>
    Task UpdateAsync(int id, GrupoCreateDto dto);
}
