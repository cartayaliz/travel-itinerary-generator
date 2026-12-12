using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Valoracion;
using Turist.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de valoraciones.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ValoracionesController : ControllerBase
{
    private readonly IValoracionService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Servicio de lógica de negocio.</param>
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
    /// <summary>
    /// Obtiene todas las valoraciones.
    /// </summary>
    /// <returns>Lista de valoraciones; 500 si ocurre un error.</returns>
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
    /// <summary>
    /// Obtiene una valoración por su identificador.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Valoración encontrada; 404 si no existe.</returns>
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
    /// <summary>
    /// Crea una valoración.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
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
    /// <summary>
    /// Actualiza una valoración existente.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>204 si se actualizó; 400 si los datos no son válidos.</returns>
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
    /// <summary>
    /// Elimina una valoración.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>204 si se eliminó; 404 si no existe.</returns>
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

    /// <summary>
    /// Obtiene las valoraciones del turista autenticado.
    /// </summary>
    /// <returns>Valoraciones del turista; 401 si no se puede identificar.</returns>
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
    /// <summary>
    /// Registra una valoración a nombre del turista autenticado.
    /// </summary>
    /// <param name="dto">Itinerario o visita valorados, puntuación y comentario.</param>
    /// <returns>Mensaje de confirmación; 401 si no se puede identificar o 400 si los datos no son válidos.</returns>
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