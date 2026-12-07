using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Turist.Domain.Models;

namespace Turist.Services.Security
{
    public interface ITokenService
    {
        string GenerateToken(Usuario usuario);
    }

    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /**
         * Genera un JWT firmado con la configuración compartida
         * por los procesos de emisión y validación.
         */
        public string GenerateToken(Usuario usuario)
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
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    usuario.UsuarioID.ToString()
                ),
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.UsuarioID.ToString()
                ),
                new Claim(ClaimTypes.Role, rol)
            };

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
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}