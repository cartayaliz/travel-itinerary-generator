using Turist.Domain.Enums;

namespace Turist.Domain.Models;

/// <summary>
/// Parada de tipo actividad, con su clasificación, esfuerzo y duración.
/// </summary>
public class Actividad : Parada
{
    /// <summary>
    /// Tipo de actividad: visita, excursión o taller.
    /// </summary>
    public TipoActividad Tipo { get; set; }

    /// <summary>
    /// Esfuerzo físico requerido por la actividad.
    /// </summary>
    public NivelEsfuerzo NivelEsfuerzo { get; set; }

    /// <summary>
    /// Hora del día en que comienza la actividad.
    /// </summary>
    public TimeOnly HoraInicio { get; set; }

    /// <summary>
    /// Duración de la actividad en minutos.
    /// </summary>
    public int DuracionMinutos { get; set; }
}
