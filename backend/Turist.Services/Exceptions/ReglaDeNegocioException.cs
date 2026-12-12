namespace Turist.Services.Exceptions;

/// <summary>
/// Excepción de aplicación: la petición es válida pero viola una regla de negocio
/// (duplicados, estado incorrecto, datos fuera de rango...).
/// El middleware de errores la traduce a HTTP 400.
/// </summary>
/// <remarks>
/// Deriva de <see cref="InvalidOperationException"/> para seguir siendo compatible
/// con cualquier código que capture el tipo base.
/// </remarks>
public class ReglaDeNegocioException : InvalidOperationException
{
    /// <summary>Crea la excepción con el mensaje descriptivo de la regla violada.</summary>
    /// <param name="mensaje">Mensaje que se mostrará al cliente.</param>
    public ReglaDeNegocioException(string mensaje) : base(mensaje)
    {
    }

    /// <summary>Crea la excepción con un mensaje y la excepción que la originó.</summary>
    /// <param name="mensaje">Mensaje que se mostrará al cliente.</param>
    /// <param name="excepcionInterna">Excepción original que provocó este fallo.</param>
    public ReglaDeNegocioException(string mensaje, Exception excepcionInterna) : base(mensaje, excepcionInterna)
    {
    }
}
