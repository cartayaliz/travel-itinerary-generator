using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Turist.Domain.Models;
using Turist.Services.Security;
using Xunit;

namespace Turist.Tests.Services;

public class TokenServiceTests
{
    private const string ClaveValida = "0123456789abcdef0123456789abcdef"; // 32 bytes

    private sealed class UsuarioGenerico : Usuario
    {
    }

    private static IConfiguration CrearConfiguracion(
        string? jwtKey = ClaveValida,
        string? issuer = "turist-tests",
        string? audience = "turist-tests")
    {
        var configuracion = Substitute.For<IConfiguration>();
        configuracion["Jwt:Key"].Returns(jwtKey);
        configuracion["Jwt:Issuer"].Returns(issuer);
        configuracion["Jwt:Audience"].Returns(audience);
        return configuracion;
    }

    [Theory]
    [InlineData(typeof(Turista), "Turista")]
    [InlineData(typeof(GuiaTuristico), "GuiaTuristico")]
    [InlineData(typeof(JefeOperaciones), "JefeOperaciones")]
    public void GenerateToken_MapeaElRolSegunElTipoDeUsuario(Type tipoUsuario, string rolEsperado)
    {
        // Arrange
        var service = new TokenService(CrearConfiguracion());
        var usuario = (Usuario)Activator.CreateInstance(tipoUsuario)!;
        usuario.UsuarioID = 7;
        usuario.Nombre = "Usuario Prueba";

        // Act
        var token = service.GenerateToken(usuario);

        // Assert
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Contains(jwt.Claims, c => c.Value == "7");
        Assert.Contains(jwt.Claims, c => c.Value == "Usuario Prueba");
        Assert.Contains(jwt.Claims, c => c.Value == rolEsperado);
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == rolEsperado);
    }

    [Fact]
    public void GenerateToken_ConUsuarioDesconocido_AsignaRolGenerico()
    {
        // Arrange
        var service = new TokenService(CrearConfiguracion());
        var usuario = new UsuarioGenerico { UsuarioID = 9, Nombre = "Genérico" };

        // Act
        var token = service.GenerateToken(usuario);

        // Assert
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == "Usuario");
    }

    [Fact]
    public void GenerateToken_ExpiraEnOchoHoras()
    {
        // Arrange
        var service = new TokenService(CrearConfiguracion());
        var antes = DateTime.UtcNow;

        // Act
        var token = service.GenerateToken(new Turista { UsuarioID = 1, Nombre = "Ana" });

        // Assert
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.InRange(jwt.ValidTo, antes.AddHours(8).AddMinutes(-1), antes.AddHours(8).AddMinutes(1));
    }

    [Fact]
    public void GenerateProvisioningToken_UsaIdCeroYRolIndicado()
    {
        // Arrange
        var service = new TokenService(CrearConfiguracion());
        var antes = DateTime.UtcNow;

        // Act
        var token = service.GenerateProvisioningToken("provisioning", "JefeOperaciones");

        // Assert
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Contains(jwt.Claims, c => c.Value == "0");
        Assert.Contains(jwt.Claims, c => c.Value == "provisioning");
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == "JefeOperaciones");
        Assert.InRange(jwt.ValidTo, antes.AddHours(4).AddMinutes(-1), antes.AddHours(4).AddMinutes(1));
    }

    [Fact]
    public void GenerateToken_ConConfiguracionIncompleta_LanzaExcepcion()
    {
        // Arrange
        var service = new TokenService(CrearConfiguracion(jwtKey: "", issuer: "", audience: ""));

        // Act
        var accion = () => service.GenerateToken(new Turista { UsuarioID = 1, Nombre = "Ana" });

        // Assert
        var excepcion = Assert.Throws<InvalidOperationException>(accion);
        Assert.Equal("La configuración JWT está incompleta.", excepcion.Message);
    }

    [Fact]
    public void GenerateToken_ConClaveCorta_LanzaExcepcion()
    {
        // Arrange
        var service = new TokenService(CrearConfiguracion(jwtKey: new string('a', 31)));

        // Act
        var accion = () => service.GenerateToken(new Turista { UsuarioID = 1, Nombre = "Ana" });

        // Assert
        var excepcion = Assert.Throws<InvalidOperationException>(accion);
        Assert.Equal("La clave JWT debe contener al menos 32 bytes.", excepcion.Message);
    }
}
