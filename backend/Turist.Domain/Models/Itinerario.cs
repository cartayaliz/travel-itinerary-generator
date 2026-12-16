using Turist.Domain.Enums;

namespace Turist.Domain.Models;

/// <summary>
/// Itinerario que agrupa paradas, turistas y validaciones.
/// </summary>
public class Itinerario
{
    /// <summary>
    /// Identificador único del itinerario.
    /// </summary>
    public int ItinerarioID { get; set; }

    /// <summary>
    /// Fecha en que se creó el itinerario.
    /// </summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Nombre descriptivo del itinerario.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Identificador del guía responsable.
    /// </summary>
    public int GuiaID { get; set; }

    /// <summary>
    /// Indica si el itinerario fue editado por el guía y requiere revisión del jefe de operaciones.
    /// </summary>
    public bool FueEditadoPorGuia { get; set; } = false;

    /// <summary>
    /// Indica si el itinerario se creó manualmente o de forma automática.
    /// </summary>
    public OrigenItinerario Origen { get; set; }

    /// <summary>
    /// Cantidad total de actividades del itinerario.
    /// </summary>
    public int? CantidadActividades { get; set; }

    /// <summary>
    /// Cantidad de actividades de tipo visita.
    /// </summary>
    public int? ProporcionVisitas { get; set; }

    /// <summary>
    /// Cantidad de actividades de tipo excursión.
    /// </summary>
    public int? ProporcionExcursiones { get; set; }

    /// <summary>
    /// Cantidad de actividades de tipo taller.
    /// </summary>
    public int? ProporcionTalleres { get; set; }

    /// <summary>
    /// Cantidad de categorías distintas cubiertas.
    /// </summary>
    public int? CoberturaCategorias { get; set; }

    // Parámetros originales de generación automática.

    /// <summary>
    /// Cantidad de actividades solicitada al generar automáticamente el itinerario.
    /// </summary>
    public int? CantidadSolicitada { get; set; }

    /// <summary>
    /// Nivel máximo de esfuerzo físico permitido durante la generación.
    /// </summary>
    public NivelEsfuerzo? NivelEsfuerzoMaximo { get; set; }

    /// <summary>
    /// Tipos de actividad permitidos durante la generación automática.
    /// </summary>
    public List<TipoActividad> TiposActividadPermitidos { get; set; } = new();

    /// <summary>
    /// Cantidad mínima de categorías diferentes solicitada.
    /// </summary>
    public int? CoberturaCategoriasMinima { get; set; }

    /// <summary>
    /// Hora de inicio configurada para la generación automática.
    /// </summary>
    public TimeOnly? HoraInicio { get; set; }

    /// <summary>
    /// Horario de cierre configurado para la generación automática.
    /// </summary>
    public TimeOnly? HorarioCierre { get; set; }

    /// <summary>
    /// Guía responsable del itinerario.
    /// </summary>
    public GuiaTuristico Guia { get; set; } = null!;

    /// <summary>
    /// Paquetes a los que pertenece el itinerario.
    /// </summary>
    public List<Itinerario_Paquete> ItinerarioPaquetes { get; set; } = new();

    /// <summary>
    /// Paradas que componen el itinerario, con su orden.
    /// </summary>
    public List<Itinerario_Parada> ItinerarioParadas { get; set; } = new();

    /// <summary>
    /// Turistas asignados al itinerario.
    /// </summary>
    public List<Itinerario_Turista> ItinerarioTuristas { get; set; } = new();

    /// <summary>
    /// Validaciones realizadas sobre el itinerario.
    /// </summary>
    public List<Validacion> Validaciones { get; set; } = new();

    /// <summary>
    /// Solicitudes de modificación asociadas al itinerario.
    /// </summary>
    public List<Modificacion> Modificaciones { get; set; } = new();

    /// <summary>
    /// Visitas registradas en las paradas del itinerario.
    /// </summary>
    public List<Visita> Visitas { get; set; } = new();

    /// <summary>
    /// Valoraciones emitidas sobre el itinerario.
    /// </summary>
    public List<Valoracion> Valoraciones { get; set; } = new();
}
