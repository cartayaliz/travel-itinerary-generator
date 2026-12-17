using Turist.Services.DTOs.Valoracion;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de valoraciones de visitas e itinerarios realizadas por turistas.
/// </summary>
public interface IValoracionService : ICrudService<ValoracionResponseDto, ValoracionCreateDto>
{
    /// <summary>
    /// Registra la valoración de una visita o itinerario por parte de un turista.
    /// </summary>
    /// <param name="dto">Datos de la valoración.</param>
    /// <param name="turistaId">Identificador del turista que valora.</param>
    Task ValorarAsync(ValorarDto dto, int turistaId);

    /// <summary>
    /// Obtiene las valoraciones realizadas por un turista.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns>Valoraciones del turista; vacía si no tiene ninguna.</returns>
    Task<IEnumerable<ValoracionResponseDto>> GetByTuristaIdAsync(int turistaId);
}
