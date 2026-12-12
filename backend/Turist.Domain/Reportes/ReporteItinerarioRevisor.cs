namespace Turist.Domain.Reportes;

/// <summary>
/// Datos crudos de los itinerarios validados por un jefe de operaciones.
/// </summary>
public class ReporteItinerarioRevisor
{
    /// <summary>
    /// Identificador del itinerario.
    /// </summary>
    public int ItinerarioID { get; set; }

    /// <summary>
    /// Nombre del itinerario.
    /// </summary>
    public string NombreItinerario { get; set; } = string.Empty;

    /// <summary>
    /// Fecha en que se creó el itinerario.
    /// </summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Fecha en que se realizó la validación.
    /// </summary>
    public DateTime FechaValidacion { get; set; }

    /// <summary>
    /// Observaciones registradas durante la validación.
    /// </summary>
    public string Observaciones { get; set; } = string.Empty;

    /// <summary>
    /// Resultado de la validación.
    /// </summary>
    public string EstadoValidacion { get; set; } = string.Empty;
}
