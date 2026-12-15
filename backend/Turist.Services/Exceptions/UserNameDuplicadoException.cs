namespace Turist.Services.Exceptions;

/// <summary>
/// Excepción lanzada cuando se intenta registrar o asignar un nombre de usuario ya existente.
/// </summary>
public class UserNameDuplicadoException : ReglaDeNegocioException
{
    /// <summary>
    /// Inicializa una nueva instancia de <see cref="UserNameDuplicadoException"/> con el nombre de usuario en conflicto.
    /// </summary>
    /// <param name="userName">Nombre de usuario duplicado.</param>
    public UserNameDuplicadoException(string userName)
        : base($"El nombre de usuario \"{userName}\" ya está en uso. Elige otro.")
    {
    }

    /// <summary>
    /// Indica si una excepción (o alguna de sus internas) corresponde a un error por duplicado en base de datos.
    /// </summary>
    public static bool EsPorDuplicado(Exception ex)
    {
        for (var actual = ex; actual is not null; actual = actual.InnerException)
        {
            var nombreTipo = actual.GetType().Name;
            var mensaje = actual.Message ?? string.Empty;

            if (nombreTipo.Contains("DbUpdate", StringComparison.OrdinalIgnoreCase)
                || mensaje.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase)
                || mensaje.Contains("duplicate", StringComparison.OrdinalIgnoreCase)
                || mensaje.Contains("duplicad", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}