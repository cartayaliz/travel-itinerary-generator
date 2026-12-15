using Turist.Services.DTOs.Itinerario;

namespace Turist.Services.Interfaces.Itinerarios;

/// <summary>
/// Operaciones CRUD de itinerarios: consulta general, creación, actualización y borrado.
/// Es una de las caras de la fachada <see cref="IItinerarioService"/>.
/// </summary>
/// <remarks>
/// Al actualizar un itinerario con <see cref="ICrudService{ItinerarioResponseDto, ItinerarioCreateDto}.UpdateAsync"/>
/// se marca como editado por el guía y se descartan sus validaciones previas para que el jefe
/// de operaciones lo revise de nuevo.
/// </remarks>
public interface IItinerarioCrudService : ICrudService<ItinerarioResponseDto, ItinerarioCreateDto>
{
}
