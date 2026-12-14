using Microsoft.AspNetCore.Mvc;
using Turist.Data;
using Turist.Domain.Models;
using Turist.Services.Interfaces;
using Turist.Services.DTOs.Auth;
using Turist.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
namespace Turist.Api.Controllers
{
    /// <summary>
    /// Controlador de autenticación de usuarios.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly TuristDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Crea el controlador con sus dependencias.
        /// </summary>
        /// <param name="context">Contexto de Entity Framework Core.</param>
        /// <param name="tokenService">Servicio de generación de tokens JWT.</param>
        /// <param name="configuration">Configuración de la aplicación.</param>
        public AuthController(TuristDbContext context, ITokenService tokenService, IConfiguration configuration)
        {
            _context = context;
            _tokenService = tokenService;
            _configuration = configuration;
        }
        /// <summary>
        /// Autentica a un usuario y devuelve un token JWT.
        /// </summary>
        /// <param name="dto">Credenciales de inicio de sesión.</param>
        /// <returns>Token y datos del usuario si las credenciales son válidas; 401 en caso contrario.</returns>
        [AllowAnonymous]
        [EnableRateLimiting("login")]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return Unauthorized(new
                {
                    message = "Credenciales inválidas (Nombre de Usuario o contraseña incorrectos)"
                });
            }

            // 1. Cuenta especial desde entorno/.env (no se guarda en BD ni requiere rol en BD)
            var adminUser = Environment.GetEnvironmentVariable("ADMIN_USERNAME")
                ?? _configuration["admin:UserName"];
            var adminPass = Environment.GetEnvironmentVariable("ADMIN_PASSWORD")
                ?? _configuration["admin:Password"];
            var adminRole = Environment.GetEnvironmentVariable("ADMIN_ROLE")
                ?? _configuration["admin:Role"]
                ?? "admin";

            if (!string.IsNullOrWhiteSpace(adminUser) &&
                !string.IsNullOrWhiteSpace(adminPass) &&
                dto.UserName == adminUser)
            {
                string expectedSha256 = PasswordHelper.GenerarSha256(adminPass);

                if (!System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(
                System.Text.Encoding.UTF8.GetBytes(dto.Password.Trim().ToLowerInvariant()),
                 System.Text.Encoding.UTF8.GetBytes(expectedSha256)))
                {
                    return Unauthorized(new
                    {
                        message = "Credenciales inválidas (Nombre de Usuario o contraseña incorrectos)"
                    });
                }

                var adminToken = _tokenService.GenerateProvisioningToken(adminUser, adminRole);

                return Ok(new
                {
                    token = adminToken,
                    usuarioID = 0,
                    nombre = "Administrador del Sistema",
                    userName = adminUser,
                    role = adminRole,
                    mensaje = "Autenticación exitosa"
                });
            }

            // 2. Flujo normal de usuarios en la base de datos

            // Buscamos al usuario por su ID en la tabla Usuarios
            var usuario = _context.Usuarios.FirstOrDefault(u => u.UserName == dto.UserName);

            // Verificamos que el usuario exista y que la contraseña coincida usando BCrypt
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash))
            {
                return Unauthorized(new { message = "Credenciales inválidas (Nombre de Usuario o contraseña incorrectos)" });
            }

            // Generamos el token JWT (el servicio deducirá automáticamente si es Guía, Jefe o Turista por herencia)
            var token = _tokenService.GenerateToken(usuario);

            return Ok(new
            {
                token,
                usuarioID = usuario.UsuarioID,
                nombre = usuario.Nombre,
                userName = usuario.UserName,
                mensaje = "Autenticación exitosa"
            });
        }
    }
}