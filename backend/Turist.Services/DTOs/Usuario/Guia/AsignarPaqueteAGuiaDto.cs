namespace Turist.Services.DTOs.Usuario.Guia;

/// <summary>
/// Referencia a un paquete turístico que se autorizará a un guía.
/// </summary>
/// <param name="PaqueteID">Identificador del paquete turístico.</param>
public record AsignarPaqueteAGuiaDto(
    int PaqueteID
);
