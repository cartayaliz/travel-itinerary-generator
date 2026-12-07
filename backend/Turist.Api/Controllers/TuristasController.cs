using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Usuario.Turista;
using Turist.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace Turist.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TuristasController : ControllerBase
{
    private readonly ITuristaService _service;

    public TuristasController(ITuristaService service) => _service = service;
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] TuristaCreateDto dto)
    {
        try { await _service.CreateAsync(dto); return Ok(new { mensaje = "Turista creado" }); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
    [Authorize(Roles = "GuiaTuristico")]
    [HttpPost("{id:int}/paquetes")]
    public async Task<ActionResult> AsignarPaquetes(int id, [FromBody] List<AsignarPaqueteATuristaDto> dto)
{
    var usuarioIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (!int.TryParse(usuarioIdClaim, out var guiaId) || guiaId <= 0)
    {
        return Unauthorized(new { mensaje = "No se pudo identificar al guía autenticado." });
    }

    try
    {
        await _service.AsignarPaquetesAsync(id, dto, guiaId);
        return Ok(new { mensaje = "Paquetes asignados" });
    }
    catch (UnauthorizedAccessException ex)
    {
        return StatusCode(StatusCodes.Status403Forbidden, new { mensaje = ex.Message });
    }
    catch (Exception ex)
    {
        return BadRequest(new { mensaje = ex.Message });
    }
}
}