namespace Turist.Services.DTOs.Reporte;

/// <summary>
/// Fila del reporte de las actividades con mayor tasa de abandono.
/// </summary>
/// <param name="NombreActividad">Nombre de la actividad.</param>
/// <param name="NombreGuia">Nombre del guía responsable.</param>
/// <param name="NombrePaquete">Nombre del paquete donde se usa.</param>
/// <param name="TasaAbandono">Proporción de visitas abandonadas redondeada a dos decimales.</param>
/// <param name="TotalVisitas">Cantidad total de visitas registradas.</param>
/// <param name="VisitasAbandonadas">Cantidad de visitas con estado abandonada.</param>
public record ReporteActividadAbandonoDto(
    string NombreActividad,
    string NombreGuia,
    string NombrePaquete,
    double TasaAbandono,
    int TotalVisitas,
    int VisitasAbandonadas
);
