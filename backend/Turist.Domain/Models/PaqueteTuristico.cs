namespace Turist.Domain.Models;

/// <summary>
/// Paquete turístico que agrupa categorías, guías, turistas e itinerarios.
/// </summary>
public class PaqueteTuristico
{
    /// <summary>
    /// Identificador único del paquete.
    /// </summary>
    public int PaqueteID { get; set; }

    /// <summary>
    /// Nombre comercial del paquete.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Destino principal del paquete.
    /// </summary>
    public string Destino { get; set; } = string.Empty;

    /// <summary>
    /// Guías autorizados para el paquete.
    /// </summary>
    public List<Guia_Paquete> GuiaPaquetes { get; set; } = new();

    /// <summary>
    /// Categorías incluidas en el paquete.
    /// </summary>
    public List<Paquete_Categoria> PaqueteCategorias { get; set; } = new();

    /// <summary>
    /// Turistas que contrataron el paquete.
    /// </summary>
    public List<Turista_Paquete> TuristaPaquetes { get; set; } = new();

    /// <summary>
    /// Itinerarios asociados al paquete.
    /// </summary>
    public List<Itinerario_Paquete> ItinerarioPaquetes { get; set; } = new();
}
