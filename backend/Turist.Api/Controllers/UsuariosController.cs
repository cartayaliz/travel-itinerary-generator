using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Usuario;
using Turist.Services.Interfaces;

namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de consulta y baja de usuarios.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "JefeOperaciones")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="usuarioService">Servicio de lógica de negocio de usuarios.</param>
    public UsuariosController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    /// <summary>
    /// Obtiene todos los usuarios.
    /// </summary>
    /// <returns>Lista de usuarios; 500 si ocurre un error.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UsuarioResponseDto>>> GetAll()
    {
        try
        {
            return Ok(await _usuarioService.GetAllAsync());
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    /// <summary>
    /// Obtiene un usuario por su identificador.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Usuario encontrado; 404 si no existe.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioResponseDto>> GetById(int id)
    {
        try
        {
            return Ok(await _usuarioService.GetByIdAsync(id));
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Elimina un usuario.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>204 si se eliminó; 404 si no existe.</returns>
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _usuarioService.DeleteAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
}