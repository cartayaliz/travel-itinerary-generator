namespace Turist.Domain.Models;

/// <summary>
/// Relación entre un turista y un paquete turístico contratado.
/// </summary>
public class Turista_Paquete
{
    /// <summary>
    /// Identificador del turista.
    /// </summary>
    public int TuristaID { get; set; }

    /// <summary>
    /// Identificador del paquete.
    /// </summary>
    public int PaqueteID { get; set; }

    /// <summary>
    /// Turista de la relación.
    /// </summary>
    public Turista Turista { get; set; } = null!;

    /// <summary>
    /// Paquete de la relación.
    /// </summary>
    public PaqueteTuristico Paquete { get; set; } = null!;
}
