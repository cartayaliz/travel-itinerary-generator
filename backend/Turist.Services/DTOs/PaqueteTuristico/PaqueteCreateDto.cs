namespace Turist.Services.DTOs.Paquete;

/// <summary>
/// Datos necesarios para crear un paquete turístico.
/// </summary>
/// <param name="Nombre">Nombre comercial del paquete.</param>
/// <param name="Destino">Destino principal del paquete.</param>
public record PaqueteCreateDto(
    string Nombre,
    string Destino
);
