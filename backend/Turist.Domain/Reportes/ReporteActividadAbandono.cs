namespace Turist.Domain.Reportes;

/// <summary>
/// Datos crudos de abandono agrupados por actividad, guía y paquete.
/// </summary>
public class ReporteActividadAbandono
{
    /// <summary>
    /// Nombre de la actividad.
    /// </summary>
    public string NombreActividad { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del guía responsable de la actividad.
    /// </summary>
    public string NombreGuia { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del paquete en el que se usa la actividad.
    /// </summary>
    public string NombrePaquete { get; set; } = string.Empty;

    /// <summary>
    /// Proporción de visitas abandonadas respecto del total.
    /// </summary>
    public double TasaAbandono { get; set; }

    /// <summary>
    /// Cantidad total de visitas registradas.
    /// </summary>
    public int TotalVisitas { get; set; }

    /// <summary>
    /// Cantidad de visitas con estado abandonada.
    /// </summary>
    public int VisitasAbandonadas { get; set; }
}
