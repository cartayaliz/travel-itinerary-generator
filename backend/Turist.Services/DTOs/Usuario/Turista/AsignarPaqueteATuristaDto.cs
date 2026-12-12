namespace Turist.Services.DTOs.Usuario.Turista;

/// <summary>
/// Referencia a un paquete turístico que se asignará a un turista.
/// </summary>
/// <param name="PaqueteID">Identificador del paquete turístico.</param>
public record AsignarPaqueteATuristaDto(
    int PaqueteID
);
