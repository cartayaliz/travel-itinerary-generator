using System.Security.Cryptography;
using System.Text;

namespace Turist.Services.Security;

/// <summary>
/// Utilidades para derivar y almacenar contraseñas de forma segura.
/// </summary>
public static class PasswordHelper
{
    /// <summary>
    /// Calcula el hash SHA-256 de un texto y lo devuelve en hexadecimal minúscula.
    /// Coincide con el pre-hash que aplica el frontend.
    /// </summary>
    /// <param name="textoPlano">Texto en claro a hashear.</param>
    /// <returns>Hash SHA-256 de 64 caracteres hexadecimales en minúscula.</returns>
    public static string GenerarSha256(string textoPlano)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(textoPlano));
        return Convert.ToHexString(bytes).ToLower();
    }

    /// <summary>
    /// Aplica SHA-256 y luego BCrypt para almacenar una contraseña creada desde el backend.
    /// </summary>
    /// <param name="textoPlano">Contraseña en claro.</param>
    /// <returns>Hash BCrypt del pre-hash SHA-256.</returns>
    public static string HashPasswordCompleto(string textoPlano)
    {
        string preHash = GenerarSha256(textoPlano);
        return BCrypt.Net.BCrypt.HashPassword(preHash);
    }
}
