using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Usuario.Guia;
using Turist.Services.Interfaces;

namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de gestión de guías turísticos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "JefeOperaciones, admin")]
public class GuiasController : ControllerBase
{
    private readonly IGuiaService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Servicio de lógica de negocio.</param>
    public GuiasController(IGuiaService service) => _service = service;

    /// <summary>
    /// Obtiene todos los guías turísticos.
    /// </summary>
    /// <returns>Lista de guías; 500 si ocurre un error.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GuiaResponseDto>>> GetAll()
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
    /// Registra un nuevo guía turístico.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] GuiaCreateDto dto)
    {
        try
        {
            await _service.CreateAsync(dto);
            return Ok(new { mensaje = "Guía creado" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Asigna los paquetes autorizados a un guía.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Identificadores de los paquetes a autorizar.</param>
    /// <returns>Mensaje de confirmación; 400 si la asignación no es válida.</returns>
    [HttpPost("{id:int}/paquetes-autorizados")]
    public async Task<ActionResult> AsignarPaquetesAutorizados(
        int id,
        [FromBody] List<AsignarPaqueteAGuiaDto> dto)
    {
        try
        {
            await _service.AsignarPaquetesAutorizadosAsync(id, dto);
            return Ok(new { mensaje = "Paquetes autorizados asignados" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}