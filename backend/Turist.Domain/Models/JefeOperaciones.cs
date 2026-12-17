namespace Turist.Domain.Models;

/// <summary>
/// Usuario con rol de jefe de operaciones que valida itinerarios.
/// </summary>
public class JefeOperaciones : Usuario
{
    /// <summary>
    /// Validaciones realizadas por el jefe de operaciones.
    /// </summary>
    public List<Validacion> Validaciones { get; set; } = new();
}
