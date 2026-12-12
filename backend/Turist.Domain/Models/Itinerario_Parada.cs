namespace Turist.Domain.Models;

/// <summary>
/// Relación entre un itinerario y una parada, con su posición en el recorrido.
/// </summary>
public class Itinerario_Parada
{
    /// <summary>
    /// Identificador del itinerario.
    /// </summary>
    public int ItinerarioID { get; set; }

    /// <summary>
    /// Identificador de la parada.
    /// </summary>
    public int ParadaID { get; set; }

    /// <summary>
    /// Posición de la parada dentro del itinerario, comenzando en 1.
    /// </summary>
    public int Orden { get; set; }

    /// <summary>
    /// Itinerario de la relación.
    /// </summary>
    public Itinerario Itinerario { get; set; } = null!;

    /// <summary>
    /// Parada de la relación.
    /// </summary>
    public Parada Parada { get; set; } = null!;
}
