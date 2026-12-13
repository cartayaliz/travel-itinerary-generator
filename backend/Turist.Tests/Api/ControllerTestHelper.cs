using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Turist.Tests.Api;

/// <summary>
/// Utilidades compartidas por los tests de controladores.
/// </summary>
internal static class ControllerTestHelper
{
    /// <summary>
    /// Asigna al controlador un usuario autenticado con el identificador y rol indicados.
    /// </summary>
    public static T ConUsuario<T>(this T controller, int usuarioId, string rol)
        where T : ControllerBase
    {
        var identidad = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, usuarioId.ToString()),
            new Claim(ClaimTypes.Role, rol)
        ], "Test");

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identidad)
            }
        };

        return controller;
    }

    /// <summary>
    /// Asigna al controlador un contexto sin usuario autenticado.
    /// </summary>
    public static T SinAutenticar<T>(this T controller)
        where T : ControllerBase
    {
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity())
            }
        };

        return controller;
    }

    /// <summary>
    /// Lee una propiedad de un objeto anónimo devuelto por una acción.
    /// </summary>
    public static object? Propiedad(object? valor, string nombre)
    {
        ArgumentNullException.ThrowIfNull(valor);
        return valor.GetType().GetProperty(nombre)?.GetValue(valor);
    }
}
