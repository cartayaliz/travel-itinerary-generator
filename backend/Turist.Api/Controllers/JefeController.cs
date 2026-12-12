using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Usuario.Jefe;
using Turist.Services.Interfaces;

namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de alta de jefes de operaciones.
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
    public JefesController(IJefeService service) => _service = service;

    /// <summary>
    /// Registra un nuevo jefe de operaciones.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] JefeCreateDto dto)
    {
        try
        {
            await _service.CreateAsync(dto);
            return Ok(new { mensaje = "Jefe creado" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}