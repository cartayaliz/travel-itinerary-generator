using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Turist.Api.Middlewares;
using Turist.Services.Exceptions;
using Xunit;

namespace Turist.Tests.Api;

/// <summary>
/// Tests de <see cref="ExceptionMiddleware"/>: comprueba el mapeo de cada
/// excepción de negocio a su código HTTP y que los fallos inesperados
/// responden 500 sin filtrar el detalle.
/// </summary>
public class ExceptionMiddlewareTests
{
    /// <summary>Ejecuta el middleware con el pipeline indicado y devuelve el contexto resultante.</summary>
    private static async Task<DefaultHttpContext> EjecutarAsync(Func<Task> pipeline)
    {
        var context = new DefaultHttpContext
        {
            Response = { Body = new MemoryStream() }
        };

        var middleware = new ExceptionMiddleware(
            _ => pipeline(),
            NullLogger<ExceptionMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        return context;
    }

    /// <summary>Lee el cuerpo de la respuesta como texto.</summary>
    private static async Task<string> LeerCuerpoAsync(DefaultHttpContext context) =>
        await new StreamReader(context.Response.Body).ReadToEndAsync();

    [Fact]
    public async Task InvokeAsync_ConEntidadNoEncontrada_Devuelve404ConElMensaje()
    {
        // Arrange
        var mensaje = "Parada no encontrada.";

        // Act
        var context = await EjecutarAsync(
            () => throw new EntidadNoEncontradaException(mensaje));

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
        Assert.Equal(mensaje, JsonSerializer.Deserialize<string>(await LeerCuerpoAsync(context)));
    }

    [Fact]
    public async Task InvokeAsync_ConReglaDeNegocio_Devuelve400ConElMensaje()
    {
        // Arrange
        var mensaje = "La puntuación debe estar entre 1 y 5.";

        // Act
        var context = await EjecutarAsync(
            () => throw new ReglaDeNegocioException(mensaje));

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.Equal(mensaje, JsonSerializer.Deserialize<string>(await LeerCuerpoAsync(context)));
    }

    [Fact]
    public async Task InvokeAsync_ConNoAutorizado_Devuelve403ConElMensaje()
    {
        // Arrange
        var mensaje = "El guía con ID 3 no está autorizado para el paquete 8.";

        // Act
        var context = await EjecutarAsync(
            () => throw new NoAutorizadoException(mensaje));

        // Assert
        Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        Assert.Equal(mensaje, JsonSerializer.Deserialize<string>(await LeerCuerpoAsync(context)));
    }

    [Fact]
    public async Task InvokeAsync_ConUnauthorizedAccessException_Devuelve401ConElMensaje()
    {
        // Arrange
        var mensaje = "No se pudo identificar al turista autenticado.";

        // Act
        var context = await EjecutarAsync(
            () => throw new UnauthorizedAccessException(mensaje));

        // Assert
        Assert.Equal(StatusCodes.Status401Unauthorized, context.Response.StatusCode);
        Assert.Equal(mensaje, JsonSerializer.Deserialize<string>(await LeerCuerpoAsync(context)));
    }

    [Fact]
    public async Task InvokeAsync_ConExcepcionInesperada_Devuelve500SinFiltrarElDetalle()
    {
        // Act
        var context = await EjecutarAsync(
            () => throw new InvalidOperationException("detalle interno que no debe salir"));

        // Assert
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        var cuerpo = JsonSerializer.Deserialize<string>(await LeerCuerpoAsync(context));
        Assert.Equal("Se produjo un error interno al procesar la solicitud.", cuerpo);
        Assert.DoesNotContain("detalle interno", cuerpo);
    }

    [Fact]
    public async Task InvokeAsync_CuandoNoHayError_DevuelveElResultadoDelPipeline()
    {
        // Act
        var context = await EjecutarAsync(() => Task.CompletedTask);

        // Assert
        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        Assert.Equal(string.Empty, await LeerCuerpoAsync(context));
    }
}
