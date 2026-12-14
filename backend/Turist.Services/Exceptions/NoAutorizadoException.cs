namespace Turist.Services.Exceptions;

/// <summary>
/// Excepción de aplicación: el usuario autenticado no tiene permisos para la
/// operación solicitada (rol incorrecto o recurso de otro propietario).
/// El middleware de errores la traduce a HTTP 403.
/// </summary>
/// <remarks>
/// Deriva de <see cref="UnauthorizedAccessException"/> para seguir siendo compatible
/// con cualquier código que capture el tipo base.
/// </remarks>
public class NoAutorizadoException : UnauthorizedAccessException
{
    /// <summary>Crea la excepción con el mensaje descriptivo.</summary>
    /// <param name="mensaje">Mensaje que se mostrará al cliente.</param>
    public NoAutorizadoException(string mensaje) : base(mensaje)
    {
    }

    /// <summary>Crea la excepción con un mensaje y la excepción que la originó.</summary>
    /// <param name="mensaje">Mensaje que se mostrará al cliente.</param>
    /// <param name="excepcionInterna">Excepción original que provocó este fallo.</param>
    public NoAutorizadoException(string mensaje, Exception excepcionInterna) : base(mensaje, excepcionInterna)
    {
    }
}
