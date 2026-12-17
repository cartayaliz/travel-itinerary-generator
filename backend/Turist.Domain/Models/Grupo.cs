namespace Turist.Domain.Models;

/// <summary>
/// Grupo al que pueden pertenecer varios turistas.
/// </summary>
public class Grupo
{
    /// <summary>
    /// Identificador único del grupo.
    /// </summary>
    public int GrupoID { get; set; }

    /// <summary>
    /// Nombre visible del grupo.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Turistas que pertenecen al grupo.
    /// </summary>
    public List<Turista> Turistas { get; set; } = new();
}
