using Turist.Services.DTOs.Itinerario;

namespace Turist.Services.Interfaces.Itinerarios;

/// <summary>
/// Operaciones CRUD de itinerarios: consulta general, creación, actualización y borrado.
/// Es una de las caras de la fachada <see cref="IItinerarioService"/>.
/// </summary>
public interface IItinerarioCrudService : ICrudService<ItinerarioResponseDto, ItinerarioCreateDto>
{
}
