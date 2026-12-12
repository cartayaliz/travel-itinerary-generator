namespace Turist.Domain.Enums;

/// <summary>
/// Forma en que se originó un itinerario.
/// </summary>
public enum OrigenItinerario
{
    /// <summary>
    /// El itinerario fue creado manualmente por un usuario.
    /// </summary>
    Manual = 1,

    /// <summary>
    /// El itinerario fue generado automáticamente por la estrategia de planificación.
    /// </summary>
    Automatico = 2
}
