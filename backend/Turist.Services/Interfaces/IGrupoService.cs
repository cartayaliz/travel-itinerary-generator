using Turist.Services.DTOs.Grupo;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de gestión de grupos de turistas.
/// </summary>
public interface IGrupoService : ICrudService<GrupoResponseDto, GrupoCreateDto>
{
}
