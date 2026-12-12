using Turist.Services.DTOs.Usuario.Guia;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de gestión de guías turísticos y sus paquetes autorizados.
/// </summary>
public interface IGuiaService : ICrudService<GuiaResponseDto, GuiaCreateDto>
{
    /// <summary>
    /// Asigna los paquetes para los que un guía queda autorizado.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    /// <param name="paquetes">Paquetes a autorizar.</param>
    Task AsignarPaquetesAutorizadosAsync(int guiaId, List<AsignarPaqueteAGuiaDto> paquetes);
}
