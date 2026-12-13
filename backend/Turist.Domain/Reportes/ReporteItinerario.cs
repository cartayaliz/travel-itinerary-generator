namespace Turist.Domain.Reportes;

/// <summary>
/// Datos crudos de un itinerario generado automáticamente para un paquete.
/// </summary>
public class ReporteItinerario
{
    /// <summary>
    /// Identificador del itinerario.
    /// </summary>
    public int ItinerarioID { get; set; }

    /// <summary>
    /// Nombre del itinerario.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Fecha en que se creó el itinerario.
    /// </summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Nombre del usuario que creó el itinerario.
    /// </summary>
    public string NombreCreador { get; set; } = string.Empty;

    /// <summary>
    /// Cantidad total de actividades; puede ser nula si no se calculó.
    /// </summary>
    public int? CantidadActividades { get; set; }

    /// <summary>
    /// Cantidad de actividades de tipo visita; puede ser nula si no se calculó.
    /// </summary>
    public int? ProporcionVisitas { get; set; }

    /// <summary>
    /// Cantidad de actividades de tipo excursión; puede ser nula si no se calculó.
    /// </summary>
    public int? ProporcionExcursiones { get; set; }

    /// <summary>
    /// Cantidad de actividades de tipo taller; puede ser nula si no se calculó.
    /// </summary>
    public int? ProporcionTalleres { get; set; }

    /// <summary>
    /// Cantidad de categorías distintas cubiertas; puede ser nula si no se calculó.
    /// </summary>
    public int? CoberturaCategorias { get; set; }
}
