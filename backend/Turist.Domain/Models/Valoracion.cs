namespace Turist.Domain.Models;

/// <summary>
/// Valoración emitida por un turista sobre un itinerario o una visita.
/// </summary>
public class Valoracion
{
    /// <summary>
    /// Identificador único de la valoración.
    /// </summary>
    public int ValoracionID { get; set; }

    /// <summary>
    /// Comentario libre del turista.
    /// </summary>
    public string Comentario { get; set; } = string.Empty;

    /// <summary>
    /// Fecha y hora en que se realizó la valoración.
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Puntuación entera entre 1 y 5.
    /// </summary>
    public int Puntuacion { get; set; }

    /// <summary>
    /// Identificador del turista que valora.
    /// </summary>
    public int TuristaID { get; set; }

    /// <summary>
    /// Itinerario valorado; mutuamente excluyente con <see cref="VisitaID"/>.
    /// </summary>
    public int? ItinerarioID { get; set; }

    /// <summary>
    /// Visita valorada; mutuamente excluyente con <see cref="ItinerarioID"/>.
    /// </summary>
    public int? VisitaID { get; set; }

    /// <summary>
    /// Turista que emitió la valoración.
    /// </summary>
    public Turista Turista { get; set; } = null!;

    /// <summary>
    /// Itinerario valorado, si la valoración es de un itinerario.
    /// </summary>
    public Itinerario? Itinerario { get; set; } = null!;

    /// <summary>
    /// Visita valorada, si la valoración es de una visita.
    /// </summary>
    public Visita? Visita { get; set; }
}
