namespace Turist.Domain.Models;

/// <summary>
/// Parada de tipo atracción, con su horario de apertura y cierre.
/// </summary>
public class Atraccion : Parada
{
    /// <summary>
    /// Hora de apertura; puede ser nula si no está definida.
    /// </summary>
    public TimeOnly? HorarioApertura { get; set; }

    /// <summary>
    /// Hora de cierre; puede ser nula si no está definida.
    /// </summary>
    public TimeOnly? HorarioCierre { get; set; }
}
