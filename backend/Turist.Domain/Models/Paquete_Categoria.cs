namespace Turist.Domain.Models;

/// <summary>
/// Relación entre un paquete turístico y una categoría incluida.
/// </summary>
public class Paquete_Categoria
{
    /// <summary>
    /// Identificador del paquete.
    /// </summary>
    public int PaqueteID { get; set; }

    /// <summary>
    /// Identificador de la categoría.
    /// </summary>
    public int CategoriaID { get; set; }

    /// <summary>
    /// Paquete de la relación.
    /// </summary>
    public PaqueteTuristico Paquete { get; set; } = null!;

    /// <summary>
    /// Categoría de la relación.
    /// </summary>
    public Categoria Categoria { get; set; } = null!;
}
