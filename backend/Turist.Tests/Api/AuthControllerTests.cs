using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Turist.Api.Controllers;
using Turist.Domain.Models;
using Turist.Services.DTOs.Auth;
using Turist.Services.Interfaces;
using Turist.Tests.Common;
using Xunit;

namespace Turist.Tests.Api;

public class AuthControllerTests : IDisposable
{
    private const string ClaveAdmin = "abc";
    private const string HashAdmin =
        "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad";

    private readonly string? _adminUserOriginal;
    private readonly string? _adminPassOriginal;
    private readonly string? _adminRoleOriginal;

    public AuthControllerTests()
    {
        _adminUserOriginal = Environment.GetEnvironmentVariable("ADMIN_USERNAME");
        _adminPassOriginal = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");
        _adminRoleOriginal = Environment.GetEnvironmentVariable("ADMIN_ROLE");

        Environment.SetEnvironmentVariable("ADMIN_USERNAME", null);
        Environment.SetEnvironmentVariable("ADMIN_PASSWORD", null);
        Environment.SetEnvironmentVariable("ADMIN_ROLE", null);
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("ADMIN_USERNAME", _adminUserOriginal);
        Environment.SetEnvironmentVariable("ADMIN_PASSWORD", _adminPassOriginal);
        Environment.SetEnvironmentVariable("ADMIN_ROLE", _adminRoleOriginal);
    }

    private static IConfiguration CrearConfiguracion(
        string? adminUser = null,
        string? adminPass = null,
        string? adminRole = null)
    {
        var configuracion = Substitute.For<IConfiguration>();
        configuracion["admin:UserName"].Returns(adminUser);
        configuracion["admin:Password"].Returns(adminPass);
        configuracion["admin:Role"].Returns(adminRole);
        return configuracion;
    }

    private static async Task<AuthController> CrearControladorAsync(
        ITokenService? tokenService = null,
        IConfiguration? configuracion = null,
        Usuario? usuario = null)
    {
        var context = await TestData.CreateSeededContextAsync();
        if (usuario is not null)
        {
            context.Usuarios.Add(usuario);
            await context.SaveChangesAsync();
        }

        return new AuthController(
            context,
            tokenService ?? Substitute.For<ITokenService>(),
            configuracion ?? CrearConfiguracion());
    }

    [Theory]
    [InlineData("", "clave")]
    [InlineData("ana", "")]
    [InlineData("   ", "clave")]
    public async Task Login_ConCamposVacios_DevuelveUnauthorized(string userName, string password)
    {
        // Arrange
        var controlador = await CrearControladorAsync();

        // Act
        var resultado = controlador.Login(new LoginDto(userName, password));

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(resultado);
        Assert.Equal(401, unauthorized.StatusCode);
        Assert.Contains("Credenciales inválidas", (string)ControllerTestHelper.Propiedad(unauthorized.Value, "message")!);
    }

    [Fact]
    public async Task Login_ConAdministradorYClaveIncorrecta_DevuelveUnauthorized()
    {
        // Arrange
        var controlador = await CrearControladorAsync(
            configuracion: CrearConfiguracion("admin", ClaveAdmin, "admin"));

        // Act
        var resultado = controlador.Login(new LoginDto("admin", "incorrecta"));

        // Assert
        Assert.IsType<UnauthorizedObjectResult>(resultado);
    }

    [Fact]
    public async Task Login_ConAdministradorYHashCorrecto_DevuelveTokenDeAprovisionamiento()
    {
        // Arrange
        var tokenService = Substitute.For<ITokenService>();
        tokenService.GenerateProvisioningToken("admin", "admin").Returns("token-admin");
        var controlador = await CrearControladorAsync(
            tokenService,
            CrearConfiguracion("admin", ClaveAdmin, "admin"));

        // Act
        var resultado = controlador.Login(
            new LoginDto("admin", $" {HashAdmin.ToUpperInvariant()} "));

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado);
        Assert.Equal("token-admin", ControllerTestHelper.Propiedad(ok.Value, "token"));
        Assert.Equal(0, ControllerTestHelper.Propiedad(ok.Value, "usuarioID"));
        Assert.Equal("Administrador del Sistema", ControllerTestHelper.Propiedad(ok.Value, "nombre"));
        Assert.Equal("admin", ControllerTestHelper.Propiedad(ok.Value, "role"));
        tokenService.Received(1).GenerateProvisioningToken("admin", "admin");
    }

    [Fact]
    public async Task Login_ConUsuarioDeBaseDeDatosYClaveCorrecta_DevuelveToken()
    {
        // Arrange
        var turista = new Turista
        {
            UsuarioID = 12,
            Nombre = "Marta",
            UserName = "marta",
            Edad = 35,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Clave123")
        };
        var tokenService = Substitute.For<ITokenService>();
        tokenService.GenerateToken(Arg.Any<Usuario>()).Returns("token-marta");
        var controlador = await CrearControladorAsync(tokenService, usuario: turista);

        // Act
        var resultado = controlador.Login(new LoginDto("marta", "Clave123"));

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultado);
        Assert.Equal("token-marta", ControllerTestHelper.Propiedad(ok.Value, "token"));
        Assert.Equal(12, ControllerTestHelper.Propiedad(ok.Value, "usuarioID"));
        Assert.Equal("Marta", ControllerTestHelper.Propiedad(ok.Value, "nombre"));
        Assert.Equal("marta", ControllerTestHelper.Propiedad(ok.Value, "userName"));
        tokenService.Received(1).GenerateToken(
            Arg.Is<Usuario>(u => u.UsuarioID == 12 && u.UserName == "marta"));
    }

    [Fact]
    public async Task Login_ConUsuarioDesconocido_DevuelveUnauthorized()
    {
        // Arrange
        var controlador = await CrearControladorAsync();

        // Act
        var resultado = controlador.Login(new LoginDto("desconocido", "Clave123"));

        // Assert
        Assert.IsType<UnauthorizedObjectResult>(resultado);
    }

    [Fact]
    public async Task Login_ConClaveIncorrecta_DevuelveUnauthorized()
    {
        // Arrange
        var turista = new Turista
        {
            UsuarioID = 12,
            Nombre = "Marta",
            UserName = "marta",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Clave123")
        };
        var controlador = await CrearControladorAsync(usuario: turista);

        // Act
        var resultado = controlador.Login(new LoginDto("marta", "OtraClave"));

        // Assert
        Assert.IsType<UnauthorizedObjectResult>(resultado);
    }
}
