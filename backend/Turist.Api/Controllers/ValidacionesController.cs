using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Validacion;
using Turist.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de validaciones de itinerarios.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "JefeOperaciones")]
public class ValidacionesController : ControllerBase
{
    private readonly IValidacionService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Servicio de lógica de negocio.</param>
    public ValidacionesController(IValidacionService service) => _service = service;

    /// <summary>
    /// Obtiene todas las validaciones.
    /// </summary>
    /// <returns>Lista de validaciones; 500 si ocurre un error.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ValidacionResponseDto>>> GetAll()
    {
        try { return Ok(await _service.GetAllAsync()); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    /// <summary>
    /// Obtiene una validación por su identificador.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Validación encontrada; 404 si no existe.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ValidacionResponseDto>> GetById(int id)
    {
        try { return Ok(await _service.GetByIdAsync(id)); }
        catch (Exception ex) { return NotFound(ex.Message); }
    }

    /// <summary>
    /// Crea una validación.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] ValidacionCreateDto dto)
    {
        try { await _service.CreateAsync(dto); return Ok(new { mensaje = "Validación creada" }); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    /// <summary>
    /// Actualiza una validación existente.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>204 si se actualizó; 400 si los datos no son válidos.</returns>
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] ValidacionCreateDto dto)
    {
        try { await _service.UpdateAsync(id, dto); return NoContent(); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    /// <summary>
    /// Elimina una validación.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>204 si se eliminó; 404 si no existe.</returns>
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        try { await _service.DeleteAsync(id); return NoContent(); }
        catch (Exception ex) { return NotFound(ex.Message); }
    }

    /// <summary>
    /// Registra la validación de un itinerario por parte de un jefe de operaciones.
    /// </summary>
    /// <param name="jefeId">Identificador del jefe de operaciones.</param>
    /// <param name="request">Datos de la validación.</param>
    /// <returns>Mensaje de confirmación; 404 si falta un recurso o 400 si la validación no es válida.</returns>
    [HttpPost("jefes/{jefeId}/validar")]
    public async Task<ActionResult> ValidarItinerario(int jefeId, [FromBody] ValidacionItinerarioDto request)
    {
        try
        {
            // Delegamos al servicio pasando el jefeId de la ruta y el DTO
            await _service.ValidacionJefeDeOperaciones(jefeId, request);

            return Ok(new { mensaje = "Validación registrada exitosamente." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
    /**
 * Obtiene los itinerarios con su última validación
 * y los datos del guía para el panel de operaciones.
 */
    [HttpGet("itinerarios-para-validar")]
    public async Task<ActionResult<IEnumerable<ItinerarioParaValidarDto>>>
        GetItinerariosParaValidar()
    {
        try
        {
            var resultado = await _service.ObtenerItinerariosParaValidarAsync();

            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = ex.Message });
        }
    }
}