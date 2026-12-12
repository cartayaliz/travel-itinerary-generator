using Turist.Domain.Enums;

namespace Turist.Domain.Models;

/// <summary>
/// Solicitud de modificación de un itinerario realizada por un turista.
/// </summary>
public class Modificacion
{
    /// <summary>
    /// Identificador único de la solicitud.
    /// </summary>
    public int ModificacionID { get; set; }

    /// <summary>
    /// Fecha y hora en que se registró la solicitud.
    /// </summary>
    public DateTime FechaSolicitud { get; set; }

    /// <summary>
    /// Fecha y hora de la respuesta; nula mientras esté pendiente.
    /// </summary>
    public DateTime? FechaRespuesta { get; set; }

    /// <summary>
    /// Estado actual de la solicitud.
    /// </summary>
    public EstadoModificacion Estado { get; set; }

    /// <summary>
    /// Detalle o resultado de la gestión; puede ser nulo.
    /// </summary>
    public string? Resultado { get; set; }

    /// <summary>
    /// Identificador del itinerario afectado.
    /// </summary>
    public int ItinerarioID { get; set; }

    /// <summary>
    /// Identificador del turista que solicita el cambio.
    /// </summary>
    public int TuristaID { get; set; }

    /// <summary>
    /// Identificador del guía de apoyo; puede ser nulo.
    /// </summary>
    public int? GuiaID { get; set; }

    /// <summary>
    /// Itinerario afectado por la solicitud.
    /// </summary>
    public Itinerario Itinerario { get; set; } = null!;

    /// <summary>
    /// Turista que solicita el cambio.
    /// </summary>
    public Turista Turista { get; set; } = null!;

    /// <summary>
    /// Guía de apoyo que atiende la solicitud; puede ser nulo.
    /// </summary>
    public GuiaTuristico? Guia { get; set; }
}
