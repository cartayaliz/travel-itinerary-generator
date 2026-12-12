namespace Turist.Domain.Reportes;

/// <summary>
/// Datos crudos que correlacionan el nivel de esfuerzo con la valoración recibida.
/// </summary>
public class ReporteCorrelacionEsfuerzoValoracion
{
    /// <summary>
    /// Nombre del paquete analizado.
    /// </summary>
    public string NombrePaquete { get; set; } = string.Empty;

    /// <summary>
    /// Nivel de esfuerzo considerado.
    /// </summary>
    public string NivelEsfuerzo { get; set; } = string.Empty;

    /// <summary>
    /// Promedio de las valoraciones recibidas.
    /// </summary>
    public double PromedioValoracion { get; set; }

    /// <summary>
    /// Cantidad de valoraciones consideradas.
    /// </summary>
    public int TotalValoraciones { get; set; }
}
