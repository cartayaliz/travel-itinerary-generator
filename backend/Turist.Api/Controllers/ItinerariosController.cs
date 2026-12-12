using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Mappers;
using Turist.Services.DTOs.Parada;
using Microsoft.AspNetCore.Authorization;

namespace Turist.Api.Controllers;

using System.Security.Claims;
/// <summary>
/// Controlador de gestión de itinerarios.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ItinerariosController : ControllerBase
{
    private readonly IItinerarioService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Servicio de lógica de negocio.</param>
    public ItinerariosController(IItinerarioService service)
    {
        _service = service;
    }
    /// <summary>
    /// Obtiene todos los itinerarios.
    /// </summary>
    /// <returns>Lista de itinerarios; 500 si ocurre un error.</returns>
    [Authorize(Roles = "JefeOperaciones,GuiaTuristico")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ItinerarioResponseDto>>> GetAll()
    {
        try { return Ok(await _service.GetAllAsync()); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    /// <summary>
    /// Obtiene un itinerario por su identificador.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Itinerario encontrado; 404 si no existe.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ItinerarioResponseDto>> GetById(int id)
    {
        try { return Ok(await _service.GetByIdAsync(id)); }
        catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    /// <summary>
    /// Obtiene las paradas de un itinerario en orden de recorrido.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Paradas ordenadas; 404 si el itinerario no existe.</returns>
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
    /// <summary>
    /// Crea un itinerario.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] ItinerarioCreateDto dto)
    {
        try { await _service.CreateAsync(dto); return Ok(new { mensaje = "Itinerario creado" }); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    /// <summary>
    /// Actualiza un itinerario existente.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>204 si se actualizó; 400 si los datos no son válidos.</returns>
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] ItinerarioCreateDto dto)
    {
        try { await _service.UpdateAsync(id, dto); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    /// <summary>
    /// Elimina un itinerario.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>204 si se eliminó; 404 si no existe.</returns>
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        try { await _service.DeleteAsync(id); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }
    //==============
    // Endpoint para asignar paradas
    //==============
    /// <summary>
    /// Asigna paradas al itinerario con su número de orden.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Paradas y orden en que se visitan.</param>
    /// <returns>Mensaje de confirmación; 400 si la asignación no es válida.</returns>
    [HttpPost("{id:int}/paradas")]
    public async Task<ActionResult> AsignarParadas(int id, [FromBody] List<AsignarParadaAItinerarioDto> dto)
    {
        try { await _service.AsignarParadasAsync(id, dto); return Ok(new { mensaje = "Paradas asignadas" }); }
        catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
    //==============
    // Endpoint para asignar paquetes 
    //==============
    /// <summary>
    /// Asigna paquetes turísticos al itinerario.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Paquetes a asociar.</param>
    /// <returns>Mensaje de confirmación; 400 si la asignación no es válida.</returns>
    [HttpPost("{id:int}/paquetes")]
    public async Task<ActionResult> AsignarPaquetes(int id, [FromBody] List<AsignarPaqueteAItinerarioDto> dto)
    {
        try { await _service.AsignarPaquetesAsync(id, dto); return Ok(new { mensaje = "Paquetes asignados" }); }
        catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        catch (UnauthorizedAccessException ex) { return StatusCode(StatusCodes.Status403Forbidden, ex.Message); }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
    //==============
    // Endpoint para asignar turistas 
    //==============
    /// <summary>
    /// Asigna turistas al itinerario.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Turistas y fecha de incorporación.</param>
    /// <returns>Mensaje de confirmación; 404 si falta un recurso o 400 si la asignación no es válida.</returns>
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
    /// <summary>
    /// Genera un itinerario automáticamente con los parámetros indicados.
    /// </summary>
    /// <param name="dto">Parámetros de generación.</param>
    /// <returns>Itinerario generado; 400 si no se puede construir con esos parámetros.</returns>
    [HttpPost("generar-automatico")]
    public async Task<IActionResult> GenerarAutomatico([FromBody] ItineraryGenerationParametersDto dto)
    {
        try
        {
            var itinerarioCreado = await _service.GenerarItinerarioAutomaticoAsync(dto);

            var responseDto = ItinerarioMapper.ToResponseDto(itinerarioCreado);

            return Ok(responseDto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Obtiene los itinerarios del turista autenticado.
    /// </summary>
    /// <returns>Itinerarios del turista; 401 si no se puede identificar.</returns>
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