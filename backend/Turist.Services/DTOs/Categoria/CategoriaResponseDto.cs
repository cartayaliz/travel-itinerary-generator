namespace Turist.Services.DTOs.Categoria;

/// <summary>
/// Representación de una categoría devuelta por la API.
/// </summary>
/// <param name="CategoriaID">Identificador único de la categoría.</param>
/// <param name="Nombre">Nombre visible de la categoría.</param>
public record CategoriaResponseDto(
    int CategoriaID,
    string Nombre
);
