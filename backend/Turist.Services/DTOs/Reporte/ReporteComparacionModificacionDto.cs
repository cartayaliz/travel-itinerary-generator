namespace Turist.Services.DTOs.Reporte;

/// <summary>
/// Fila del reporte que compara las modificaciones de un turista con su grupo.
/// </summary>
/// <param name="TuristaID">Identificador del turista.</param>
/// <param name="TuristaNombre">Nombre del turista.</param>
/// <param name="PaqueteNombre">Nombre del paquete analizado.</param>
/// <param name="PromedioTuristaModificado">Promedio de modificaciones del turista.</param>
/// <param name="PromedioGrupo">Promedio de modificaciones del grupo.</param>
public record ReporteComparacionModificacionDto(
    int TuristaID,
    string TuristaNombre,
    string PaqueteNombre,
    double PromedioTuristaModificado,
    double PromedioGrupo
);
