namespace Turist.Domain.Enums;

/// <summary>
/// Estado en que se encuentra una solicitud de modificación.
/// </summary>
public enum EstadoModificacion
{
    /// <summary>
    /// La solicitud fue registrada y aún no tiene respuesta.
    /// </summary>
    Pendiente = 1,

    /// <summary>
    /// La solicitud fue aceptada y el cambio puede aplicarse.
    /// </summary>
    Aprobada = 2,

    /// <summary>
    /// La solicitud fue denegada.
    /// </summary>
    Rechazada = 3
}
