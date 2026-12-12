using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;

namespace Turist.Services.Interfaces;

/// <summary>
/// Estrategia de generación automática de itinerarios.
/// </summary>
public interface IItineraryGenerationStrategy
{
    /// <summary>
    /// Selecciona y ordena las paradas que formarán el itinerario.
    /// </summary>
    /// <param name="dto">Criterios de filtrado y cantidad de paradas.</param>
    /// <returns>Paradas ordenadas para el itinerario.</returns>
    /// <exception cref="InvalidOperationException">
    /// Si no hay paradas registradas o ninguna cumple los criterios.
    /// </exception>
    Task<IEnumerable<Parada>> GenerateAsync(ItineraryGenerationParametersDto dto);
}
