namespace Turist.Domain.Models;

/// <summary>
/// Relación entre un guía y un paquete turístico autorizado.
/// </summary>
public class Guia_Paquete
{
    /// <summary>
    /// Identificador del guía.
    /// </summary>
    public int GuiaID { get; set; }

    /// <summary>
    /// Identificador del paquete.
    /// </summary>
    public int PaqueteID { get; set; }

    /// <summary>
    /// Guía de la relación.
    /// </summary>
    public GuiaTuristico Guia { get; set; } = null!;

    /// <summary>
    /// Paquete de la relación.
    /// </summary>
    public PaqueteTuristico Paquete { get; set; } = null!;
}
