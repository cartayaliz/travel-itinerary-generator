using Turist.Domain.Models;
namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de generación de tokens JWT para autenticación y aprovisionamiento.
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Genera el token de acceso de un usuario autenticado.
    /// </summary>
    /// <param name="usuario">Usuario para el que se genera el token.</param>
    /// <returns>Token JWT firmado.</returns>
    string GenerateToken(Usuario usuario);

    /// <summary>
    /// Genera un token de aprovisionamiento con un rol concreto.
    /// </summary>
    /// <param name="userName">Nombre de usuario.</param>
    /// <param name="role">Rol que se incluirá en el token.</param>
    /// <returns>Token JWT firmado.</returns>
    string GenerateProvisioningToken(string userName, string role);
}
