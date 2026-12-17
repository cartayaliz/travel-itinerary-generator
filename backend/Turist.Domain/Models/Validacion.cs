using Turist.Domain.Enums;

namespace Turist.Domain.Models;

/// <summary>
/// Validación de un itinerario por parte de un jefe de operaciones.
/// </summary>
public class Validacion
{
    /// <summary>
    /// Identificador único de la validación.
    /// </summary>
    public int ValidacionID { get; set; }

    /// <summary>
    /// Resultado de la validación.
    /// </summary>
    public EstadoValidacion Estado { get; set; }

    /// <summary>
    /// Fecha y hora en que se realizó la validación.
    /// </summary>
    public DateTime FechaValidacion { get; set; }

    /// <summary>
    /// Observaciones que justifican el resultado.
    /// </summary>
    public string Observaciones { get; set; } = string.Empty;

    /// <summary>
    /// Identificador del itinerario validado.
    /// </summary>
    public int ItinerarioID { get; set; }

    /// <summary>
    /// Identificador del jefe de operaciones que valida.
    /// </summary>
    public int JefeID { get; set; }

    /// <summary>
    /// Itinerario validado.
    /// </summary>
    public Itinerario Itinerario { get; set; } = null!;

    /// <summary>
    /// Jefe de operaciones que realizó la validación.
    /// </summary>
    public JefeOperaciones Jefe { get; set; } = null!;
}
