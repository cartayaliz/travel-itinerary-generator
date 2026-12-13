using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Turist.Services.DTOs.Visita;
using Turist.Services.Exceptions;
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
        return Ok(await _service.GetAllAsync());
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
        return Ok(await _service.GetByIdAsync(id));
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
        await _service.CreateAsync(dto);
        return Ok(new { mensaje = "Visita creada" });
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
        await _service.UpdateAsync(id, dto);
        return NoContent();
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
        await _service.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Obtiene las visitas de los itinerarios del guía autenticado.
    /// </summary>
    /// <returns>Visitas del guía; 401 si no se puede identificar.</returns>
    [Authorize(Roles = "GuiaTuristico")]
    [HttpGet("mis-itinerarios-guia")]
    public async Task<ActionResult<IEnumerable<VisitaResponseDto>>> GetMisItinerariosGuia()
    {
        var guiaId = ObtenerGuiaId();
        var visitas = await _service.GetByGuiaIdAsync(guiaId);

        return Ok(visitas);
    }

    /// <summary>
    /// Obtiene las visitas del turista autenticado.
    /// </summary>
    /// <returns>Visitas del turista; 401 si no se puede identificar.</returns>
    [Authorize(Roles = "Turista")]
    [HttpGet("mis-visitas")]
    public async Task<ActionResult<IEnumerable<VisitaResponseDto>>> GetMisVisitas()
    {
        var turistaId = ObtenerTuristaId();
        var visitas = await _service.GetByTuristaIdAsync(turistaId);

        return Ok(visitas);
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
        int turistaId;

        if (User.IsInRole("GuiaTuristico"))
        {
            // Un guía registra la visita en nombre del turista indicado,
            // siempre que esté asignado al itinerario (validado en el servicio).
            turistaId = dto.TuristaID;

            if (turistaId <= 0)
                throw new ReglaDeNegocioException("Debes indicar un TuristaID válido.");
        }
        else
        {
            turistaId = ObtenerTuristaId();
        }

        await _service.RegistrarVisitaAsync(dto, turistaId);

        return Ok(new { mensaje = "Visita registrada exitosamente" });
    }
}
