using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Turist.Services.DTOs.Visita;
using Turist.Services.Interfaces;

namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de visitas a paradas.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VisitasController : ControllerBase
{
    private readonly IVisitaService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Servicio de lógica de negocio.</param>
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

    /// <summary>
    /// Obtiene todas las visitas.
    /// </summary>
    /// <returns>Lista de visitas; 500 si ocurre un error.</returns>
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
    /// <summary>
    /// Obtiene una visita por su identificador.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Visita encontrada; 404 si no existe.</returns>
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
    /// <summary>
    /// Crea una visita.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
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
    /// <summary>
    /// Actualiza una visita existente.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>204 si se actualizó; 400 si los datos no son válidos.</returns>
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
    /// <summary>
    /// Elimina una visita.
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
    /// Obtiene las visitas de los itinerarios del guía autenticado.
    /// </summary>
    /// <returns>Visitas del guía; 401 si no se puede identificar.</returns>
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

    /// <summary>
    /// Obtiene las visitas del turista autenticado.
    /// </summary>
    /// <returns>Visitas del turista; 401 si no se puede identificar.</returns>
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

    /// <summary>
    /// Registra una visita; un guía puede hacerlo a nombre de un turista asignado.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 401 si no se puede identificar o 400 si la visita no es válida.</returns>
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