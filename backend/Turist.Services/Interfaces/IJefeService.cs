using Turist.Services.DTOs.Usuario.Jefe;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de gestión de jefes de operaciones.
/// </summary>
public interface IJefeService : ICrudService<JefeResponseDto, JefeCreateDto>
{
}
