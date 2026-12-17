using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Usuario.Jefe;
using Turist.Services.Interfaces;

namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de gestión de jefes de operaciones.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "JefeOperaciones, admin")]
public class JefesController : ControllerBase
{
    private readonly IJefeService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Servicio de lógica de negocio.</param>
    public JefesController(IJefeService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene todos los jefes de operaciones registrados.
    /// </summary>
    /// <returns>Lista de jefes de operaciones.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<JefeResponseDto>>> GetAll()
    {
        var jefes = await _service.GetAllAsync();
        return Ok(jefes);
    }

    /// <summary>
    /// Registra un nuevo jefe de operaciones.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación.</returns>
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] JefeCreateDto dto)
    {
        await _service.CreateAsync(dto);
        return Ok(new { mensaje = "Jefe creado" });
    }
}
