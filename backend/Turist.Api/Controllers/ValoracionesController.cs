using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Valoracion;
using Turist.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Turist.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ValoracionesController : ControllerBase
{
    private readonly IValoracionService _service;

    public ValoracionesController(IValoracionService service)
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
    [Authorize(Roles = "JefeOperaciones")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ValoracionResponseDto>>> GetAll()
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
    public async Task<ActionResult<ValoracionResponseDto>> GetById(int id)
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
    public async Task<ActionResult> Create([FromBody] ValoracionCreateDto dto)
    {
        try
        {
            await _service.CreateAsync(dto);
            return Ok(new { mensaje = "Valoración creada exitosamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [Authorize(Roles = "JefeOperaciones")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] ValoracionCreateDto dto)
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

    [Authorize(Roles = "Turista")]
    [HttpGet("mis-valoraciones")]
    public async Task<ActionResult<IEnumerable<ValoracionResponseDto>>> GetMisValoraciones()
    {
        try
        {
            var turistaId = ObtenerTuristaId();
            return Ok(await _service.GetByTuristaIdAsync(turistaId));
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

    //================
    //Endpoid para que un turista deje una valoracion
    //===============
    [Authorize(Roles = "Turista")]
    [HttpPost("valorar")]
    public async Task<ActionResult> Valorar([FromBody] ValorarDto dto)
    {
        try
        {
            var turistaId = ObtenerTuristaId();
            await _service.ValorarAsync(dto, turistaId);
            return Ok(new { mensaje = "Valoración registrada exitosamente" });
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