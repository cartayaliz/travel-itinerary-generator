using Turist.Domain.Enums;

namespace Turist.Domain.Reportes;

/// <summary>
/// Datos crudos de un itinerario generado automáticamente para un paquete.
/// </summary>
public class ReporteItinerario
{
    /// <summary>Identificador del itinerario.</summary>
    public int ItinerarioID { get; set; }

    /// <summary>Nombre del itinerario.</summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Fecha en que se creó el itinerario.</summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>Nombre del usuario que creó el itinerario.</summary>
    public string NombreCreador { get; set; } = string.Empty;

    /// <summary>Cantidad total de actividades; puede ser nula si no se calculó.</summary>
    public int? CantidadActividades { get; set; }

    /// <summary>Cantidad de actividades de tipo visita.</summary>
    public int? ProporcionVisitas { get; set; }

    /// <summary>Cantidad de actividades de tipo excursión.</summary>
    public int? ProporcionExcursiones { get; set; }

    /// <summary>Cantidad de actividades de tipo taller.</summary>
    public int? ProporcionTalleres { get; set; }

    /// <summary>Cantidad de categorías distintas cubiertas.</summary>
    public int? CoberturaCategorias { get; set; }

    /// <summary>Cantidad de actividades solicitadas originalmente.</summary>
    public int? CantidadSolicitada { get; set; }

    /// <summary>Nivel máximo de esfuerzo solicitado.</summary>
    public NivelEsfuerzo? NivelEsfuerzoMaximo { get; set; }

    /// <summary>Tipos de actividad permitidos originalmente.</summary>
    public List<TipoActividad> TiposActividadPermitidos { get; set; } = new();

    /// <summary>Cobertura mínima de categorías solicitada.</summary>
    public int? CoberturaCategoriasMinima { get; set; }

    /// <summary>Hora de inicio solicitada.</summary>
    public TimeOnly? HoraInicio { get; set; }

    /// <summary>Horario de cierre solicitado.</summary>
    public TimeOnly? HorarioCierre { get; set; }
}
