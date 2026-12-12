namespace Turist.Domain.Reportes;

/// <summary>
/// Datos crudos de satisfacción agrupada por actividad y nivel de esfuerzo.
/// </summary>
public class ReporteSatisfaccion
{
    /// <summary>
    /// Nombre de la actividad.
    /// </summary>
    public string NombreActividad { get; set; } = string.Empty;

    /// <summary>
    /// Nivel de esfuerzo de la actividad.
    /// </summary>
    public string Esfuerzo { get; set; } = string.Empty;

    /// <summary>
    /// Promedio de las valoraciones recibidas.
    /// </summary>
    public double Promedio { get; set; }

    /// <summary>
    /// Cantidad de valoraciones consideradas.
    /// </summary>
    public int Total { get; set; }
}
