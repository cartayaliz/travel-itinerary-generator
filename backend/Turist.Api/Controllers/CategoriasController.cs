using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Categoria;
using Turist.Services.Interfaces;

namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de gestión de categorías.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Servicio de lógica de negocio.</param>
    public CategoriasController(ICategoriaService service) => _service = service;

    /// <summary>
    /// Obtiene todas las categorías.
    /// </summary>
    /// <returns>Lista de categorías; 500 si ocurre un error.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaResponseDto>>> GetAll()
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
    /// Obtiene una categoría por su identificador.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Categoría encontrada; 404 si no existe.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaResponseDto>> GetById(int id)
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
    /// Crea una categoría.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
    [Authorize(Roles = "JefeOperaciones")]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CategoriaCreateDto dto)
    {
        try
        {
            await _service.CreateAsync(dto);
            return Ok(new { mensaje = "Categoría creada" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Actualiza una categoría existente.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>204 si se actualizó; 400 si los datos no son válidos.</returns>
    [Authorize(Roles = "JefeOperaciones")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] CategoriaCreateDto dto)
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
    /// Elimina una categoría.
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
}