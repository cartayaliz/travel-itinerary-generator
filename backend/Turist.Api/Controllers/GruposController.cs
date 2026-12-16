using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Grupo;
using Turist.Services.Interfaces.Grupos;

namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de gestión de grupos de turistas.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GruposController : ControllerBase
{
    private readonly IGrupoService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Fachada de gestión de grupos.</param>
    public GruposController(IGrupoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene todos los grupos.
    /// </summary>
    /// <returns>Lista de grupos; 500 si ocurre un error.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GrupoResponseDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    /// <summary>
    /// Obtiene un grupo por su identificador.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Grupo encontrado; 404 si no existe.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GrupoResponseDto>> GetById(int id)
    {
        return Ok(await _service.GetByIdAsync(id));
    }

    /// <summary>
    /// Crea un grupo.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
    [Authorize(Roles = "JefeOperaciones,GuiaTuristico")]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] GrupoCreateDto dto)
    {
        await _service.CreateAsync(dto);
        return Ok(new { mensaje = "Grupo creado exitosamente" });
    }

    /// <summary>
    /// Actualiza un grupo existente.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>204 si se actualizó; 400 si los datos no son válidos.</returns>
    [Authorize(Roles = "JefeOperaciones,GuiaTuristico")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] GrupoCreateDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Reemplaza los miembros del grupo: los indicados entran (aunque
    /// estuvieran en otro grupo) y los actuales que falten quedan sin grupo.
    /// </summary>
    /// <param name="id">Identificador del grupo.</param>
    /// <param name="dto">Nueva lista completa de miembros.</param>
    /// <returns>Mensaje de confirmación; 404 si el grupo o un turista no existe.</returns>
    [Authorize(Roles = "JefeOperaciones,GuiaTuristico")]
    [HttpPut("{id:int}/turistas")]
    public async Task<ActionResult> ReemplazarMiembros(
        int id, [FromBody] GrupoMiembrosDto dto)
    {
        await _service.ReemplazarMiembrosAsync(id, dto.TuristaIds);
        return Ok(new { mensaje = "Miembros del grupo actualizados exitosamente" });
    }

    /// <summary>
    /// Elimina un grupo, liberando antes a sus miembros (quedan sin grupo).
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>204 si se eliminó; 404 si no existe.</returns>
    [Authorize(Roles = "JefeOperaciones,GuiaTuristico")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
