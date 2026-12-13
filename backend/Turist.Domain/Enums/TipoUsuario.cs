namespace Turist.Domain.Enums;

/// <summary>
/// Rol de un usuario dentro del sistema.
/// </summary>
public enum TipoUsuario
{
    /// <summary>
    /// Guía turístico que crea y conduce itinerarios.
    /// </summary>
    Guia = 1,

    /// <summary>
    /// Turista que participa en los itinerarios.
    /// </summary>
    Turista = 2,

    /// <summary>
    /// Jefe de operaciones que valida itinerarios y gestiona la operación.
    /// </summary>
    JefeOperaciones = 3
}
