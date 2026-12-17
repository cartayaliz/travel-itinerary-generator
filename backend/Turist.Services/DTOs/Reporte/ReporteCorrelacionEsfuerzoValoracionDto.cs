namespace Turist.Services.DTOs.Reporte;

/// <summary>
/// Fila del reporte de correlación entre nivel de esfuerzo y valoración.
/// </summary>
/// <param name="NombrePaquete">Nombre del paquete analizado.</param>
/// <param name="NivelEsfuerzo">Nivel de esfuerzo considerado.</param>
/// <param name="PromedioValoracion">Promedio de valoraciones redondeado a dos decimales.</param>
/// <param name="TotalValoraciones">Cantidad de valoraciones consideradas.</param>
public record ReporteCorrelacionEsfuerzoValoracionDto(
    string NombrePaquete,
    string NivelEsfuerzo,
    double PromedioValoracion,
    int TotalValoraciones
);
