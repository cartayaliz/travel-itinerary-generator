using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Usuario.Turista;
using Turist.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de alta y asignación de turistas.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TuristasController : ControllerBase
{
    private readonly ITuristaService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Servicio de lógica de negocio.</param>
    public TuristasController(ITuristaService service) => _service = service;
    /// <summary>
    /// Registra un nuevo turista.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] TuristaCreateDto dto)
    {
        await _service.CreateAsync(dto with { GrupoID = null });
        return Ok(new { mensaje = "Turista creado" });
    }
    /// <summary>
    /// Obtiene todos los turistas registrados (nombre, usuario y grupo).
    /// </summary>
    /// <returns>Lista de turistas; 403 si el rol no está autorizado.</returns>
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TuristaResponseDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }
    /// <summary>
    /// Obtiene el perfil del turista autenticado con su grupo de viaje.
    /// </summary>
    /// <returns>Perfil del turista; 401 si no se puede identificar al turista.</returns>
    [Authorize(Roles = "Turista")]
    [HttpGet("perfil")]
    public async Task<ActionResult<TuristaPerfilDto>> GetPerfil()
    {
        var usuarioIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(usuarioIdClaim, out var turistaId) || turistaId <= 0)
        {
            return Unauthorized(new { mensaje = "No se pudo identificar al turista autenticado." });
        }

        return Ok(await _service.GetPerfilAsync(turistaId));
    }
    /// <summary>
    /// Asigna paquetes a un turista, validando que el guía autenticado esté autorizado.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Paquetes a asignar.</param>
    /// <returns>Mensaje de confirmación; 403 si el guía no está autorizado o 400 si la asignación no es válida.</returns>
    [Authorize(Roles = "GuiaTuristico")]
    [HttpPost("{id:int}/paquetes")]
    public async Task<ActionResult> AsignarPaquetes(int id, [FromBody] List<AsignarPaqueteATuristaDto> dto)
{
    var usuarioIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (!int.TryParse(usuarioIdClaim, out var guiaId) || guiaId <= 0)
    {
        return Unauthorized(new { mensaje = "No se pudo identificar al guía autenticado." });
    }

    await _service.AsignarPaquetesAsync(id, dto, guiaId);
    return Ok(new { mensaje = "Paquetes asignados" });
}

}