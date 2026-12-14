using Turist.Services.Exceptions;

namespace Turist.Api.Middlewares;

/// <summary>
/// Middleware global de errores: traduce las excepciones de negocio en respuestas
/// HTTP con el código adecuado y evita que cada controlador repita bloques
/// <c>try/catch</c> (patrón de mapeo de errores centralizado).
/// </summary>
/// <remarks>
/// Solo las excepciones de aplicación de <c>Turist.Services.Exceptions</c> producen
/// respuestas de cliente (404/400/403). Cualquier otra excepción se considera un
/// fallo inesperado: se registra en el log y se responde 500 sin filtrar detalles.
/// </remarks>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _siguiente;
    private readonly ILogger<ExceptionMiddleware> _logger;

    /// <summary>Inicializa una nueva instancia de <see cref="ExceptionMiddleware"/>.</summary>
    /// <param name="siguiente">Siguiente componente del pipeline HTTP.</param>
    /// <param name="logger">Logger donde se registran los errores inesperados.</param>
    public ExceptionMiddleware(RequestDelegate siguiente, ILogger<ExceptionMiddleware> logger)
    {
        _siguiente = siguiente;
        _logger = logger;
    }

    /// <summary>Invoca el resto del pipeline y gestiona las excepciones que se propaguen.</summary>
    /// <param name="context">Contexto HTTP de la petición en curso.</param>
    /// <returns>Tarea asincrónica de la operación.</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _siguiente(context);
        }
        catch (EntidadNoEncontradaException ex)
        {
            await ResponderAsync(context, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (NoAutorizadoException ex)
        {
            await ResponderAsync(context, StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            // Identidad no resoluble (claims ausentes): se responde 401 como antes
            // devolvían los controladores, sin exponer más detalle que el mensaje.
            await ResponderAsync(context, StatusCodes.Status401Unauthorized, ex.Message);
        }
        catch (ReglaDeNegocioException ex)
        {
            await ResponderAsync(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (Exception ex)
        {
            // Fallo inesperado: se registra para diagnóstico y no se filtra el detalle.
            _logger.LogError(
                ex,
                "Excepción no controlada al procesar {Metodo} {Ruta}",
                context.Request.Method,
                context.Request.Path);

            await ResponderAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Se produjo un error interno al procesar la solicitud.");
        }
    }

    /// <summary>Escribe la respuesta JSON con el código de estado indicado.</summary>
    private static async Task ResponderAsync(HttpContext context, int statusCode, string mensaje)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(mensaje);
    }
}
