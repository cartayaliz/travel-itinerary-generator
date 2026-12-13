using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;

namespace Turist.Services.Interfaces.Itinerarios;

/// <summary>
/// Generación automática de itinerarios a partir de criterios de búsqueda.
/// Es una de las caras de la fachada <see cref="IItinerarioService"/>.
/// </summary>
public interface IItinerarioGeneracionService
{
    /// <summary>
    /// Genera automáticamente un itinerario a partir de los criterios indicados.
    /// </summary>
    /// <param name="dto">Filtros y cantidad de paradas deseadas.</param>
    /// <returns>El itinerario generado y persistido.</returns>
    /// <exception cref="ArgumentException">Si la cantidad total no es mayor que cero.</exception>
    /// <exception cref="InvalidOperationException">
    /// Si no hay paradas registradas o ninguna cumple los criterios.
    /// </exception>
    Task<Itinerario> GenerarItinerarioAutomaticoAsync(ItineraryGenerationParametersDto dto);
}
