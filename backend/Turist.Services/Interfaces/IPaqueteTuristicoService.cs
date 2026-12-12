using Turist.Services.DTOs.Paquete;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de gestión de paquetes turísticos y sus categorías.
/// </summary>
public interface IPaqueteTuristicoService : ICrudService<PaqueteResponseDto, PaqueteCreateDto>
{
    /// <summary>
    /// Reemplaza las categorías asociadas a un paquete.
    /// </summary>
    /// <param name="paqueteId">Identificador del paquete.</param>
    /// <param name="categoriasIds">Identificadores de las categorías a asignar.</param>
    Task AsignarCategoriasAsync(int paqueteId, List<int> categoriasIds);
}
