using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Parada;
using Turist.Services.Interfaces;
using System.Security.Claims;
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
    private bool EsJefe() => User.IsInRole("JefeOperaciones");

    private int ObtenerUsuarioId()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(id, out var usuarioId) || usuarioId <= 0)
            throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");
        return usuarioId;
    }

    // El jefe puede gestionar cualquier parada; el guía, solo las suyas.
    private async Task<bool> PuedeGestionarAsync(int paradaId)
    {
        if (EsJefe()) return true;
        var parada = await _paradaService.GetByIdAsync(paradaId);
        return parada.GuiaID == ObtenerUsuarioId();
    }
    /// <summary>
    /// Obtiene todas las paradas.
    /// </summary>
    /// <returns>Lista de paradas; 500 si ocurre un error.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ParadaResponseDto>>> GetAll()
    {
        return Ok(await _paradaService.GetAllAsync());
    }

    /// <summary>
    /// Obtiene una parada por su identificador.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Parada encontrada; 404 si no existe.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ParadaResponseDto>> GetById(int id)
    {
        return Ok(await _paradaService.GetByIdAsync(id));
    }

    /// <summary>
    /// Crea una parada.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] ParadaCreateDto dto)
    {
        var datos = EsJefe() ? dto : dto with { GuiaID = ObtenerUsuarioId() };
        await _paradaService.CreateAsync(datos);
        return Ok(new { mensaje = "Parada creada exitosamente" });
    }

    /// <summary>
    /// Actualiza una parada existente.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>204 si se actualizó; 400 si los datos no son válidos.</returns>
     [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] ParadaCreateDto dto)
    {
        if (!await PuedeGestionarAsync(id)) return Forbid();

        var datos = EsJefe() ? dto : dto with { GuiaID = ObtenerUsuarioId() };
        await _paradaService.UpdateAsync(id, datos);
        return NoContent();
    }

    /// <summary>
    /// Elimina una parada.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>204 si se eliminó; 404 si no existe.</returns>
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        if (!await PuedeGestionarAsync(id)) return Forbid();

        await _paradaService.DeleteAsync(id);
        return NoContent();
    }
}
