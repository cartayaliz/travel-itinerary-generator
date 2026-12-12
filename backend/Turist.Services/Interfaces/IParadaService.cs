using Turist.Services.DTOs.Parada;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de gestión de paradas (actividades y atracciones).
/// </summary>
public interface IParadaService : ICrudService<ParadaResponseDto, ParadaCreateDto>
{
}
