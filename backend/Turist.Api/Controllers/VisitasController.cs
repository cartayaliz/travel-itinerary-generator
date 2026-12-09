using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Turist.Services.DTOs.Visita;
using Turist.Services.Interfaces;

namespace Turist.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VisitasController : ControllerBase
{
    private readonly IVisitaService _service;

    public VisitasController(IVisitaService service)
    {
        _service = service;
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

    [Authorize(Roles = "JefeOperaciones")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VisitaResponseDto>>> GetAll()
    {
        try
        {
            return Ok(await _service.GetAllAsync());
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [Authorize(Roles = "JefeOperaciones")]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<VisitaResponseDto>> GetById(int id)
    {
        try
        {
            return Ok(await _service.GetByIdAsync(id));
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
    [Authorize(Roles = "JefeOperaciones")]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] VisitaCreateDto dto)
    {
        try
        {
            await _service.CreateAsync(dto);
            return Ok(new { mensaje = "Visita creada" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [Authorize(Roles = "JefeOperaciones")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] VisitaCreateDto dto)
    {
        try
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [Authorize(Roles = "JefeOperaciones")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [Authorize(Roles = "GuiaTuristico")]
    [HttpGet("mis-itinerarios-guia")]
    public async Task<ActionResult<IEnumerable<VisitaResponseDto>>> GetMisItinerariosGuia()
    {
        try
        {
            var guiaId = ObtenerGuiaId();
            var visitas = await _service.GetByGuiaIdAsync(guiaId);

            return Ok(visitas);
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
    [HttpGet("mis-visitas")]
    public async Task<ActionResult<IEnumerable<VisitaResponseDto>>> GetMisVisitas()
    {
        try
        {
            var turistaId = ObtenerTuristaId();
            var visitas = await _service.GetByTuristaIdAsync(turistaId);

            return Ok(visitas);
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

    [Authorize(Roles = "Turista,GuiaTuristico")]
    [HttpPost("registrar")]
    public async Task<ActionResult> RegistrarVisita([FromBody] RegistrarVisitaDto dto)
    {
        try
        {
            int turistaId;

            if (User.IsInRole("GuiaTuristico"))
            {
                // Un guía registra la visita en nombre del turista indicado,
                // siempre que esté asignado al itinerario (validado en el servicio).
                turistaId = dto.TuristaID;

                if (turistaId <= 0)
                    throw new ArgumentException("Debes indicar un TuristaID válido.");
            }
            else
            {
                turistaId = ObtenerTuristaId();
            }

            await _service.RegistrarVisitaAsync(dto, turistaId);

            return Ok(new { mensaje = "Visita registrada exitosamente" });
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