namespace Turist.Domain.Models;

/// <summary>
/// Usuario con rol de turista que participa en los itinerarios.
/// </summary>
public class Turista : Usuario
{
    /// <summary>
    /// Edad del turista en años.
    /// </summary>
    public int Edad { get; set; }

    /// <summary>
    /// Identificador del grupo al que pertenece; puede ser nulo.
    /// </summary>
    public int? GrupoID { get; set; }

    /// <summary>
    /// Grupo al que pertenece el turista; puede ser nulo.
    /// </summary>
    public Grupo? Grupo { get; set; } = null!;

    /// <summary>
    /// Paquetes turísticos contratados por el turista.
    /// </summary>
    public List<Turista_Paquete> TuristaPaquetes { get; set; } = new();

    /// <summary>
    /// Itinerarios en los que participa el turista.
    /// </summary>
    public List<Itinerario_Turista> ItinerarioTuristas { get; set; } = new();

    /// <summary>
    /// Visitas realizadas por el turista.
    /// </summary>
    public List<Visita> Visitas { get; set; } = new();

    /// <summary>
    /// Valoraciones emitidas por el turista.
    /// </summary>
    public List<Valoracion> Valoraciones { get; set; } = new();

    /// <summary>
    /// Solicitudes de modificación realizadas por el turista.
    /// </summary>
    public List<Modificacion> Modificaciones { get; set; } = new();
}
