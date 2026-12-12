namespace Turist.Services.DTOs.Reporte;

/// <summary>
/// Fila del reporte comparativo entre paquetes turísticos.
/// </summary>
/// <param name="NombrePaquete">Nombre del paquete.</param>
/// <param name="TotalItinerarios">Cantidad de itinerarios del paquete.</param>
/// <param name="TotalParadas">Cantidad total de paradas incluidas.</param>
/// <param name="DistribucionCategorias">Conteo de paradas por categoría.</param>
/// <param name="DistribucionEsfuerzo">Conteo de paradas por nivel de esfuerzo.</param>
public record ReporteComparacionPaquetesDto(
    string NombrePaquete,
    int TotalItinerarios,
    int TotalParadas,
    Dictionary<string, int> DistribucionCategorias,
    Dictionary<string, int> DistribucionEsfuerzo
);
