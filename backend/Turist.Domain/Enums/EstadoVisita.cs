namespace Turist.Domain.Enums;

/// <summary>
/// Estado final de la visita de un turista a una parada.
/// </summary>
public enum EstadoVisita
{
    /// <summary>
    /// El turista completó la visita.
    /// </summary>
    Completada = 1,

    /// <summary>
    /// El turista abandonó la visita antes de completarla.
    /// </summary>
    Abandonada = 2
}
