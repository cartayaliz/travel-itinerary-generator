namespace Turist.Services.Services;

/// <summary>
/// Define los tiempos de expiración de la caché para los reportes del sistema.
/// Los valores se expresan en minutos y pueden configurarse desde la sección
/// correspondiente de la configuración de la aplicación.
/// </summary>
public class ReporteCacheOptions
{
    /// <summary>
    /// Nombre de la sección de configuración utilizada para cargar
    /// las opciones de caché de los reportes.
    /// </summary>
    public const string SectionName = "ReporteCache";

    /// <summary>
    /// Si es <c>false</c>, los reportes consultan directamente la base de datos
    /// sin leer ni escribir caché.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Tiempo de expiración de la caché del reporte RF-01, en minutos.
    /// </summary>
    public int RF01 { get; set; } = 5;

    /// <summary>
    /// Tiempo de expiración de la caché del reporte RF-02, en minutos.
    /// </summary>
    public int RF02 { get; set; } = 10;

    /// <summary>
    /// Tiempo de expiración de la caché del reporte RF-03, en minutos.
    /// </summary>
    public int RF03 { get; set; } = 2;

    /// <summary>
    /// Tiempo de expiración de la caché del reporte RF-04, en minutos.
    /// </summary>
    public int RF04 { get; set; } = 5;

    /// <summary>
    /// Tiempo de expiración de la caché del reporte RF-05, en minutos.
    /// </summary>
    public int RF05 { get; set; } = 10;

    /// <summary>
    /// Tiempo de expiración de la caché del reporte RF-06, en minutos.
    /// </summary>
    public int RF06 { get; set; } = 5;

    /// <summary>
    /// Tiempo de expiración de la caché del reporte RF-07, en minutos.
    /// </summary>
    public int RF07 { get; set; } = 5;

    /// <summary>
    /// Tiempo de expiración de la caché utilizada para comparar
    /// modificaciones de grupos, en minutos.
    /// </summary>
    public int ComparacionModificacionesGrupo { get; set; } = 5;
}
