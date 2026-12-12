namespace Turist.Services.DTOs.Paquete;

/// <summary>
/// Representación de un paquete turístico devuelta por la API.
/// </summary>
/// <param name="PaqueteID">Identificador único del paquete.</param>
/// <param name="Nombre">Nombre comercial del paquete.</param>
/// <param name="Destino">Destino principal del paquete.</param>
public record PaqueteResponseDto(
    int PaqueteID,
    string Nombre,
    string Destino
);
