namespace Turist.Domain.Models;

/// <summary>
/// Relación entre un itinerario y el paquete al que pertenece.
/// </summary>
public class Itinerario_Paquete
{
    /// <summary>
    /// Identificador del itinerario.
    /// </summary>
    public int ItinerarioID { get; set; }

    /// <summary>
    /// Identificador del paquete.
    /// </summary>
    public int PaqueteID { get; set; }

    /// <summary>
    /// Itinerario de la relación.
    /// </summary>
    public Itinerario Itinerario { get; set; } = null!;

    /// <summary>
    /// Paquete de la relación.
    /// </summary>
    public PaqueteTuristico Paquete { get; set; } = null!;
}
