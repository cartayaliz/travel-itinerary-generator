using Turist.Services.DTOs.Categoria;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de gestión de categorías de paradas.
/// </summary>
public interface ICategoriaService : ICrudService<CategoriaResponseDto, CategoriaCreateDto>
{
}
