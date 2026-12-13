namespace Turist.Services.Exceptions;

/// <summary>
/// Excepción de aplicación: la entidad solicitada no existe en el sistema.
/// El middleware de errores la traduce a HTTP 404.
/// </summary>
/// <remarks>
/// Deriva de <see cref="KeyNotFoundException"/> para seguir siendo compatible
/// con cualquier código que capture el tipo base.
/// </remarks>
public class EntidadNoEncontradaException : KeyNotFoundException
{
    /// <summary>Crea la excepción con el mensaje descriptivo.</summary>
    /// <param name="mensaje">Mensaje que se mostrará al cliente (p. ej. "Parada no encontrada.").</param>
    public EntidadNoEncontradaException(string mensaje) : base(mensaje)
    {
    }

    /// <summary>Crea la excepción con un mensaje y la excepción que la originó.</summary>
    /// <param name="mensaje">Mensaje que se mostrará al cliente.</param>
    /// <param name="excepcionInterna">Excepción original que provocó este fallo.</param>
    public EntidadNoEncontradaException(string mensaje, Exception excepcionInterna) : base(mensaje, excepcionInterna)
    {
    }
}
