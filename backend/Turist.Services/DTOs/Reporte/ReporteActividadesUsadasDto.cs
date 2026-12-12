namespace Turist.Services.DTOs.Reporte;

/// <summary>
/// Fila del reporte de actividades más usadas.
/// </summary>
/// <param name="NombreActividad">Nombre de la actividad.</param>
/// <param name="Categoria">Categoría a la que pertenece.</param>
/// <param name="NivelEsfuerzo">Nivel de esfuerzo de la actividad.</param>
/// <param name="CantidadUsos">Cantidad de veces que aparece en itinerarios.</param>
public record ReporteActividadesUsadasDto(
    string NombreActividad,
    string Categoria,
    string NivelEsfuerzo,
    int CantidadUsos
);
