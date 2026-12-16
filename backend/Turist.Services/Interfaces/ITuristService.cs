using Turist.Services.DTOs.Usuario.Turista;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de gestión de turistas y sus paquetes contratados.
/// </summary>
public interface ITuristaService : ICrudService<TuristaResponseDto, TuristaCreateDto>
{
    /// <summary>
    /// Asigna paquetes a un turista, validando la autorización del guía.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <param name="paquetes">Paquetes a asignar.</param>
    /// <param name="guiaId">Identificador del guía que realiza la asignación.</param>
    Task AsignarPaquetesAsync(
        int turistaId,
        List<AsignarPaqueteATuristaDto> paquetes,
        int guiaId);

    Task<int> ObtenerIdPorUserNameAsync(string userName);
}
