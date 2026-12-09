using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Modificacion;
using Turist.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Turist.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ModificacionesController : ControllerBase
{
    private readonly IModificacionService _service;

    public ModificacionesController(IModificacionService service)
    {
        _service = service;
    }
    [Authorize(Roles = "JefeOperaciones")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ModificacionResponseDto>>> GetAll()
    {
        try { return Ok(await _service.GetAllAsync()); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }
    [Authorize(Roles = "JefeOperaciones")]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ModificacionResponseDto>> GetById(int id)
    {
        try { return Ok(await _service.GetByIdAsync(id)); }
        catch (Exception ex) { return NotFound(ex.Message); }
    }
    [Authorize(Roles = "JefeOperaciones")]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] ModificacionCreateDto dto)
    {
        try { await _service.CreateAsync(dto); return Ok(new { mensaje = "Modificación creada" }); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
    [Authorize(Roles = "JefeOperaciones")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] ModificacionCreateDto dto)
    {
        try { await _service.UpdateAsync(id, dto); return NoContent(); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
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