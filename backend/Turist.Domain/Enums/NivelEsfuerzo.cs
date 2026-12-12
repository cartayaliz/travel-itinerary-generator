namespace Turist.Domain.Enums;

/// <summary>
/// Esfuerzo físico requerido por una actividad, de menor a mayor exigencia.
/// </summary>
public enum NivelEsfuerzo
{
    /// <summary>
    /// Esfuerzo bajo, apto para la mayoría de los turistas.
    /// </summary>
    Bajo = 1,

    /// <summary>
    /// Esfuerzo medio.
    /// </summary>
    Medio = 2,

    /// <summary>
    /// Esfuerzo alto, requiere buena condición física.
    /// </summary>
    Alto = 3
}
