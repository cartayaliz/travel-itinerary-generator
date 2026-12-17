namespace Turist.Domain.Reportes;

/// <summary>
/// Datos crudos para comparar paquetes turísticos entre sí.
/// </summary>
public class ReporteComparacionInterPaquete
{
    /// <summary>
    /// Nombre del paquete.
    /// </summary>
    public string Paquete { get; set; } = string.Empty;

    /// <summary>
    /// Cantidad de itinerarios del paquete.
    /// </summary>
    public int TotalItinerarios { get; set; }

    /// <summary>
    /// Cantidad total de paradas incluidas en los itinerarios del paquete.
    /// </summary>
    public int TotalParadas { get; set; }

    /// <summary>
    /// Conteo de paradas agrupadas por nombre de categoría.
    /// </summary>
    public Dictionary<string, int> DistribucionCategorias { get; set; } = new();

    /// <summary>
    /// Conteo de paradas agrupadas por nivel de esfuerzo.
    /// </summary>
    public Dictionary<string, int> DistribucionEsfuerzo { get; set; } = new();
}
