using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia comunes para todos los usuarios del sistema.
/// </summary>
public interface IUsuarioRepository : ICrudRepository<Usuario>
{
}
