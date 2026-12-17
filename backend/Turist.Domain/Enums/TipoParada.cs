namespace Turist.Domain.Enums;

/// <summary>
/// Naturaleza de una parada dentro del catálogo turístico.
/// </summary>
public enum TipoParada
{
    /// <summary>
    /// Punto de interés con horario de apertura y cierre.
    /// </summary>
    Atraccion = 1,

    /// <summary>
    /// Actividad con tipo, nivel de esfuerzo, hora de inicio y duración.
    /// </summary>
    Actividad = 2
}
