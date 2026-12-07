using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Interfaces;
using Turist.Services.Mappers;
using Turist.Services.DTOs.Parada;
using Microsoft.AspNetCore.Authorization;
namespace Turist.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
[ApiController]
[Route("api/[controller]")]

public class ItinerariosController : ControllerBase
{
    private readonly IItinerarioService _service;

    public ItinerariosController(IItinerarioService service)
    {
        _service = service;
    }
    [Authorize(Roles = "JefeOperaciones,GuiaTuristico")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ItinerarioResponseDto>>> GetAll()
    {
        try { return Ok(await _service.GetAllAsync()); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ItinerarioResponseDto>> GetById(int id)
    {
        try { return Ok(await _service.GetByIdAsync(id)); }
        catch (Exception ex) { return NotFound(ex.Message); }
    }

    [HttpGet("{id:int}/paradas")]
    public async Task<ActionResult<IEnumerable<ParadaResponseDto>>> GetParadas(int id)
    {
        try
        {
            return Ok(await _service.GetParadasAsync(id));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] ItinerarioCreateDto dto)
    {
        try { await _service.CreateAsync(dto); return Ok(new { mensaje = "Itinerario creado" }); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] ItinerarioCreateDto dto)
    {
        try { await _service.UpdateAsync(id, dto); return NoContent(); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        try { await _service.DeleteAsync(id); return NoContent(); }
        catch (Exception ex) { return NotFound(ex.Message); }
    }
    //==============
    // Endpoint para asignar paradas
    //==============
    [HttpPost("{id:int}/paradas")]
    public async Task<ActionResult> AsignarParadas(int id, [FromBody] List<AsignarParadaAItinerarioDto> dto)
    {
        try { await _service.AsignarParadasAsync(id, dto); return Ok(new { mensaje = "Paradas asignadas" }); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
    //==============
    // Endpoint para asignar paquetes 
    //==============
    [HttpPost("{id:int}/paquetes")]
    public async Task<ActionResult> AsignarPaquetes(int id, [FromBody] List<AsignarPaqueteAItinerarioDto> dto)
    {
        try { await _service.AsignarPaquetesAsync(id, dto); return Ok(new { mensaje = "Paquetes asignados" }); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
    //==============
    // Endpoint para asignar turistas 
    //==============
    [HttpPost("{id:int}/turistas")]
    public async Task<ActionResult> AsignarTuristas(int id, [FromBody] List<AsignarTuristaAItinerarioDto> dto)
    {
        try
        {
            // El controlador recibe la petición HTTP y la delega al Service
            await _service.AsignarTuristasAsync(id, dto);
            return Ok(new { mensaje = "Turistas asignados exitosamente" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    //==============
    // Endpoint para generar itinerarios de forma automática 
    //==============
    [HttpPost("generar-automatico")]
    public async Task<IActionResult> GenerarAutomatico([FromBody] ItineraryGenerationParametersDto dto)
    {
        try
        {
            var itinerarioCreado = await _service.GenerarItinerarioAutomaticoAsync(dto);

            var responseDto = ItinerarioMapper.ToResponseDto(itinerarioCreado);

            return Ok(responseDto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [Authorize(Roles = "Turista")]
    [HttpGet("mis-itinerarios")]
    public async Task<ActionResult<IEnumerable<MiItinerarioDto>>> GetMisItinerarios()
    {
        var usuarioIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(usuarioIdClaim, out var turistaId))
        {
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar al turista autenticado."
            });
        }

        var itinerarios = await _service.GetByTuristaIdAsync(turistaId);

        return Ok(itinerarios);
    }
    /// <summary>
    /// Registra y procesa la cancelación de una parada dentro de un itinerario, sustituyéndola por una alternativa válida.
    /// </summary>
    /// <param name="dto">Información de la parada cancelada y parámetros de búsqueda de alternativas.</param>
    /// <returns>Respuesta HTTP con el itinerario actualizado o el error correspondiente.</returns>
    [HttpPost("cancelar-parada")]
    public async Task<IActionResult> CancelarParada([FromBody] CancelarParadaItinerarioDto dto)
    {
        try
        {
            var itinerarioActualizado = await _service.ReemplazarParadaCanceladaAsync(dto);
            return Ok(itinerarioActualizado);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /**
 * Devuelve únicamente los itinerarios del guía autenticado.
 * El identificador se obtiene del JWT, nunca de la petición.
 */
    [Authorize(Roles = "GuiaTuristico")]
    [HttpGet("mis-itinerarios-guia")]
    public async Task<ActionResult<IEnumerable<ItinerarioResponseDto>>> GetMisItinerariosGuia()
    {
        var usuarioIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(usuarioIdClaim, out var guiaId))
        {
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar al guía autenticado."
            });
        }

        var itinerarios = await _service.GetByGuiaIdAsync(guiaId);

        return Ok(itinerarios);
    }
}