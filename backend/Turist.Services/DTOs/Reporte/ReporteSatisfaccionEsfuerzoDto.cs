namespace Turist.Services.DTOs.Reporte;

/// <summary>
/// Fila del reporte de satisfacción agrupada por nivel de esfuerzo.
/// </summary>
/// <param name="NombreActividad">Nombre de la actividad.</param>
/// <param name="NivelEsfuerzo">Nivel de esfuerzo de la actividad.</param>
/// <param name="PromedioValoracion">Promedio de las valoraciones recibidas.</param>
/// <param name="TotalValoraciones">Cantidad de valoraciones consideradas.</param>
public record ReporteSatisfaccionEsfuerzoDto(
    string NombreActividad,
    string NivelEsfuerzo,
    double PromedioValoracion,
    int TotalValoraciones
);
