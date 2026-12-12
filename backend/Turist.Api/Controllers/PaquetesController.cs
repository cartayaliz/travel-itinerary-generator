using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Paquete;
using Turist.Services.Interfaces;

namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de gestión de paquetes turísticos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaquetesController : ControllerBase
{
    private readonly IPaqueteTuristicoService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Servicio de lógica de negocio.</param>
    public PaquetesController(IPaqueteTuristicoService service) => _service = service;

    /// <summary>
    /// Obtiene todos los paquetes turísticos.
    /// </summary>
    /// <returns>Lista de paquetes; 500 si ocurre un error.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PaqueteResponseDto>>> GetAll()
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
    /// Obtiene un paquete por su identificador.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Paquete encontrado; 404 si no existe.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PaqueteResponseDto>> GetById(int id)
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
    /// Crea un paquete turístico.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
    [Authorize(Roles = "JefeOperaciones")]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] PaqueteCreateDto dto)
    {
        try
        {
            await _service.CreateAsync(dto);
            return Ok(new { mensaje = "Paquete creado" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Actualiza un paquete existente.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>204 si se actualizó; 400 si los datos no son válidos.</returns>
    [Authorize(Roles = "JefeOperaciones")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] PaqueteCreateDto dto)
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
    /// Elimina un paquete turístico.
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
    /// Asigna categorías a un paquete turístico.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Categorías a asociar.</param>
    /// <returns>Mensaje de confirmación; 400 si la asignación no es válida.</returns>
    [Authorize(Roles = "JefeOperaciones")]
    [HttpPost("{id:int}/categorias")]
    public async Task<ActionResult> AsignarCategorias(
        int id,
        [FromBody] List<AsignarCategoriaDto> dto)
    {
        try
        {
            await _service.AsignarCategoriasAsync(
                id,
                dto.Select(d => d.CategoriaID).ToList()
            );

            return Ok(new { mensaje = "Categorías asignadas" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}