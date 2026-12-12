using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Modificacion;
using Turist.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de solicitudes de modificación de itinerarios.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ModificacionesController : ControllerBase
{
    private readonly IModificacionService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Servicio de lógica de negocio.</param>
    public ModificacionesController(IModificacionService service)
    {
        _service = service;
    }
    /// <summary>
    /// Obtiene todas las solicitudes de modificación.
    /// </summary>
    /// <returns>Lista de solicitudes; 500 si ocurre un error.</returns>
    [Authorize(Roles = "JefeOperaciones")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ModificacionResponseDto>>> GetAll()
    {
        try { return Ok(await _service.GetAllAsync()); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }
    /// <summary>
    /// Obtiene una solicitud por su identificador.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Solicitud encontrada; 404 si no existe.</returns>
    [Authorize(Roles = "JefeOperaciones")]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ModificacionResponseDto>> GetById(int id)
    {
        try { return Ok(await _service.GetByIdAsync(id)); }
        catch (Exception ex) { return NotFound(ex.Message); }
    }
    /// <summary>
    /// Crea una solicitud de modificación.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
    [Authorize(Roles = "JefeOperaciones")]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] ModificacionCreateDto dto)
    {
        try { await _service.CreateAsync(dto); return Ok(new { mensaje = "Modificación creada" }); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
    /// <summary>
    /// Actualiza una solicitud existente.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>204 si se actualizó; 400 si los datos no son válidos.</returns>
    [Authorize(Roles = "JefeOperaciones")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] ModificacionCreateDto dto)
    {
        try { await _service.UpdateAsync(id, dto); return NoContent(); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
    /// <summary>
    /// Elimina una solicitud de modificación.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>204 si se eliminó; 404 si no existe.</returns>
    [Authorize(Roles = "JefeOperaciones")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        try { await _service.DeleteAsync(id); return NoContent(); }
        catch (Exception ex) { return NotFound(ex.Message); }
    }

    private int ObtenerTuristaId()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(id, out var turistaId))
            throw new UnauthorizedAccessException("No se pudo identificar al turista autenticado.");

        return turistaId;
    }

    private int ObtenerGuiaId()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(id, out var guiaId))
            throw new UnauthorizedAccessException("No se pudo identificar al guía autenticado.");

        return guiaId;
    }

    /// <summary>
    /// Obtiene las solicitudes asignadas al guía autenticado.
    /// </summary>
    /// <returns>Solicitudes del guía; 401 si no se puede identificar.</returns>
    [Authorize(Roles = "GuiaTuristico")]
    [HttpGet("mis-solicitudes-guia")]
    public async Task<ActionResult<IEnumerable<ModificacionResponseDto>>> GetMisSolicitudesGuia()
    {
        try
        {
            var guiaId = ObtenerGuiaId();
            var solicitudes = await _service.GetByGuiaIdAsync(guiaId);

            return Ok(solicitudes);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { mensaje = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Responde a una solicitud de modificación como guía.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Nuevo estado de la solicitud.</param>
    /// <returns>204 si se respondió; 404, 401 o 400 según el error.</returns>
    [Authorize(Roles = "GuiaTuristico")]
    [HttpPut("{id:int}/responder")]
    public async Task<ActionResult> Responder(
        int id,
        [FromBody] ResponderModificacionDto dto)
    {
        try
        {
            var guiaId = ObtenerGuiaId();
            await _service.ResponderModificacionGuiaAsync(id, guiaId, dto.Estado);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Obtiene las solicitudes del turista autenticado.
    /// </summary>
    /// <returns>Solicitudes del turista; 401 si no se puede identificar.</returns>
    [Authorize(Roles = "Turista")]
    [HttpGet("mis-solicitudes")]
    public async Task<ActionResult<IEnumerable<ModificacionResponseDto>>> GetMisSolicitudes()
    {
        try
        {
            var turistaId = ObtenerTuristaId();
            var solicitudes = await _service.GetByTuristaIdAsync(turistaId);

            return Ok(solicitudes);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { mensaje = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Registra una solicitud de modificación a nombre del turista autenticado.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 401 si no se puede identificar o 400 si los datos no son válidos.</returns>
    [Authorize(Roles = "Turista")]
    [HttpPost("solicitar")]
    public async Task<ActionResult> Solicitar([FromBody] SolicitarModificacionDto dto)
    {
        try
        {
            var turistaId = ObtenerTuristaId();

            await _service.SolicitarModificacionAsync(dto, turistaId);

            return Ok(new { mensaje = "Solicitud registrada exitosamente" });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { mensaje = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}