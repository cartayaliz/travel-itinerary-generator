namespace Turist.Domain.Enums;

/// <summary>
/// Resultado de la validación de un itinerario por parte de un jefe de operaciones.
/// </summary>
public enum EstadoValidacion
{
    /// <summary>
    /// El itinerario fue aprobado.
    /// </summary>
    Aprobado = 1,

    /// <summary>
    /// El itinerario fue rechazado.
    /// </summary>
    Rechazado = 2,

    /// <summary>
    /// El itinerario necesita ajustes antes de poder aprobarse.
    /// </summary>
    RequiereAjustes = 3
}
