namespace Turist.Services.DTOs.Paquete;

/// <summary>
/// Referencia a una categoría que se asignará a un paquete turístico.
/// </summary>
/// <param name="CategoriaID">Identificador de la categoría.</param>
public record AsignarCategoriaDto(
    int CategoriaID
);
