namespace Turist.Domain.Models;

/// <summary>
/// Relación entre un itinerario y un turista, con la fecha de incorporación.
/// </summary>
public class Itinerario_Turista
{
    /// <summary>
    /// Identificador del itinerario.
    /// </summary>
    public int ItinerarioID { get; set; }

    /// <summary>
    /// Identificador del turista.
    /// </summary>
    public int TuristaID { get; set; }

    /// <summary>
    /// Fecha y hora en que el turista se incorporó al itinerario.
    /// </summary>
    public DateTime FechaAsignacion { get; set; }

    /// <summary>
    /// Itinerario de la relación.
    /// </summary>
    public Itinerario Itinerario { get; set; } = null!;

    /// <summary>
    /// Turista de la relación.
    /// </summary>
    public Turista Turista { get; set; } = null!;
}
