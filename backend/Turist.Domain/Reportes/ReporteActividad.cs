namespace Turist.Domain.Reportes;

/// <summary>
/// Datos crudos de una actividad usada en los itinerarios, antes de mapearse a su DTO.
/// </summary>
public class ReporteActividad
{
    /// <summary>
    /// Nombre de la actividad.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Categoría a la que pertenece la actividad.
    /// </summary>
    public string Categoria { get; set; } = string.Empty;

    /// <summary>
    /// Nivel de esfuerzo de la actividad.
    /// </summary>
    public string Esfuerzo { get; set; } = string.Empty;

    /// <summary>
    /// Cantidad de veces que la actividad aparece en itinerarios.
    /// </summary>
    public int Cantidad { get; set; }
}
