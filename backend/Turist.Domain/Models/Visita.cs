using Turist.Domain.Enums;

namespace Turist.Domain.Models;

/// <summary>
/// Visita de un turista a una parada de un itinerario.
/// </summary>
public class Visita
{
    /// <summary>
    /// Identificador único de la visita.
    /// </summary>
    public int VisitaID { get; set; }

    /// <summary>
    /// Fecha y hora en que se realizó la visita.
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Identificador del itinerario visitado.
    /// </summary>
    public int ItinerarioID { get; set; }

    /// <summary>
    /// Identificador del turista que realizó la visita.
    /// </summary>
    public int TuristaID { get; set; }

    /// <summary>
    /// Identificador de la parada visitada.
    /// </summary>
    public int ParadaID { get; set; }

    /// <summary>
    /// Estado final de la visita.
    /// </summary>
    public EstadoVisita Estado { get; set; }

    /// <summary>
    /// Itinerario en el que ocurrió la visita.
    /// </summary>
    public Itinerario Itinerario { get; set; } = null!;

    /// <summary>
    /// Turista que realizó la visita.
    /// </summary>
    public Turista Turista { get; set; } = null!;

    /// <summary>
    /// Parada visitada.
    /// </summary>
    public Parada Parada { get; set; } = null!;

    /// <summary>
    /// Valoración asociada a la visita, si existe.
    /// </summary>
    public Valoracion? Valoracion { get; set; }
}
