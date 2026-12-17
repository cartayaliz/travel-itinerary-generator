namespace Turist.Services.DTOs.Itinerario;

/// <summary>
/// Referencia a un paquete turístico que se asignará a un itinerario.
/// </summary>
/// <param name="PaqueteID">Identificador del paquete turístico.</param>
public record AsignarPaqueteAItinerarioDto(
    int PaqueteID
);
