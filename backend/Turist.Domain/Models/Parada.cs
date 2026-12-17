namespace Turist.Domain.Models;

/// <summary>
/// Datos comunes a toda parada del catálogo, sea atracción o actividad.
/// </summary>
public abstract class Parada
{
    /// <summary>
    /// Identificador único de la parada.
    /// </summary>
    public int ParadaID { get; set; }

    /// <summary>
    /// Nombre de la parada.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Latitud geográfica en grados decimales.
    /// </summary>
    public double Latitud { get; set; }

    /// <summary>
    /// Longitud geográfica en grados decimales.
    /// </summary>
    public double Longitud { get; set; }

    /// <summary>
    /// Identificador de la categoría a la que pertenece.
    /// </summary>
    public int CategoriaID { get; set; }

    /// <summary>
    /// Identificador del guía responsable.
    /// </summary>
    public int GuiaID { get; set; }

    /// <summary>
    /// Categoría a la que pertenece la parada.
    /// </summary>
    public Categoria Categoria { get; set; } = null!;

    /// <summary>
    /// Guía responsable de la parada.
    /// </summary>
    public GuiaTuristico Guia { get; set; } = null!;

    /// <summary>
    /// Relaciones entre esta parada y los itinerarios que la incluyen.
    /// </summary>
    public List<Itinerario_Parada> ItinerarioParadas { get; set; } = new();

    /// <summary>
    /// Visitas registradas en esta parada.
    /// </summary>
    public List<Visita> Visitas { get; set; } = new();
}
