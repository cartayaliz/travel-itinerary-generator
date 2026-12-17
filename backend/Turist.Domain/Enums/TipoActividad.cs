namespace Turist.Domain.Enums;

/// <summary>
/// Tipo de actividad que puede realizar un turista durante su recorrido.
/// </summary>
public enum TipoActividad
{
    /// <summary>
    /// Visita guiada a un punto de interés.
    /// </summary>
    Visita = 1,

    /// <summary>
    /// Excursión fuera del recorrido habitual.
    /// </summary>
    Excursion = 2,

    /// <summary>
    /// Taller participativo.
    /// </summary>
    Taller = 3
}
