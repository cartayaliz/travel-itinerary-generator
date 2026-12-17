namespace Turist.Domain.Reportes;

/// <summary>
/// Datos crudos que comparan las modificaciones de un turista con las de su grupo.
/// </summary>
public class ReporteComparacionModificacion
{
    /// <summary>
    /// Identificador del turista.
    /// </summary>
    public int TuristaID { get; set; }

    /// <summary>
    /// Nombre del turista.
    /// </summary>
    public string TuristaNombre { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del paquete analizado.
    /// </summary>
    public string PaqueteNombre { get; set; } = string.Empty;

    /// <summary>
    /// Promedio de modificaciones solicitadas por el turista.
    /// </summary>
    public double PromedioTuristaModificado { get; set; }

    /// <summary>
    /// Promedio de modificaciones solicitadas por el grupo del turista.
    /// </summary>
    public double PromedioGrupo { get; set; }
}
