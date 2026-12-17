using Turist.Services.DTOs.Usuario.Turista;
using Turist.Services.Exceptions;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de gestión de turistas y sus paquetes contratados.
/// </summary>
public interface ITuristaService : ICrudService<TuristaResponseDto, TuristaCreateDto>
{
    /// <summary>
    /// Obtiene el perfil del turista autenticado, con su grupo de viaje.
    /// </summary>
    /// <param name="turistaId">Identificador del turista autenticado.</param>
    /// <returns>Perfil del turista; el grupo puede ser nulo.</returns>
    /// <exception cref="EntidadNoEncontradaException">
    /// Si el usuario no es un turista o no existe.
    /// </exception>
    Task<TuristaPerfilDto> GetPerfilAsync(int turistaId);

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

    /// <summary>
    /// Obtiene el identificador de un turista a partir de su nombre de usuario.
    /// </summary>
    /// <param name="userName">Nombre de usuario del turista.</param>
    /// <returns>Identificador del turista.</returns>
    Task<int> ObtenerIdPorUserNameAsync(string userName);
}
