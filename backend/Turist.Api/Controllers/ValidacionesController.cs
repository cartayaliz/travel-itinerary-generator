using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Validacion;
using Turist.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de validaciones de itinerarios.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "JefeOperaciones")]
public class ValidacionesController : ControllerBase
{
    private readonly IValidacionService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Servicio de lógica de negocio.</param>
    public ValidacionesController(IValidacionService service) => _service = service;

    /// <summary>
    /// Obtiene todas las validaciones.
    /// </summary>
    /// <returns>Lista de validaciones; 500 si ocurre un error.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ValidacionResponseDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    /// <summary>
    /// Obtiene una validación por su identificador.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Validación encontrada; 404 si no existe.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ValidacionResponseDto>> GetById(int id)
    {
        return Ok(await _service.GetByIdAsync(id));
    }

    /// <summary>
    /// Crea una validación.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] ValidacionCreateDto dto)
    {
        await _service.CreateAsync(dto);
        return Ok(new { mensaje = "Validación creada" });
    }

    /// <summary>
    /// Actualiza una validación existente.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>204 si se actualizó; 400 si los datos no son válidos.</returns>
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] ValidacionCreateDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Elimina una validación.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>204 si se eliminó; 404 si no existe.</returns>
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Registra la validación de un itinerario por parte de un jefe de operaciones.
    /// </summary>
    /// <param name="request">Datos de la validación.</param>
    /// <returns>Mensaje de confirmación; 404 si falta un recurso o 400 si la validación no es válida.</returns>
    /// <exception cref="UnauthorizedAccessException">Si no se puede identificar al jefe autenticado a partir del token.</exception>
    ///la clase ya tiene [Authorize(Roles JefeOperaciones)], así que solo un jefe llega hasta aquí, el menor igual 0 deja fuera a la cuenta admin
   [HttpPost("validar")]
      public async Task<ActionResult> ValidarItinerario([FromBody] ValidacionItinerarioDto request)
      {
          var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
          if (!int.TryParse(id, out var jefeId) || jefeId <= 0)
              throw new UnauthorizedAccessException("No se pudo identificar al jefe autenticado.");

          await _service.ValidacionJefeDeOperaciones(jefeId, request);
        return Ok(new { mensaje = "Validación registrada exitosamente." });
    }
    /**
 * Obtiene los itinerarios con su última validación
 * y los datos del guía para el panel de operaciones.
 */
    [HttpGet("itinerarios-para-validar")]
    public async Task<ActionResult<IEnumerable<ItinerarioParaValidarDto>>>
        GetItinerariosParaValidar()
    {
        var resultado = await _service.ObtenerItinerariosParaValidarAsync();

        return Ok(resultado);
    }
}