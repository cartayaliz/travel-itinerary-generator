using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Parada;
using Turist.Services.Interfaces;

namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de gestión de paradas.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ParadasController : ControllerBase
{
    private readonly IParadaService _paradaService;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="paradaService">Servicio de lógica de negocio de paradas.</param>
    public ParadasController(IParadaService paradaService)
    {
        _paradaService = paradaService;
    }

    /// <summary>
    /// Obtiene todas las paradas.
    /// </summary>
    /// <returns>Lista de paradas; 500 si ocurre un error.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ParadaResponseDto>>> GetAll()
    {
        try
        {
            return Ok(await _paradaService.GetAllAsync());
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    /// <summary>
    /// Obtiene una parada por su identificador.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Parada encontrada; 404 si no existe.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ParadaResponseDto>> GetById(int id)
    {
        try
        {
            return Ok(await _paradaService.GetByIdAsync(id));
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Crea una parada.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
    [Authorize(Roles = "GuiaTuristico")]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] ParadaCreateDto dto)
    {
        try
        {
            await _paradaService.CreateAsync(dto);
            return Ok(new { mensaje = "Parada creada exitosamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Actualiza una parada existente.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>204 si se actualizó; 400 si los datos no son válidos.</returns>
    [Authorize(Roles = "GuiaTuristico")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] ParadaCreateDto dto)
    {
        try
        {
            await _paradaService.UpdateAsync(id, dto);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Elimina una parada.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>204 si se eliminó; 404 si no existe.</returns>
    [Authorize(Roles = "GuiaTuristico")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _paradaService.DeleteAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
}