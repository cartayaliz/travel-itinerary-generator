using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Turist.Domain.Models;
using Turist.Services.Interfaces;

namespace Turist.Services.Security
{
    /// <summary>
    /// Genera los tokens JWT usados para autenticar usuarios y cuentas de provisión.
    /// </summary>
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Crea el servicio con la configuración que contiene la clave, el emisor y la audiencia.
        /// </summary>
        /// <param name="configuration">Configuración de la aplicación.</param>
        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Genera un JWT firmado para un usuario persistido en la base de datos,
        /// deduciendo el rol por herencia y con una vigencia de 8 horas.
        /// </summary>
        /// <param name="usuario">Usuario autenticado.</param>
        /// <returns>Token JWT firmado con HMAC-SHA256.</returns>
        /// <exception cref="InvalidOperationException">
        /// Si falta la configuración JWT o la clave tiene menos de 32 bytes.
        /// </exception>
        public string GenerateToken(Usuario usuario)
        {
            string rol = usuario switch
            {
                GuiaTuristico => "GuiaTuristico",
                JefeOperaciones => "JefeOperaciones",
                Turista => "Turista",
                _ => "Usuario"
            };

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(JwtRegisteredClaimNames.Sub, usuario.UsuarioID.ToString()),
                new Claim(ClaimTypes.NameIdentifier, usuario.UsuarioID.ToString()),
                new Claim(ClaimTypes.Role, rol)
            };

            return CreateJwtToken(claims, TimeSpan.FromHours(8));
        }

        /// <summary>
        /// Genera un JWT firmado para la cuenta especial de provisión configurada en el entorno,
        /// con una vigencia de 4 horas.
        /// </summary>
        /// <param name="userName">Nombre de la cuenta de provisión.</param>
        /// <param name="role">Rol que se incluirá en el token.</param>
        /// <returns>Token JWT firmado con HMAC-SHA256.</returns>
        /// <exception cref="InvalidOperationException">
        /// Si falta la configuración JWT o la clave tiene menos de 32 bytes.
        /// </exception>
        public string GenerateProvisioningToken(string userName, string role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, userName),
                new Claim(JwtRegisteredClaimNames.Sub, "0"),
                new Claim(ClaimTypes.NameIdentifier, "0"),
                new Claim(ClaimTypes.Role, role)
            };

            return CreateJwtToken(claims, TimeSpan.FromHours(4));
        }

        private string CreateJwtToken(IEnumerable<Claim> claims, TimeSpan lifetime)
        {
            var jwtKey =
                _configuration["Jwt:Key"]
                ?? Environment.GetEnvironmentVariable("JWT_KEY");

            var issuer =
                _configuration["Jwt:Issuer"]
                ?? Environment.GetEnvironmentVariable("JWT_ISSUER");

            var audience =
                _configuration["Jwt:Audience"]
                ?? Environment.GetEnvironmentVariable("JWT_AUDIENCE");

            if (string.IsNullOrWhiteSpace(jwtKey)
                || string.IsNullOrWhiteSpace(issuer)
                || string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException(
                    "La configuración JWT está incompleta."
                );
            }

            if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
            {
                throw new InvalidOperationException(
                    "La clave JWT debe contener al menos 32 bytes."
                );
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.Add(lifetime),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
