using Turist.Domain.Models;
namespace Turist.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(Usuario usuario);
        string GenerateProvisioningToken(string userName, string role);
    }
}
