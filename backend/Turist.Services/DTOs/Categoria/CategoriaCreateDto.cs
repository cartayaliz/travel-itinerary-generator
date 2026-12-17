namespace Turist.Services.DTOs.Categoria;

/// <summary>
/// Datos necesarios para crear una categoría de paradas.
/// </summary>
/// <param name="Nombre">Nombre visible de la categoría.</param>
public record CategoriaCreateDto(
    string Nombre
);
