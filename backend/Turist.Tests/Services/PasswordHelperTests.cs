using Turist.Services.Security;
using Xunit;

namespace Turist.Tests.Services;

public class PasswordHelperTests
{
    [Fact]
    public void GenerarSha256_DevuelveElVectorConocidoEnMinusculas()
    {
        // Arrange
        const string TextoPlano = "abc";
        const string HashEsperado = "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad";

        // Act
        var hash = PasswordHelper.GenerarSha256(TextoPlano);

        // Assert
        Assert.Equal(HashEsperado, hash);
        Assert.Equal(hash.ToLowerInvariant(), hash);
    }

    [Fact]
    public void GenerarSha256_ConMismoTexto_EsDeterminista()
    {
        // Arrange
        const string TextoPlano = "Secreta123";

        // Act
        var primero = PasswordHelper.GenerarSha256(TextoPlano);
        var segundo = PasswordHelper.GenerarSha256(TextoPlano);

        // Assert
        Assert.Equal(64, primero.Length);
        Assert.Equal(primero, segundo);
    }

    [Fact]
    public void HashPasswordCompleto_EncadenaSha256ConBcrypt()
    {
        // Arrange
        const string TextoPlano = "Secreta123";

        // Act
        var hash = PasswordHelper.HashPasswordCompleto(TextoPlano);

        // Assert
        var preHash = PasswordHelper.GenerarSha256(TextoPlano);
        Assert.True(BCrypt.Net.BCrypt.Verify(preHash, hash));
        Assert.False(BCrypt.Net.BCrypt.Verify(TextoPlano, hash));
        Assert.NotEqual(TextoPlano, hash);
    }
}
