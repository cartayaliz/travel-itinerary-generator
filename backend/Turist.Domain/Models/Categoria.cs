namespace Turist.Domain.Models;

/// <summary>
/// Categoría que clasifica paradas y paquetes turísticos.
/// </summary>
public class Categoria
{
    /// <summary>
    /// Identificador único de la categoría.
    /// </summary>
    public int CategoriaID { get; set; }

    /// <summary>
    /// Nombre visible de la categoría.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Relaciones entre esta categoría y los paquetes que la incluyen.
    /// </summary>
    public List<Paquete_Categoria> PaqueteCategorias { get; set; } = new();

    /// <summary>
    /// Paradas clasificadas en esta categoría.
    /// </summary>
    public List<Parada> Paradas { get; set; } = new();
}
