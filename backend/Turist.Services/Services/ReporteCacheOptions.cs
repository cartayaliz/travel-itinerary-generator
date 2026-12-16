namespace Turist.Services.Services;

public class ReporteCacheOptions
{
    public const string SectionName = "ReporteCache";

    // Los valores representan minutos y son valores iniciales configurables.
    public int RF01 { get; set; } = 5;
    public int RF02 { get; set; } = 10;
    public int RF03 { get; set; } = 2;
    public int RF04 { get; set; } = 5;
    public int RF05 { get; set; } = 10;
    public int RF06 { get; set; } = 5;
    public int RF07 { get; set; } = 5;
    public int ComparacionModificacionesGrupo { get; set; } = 5;
}
