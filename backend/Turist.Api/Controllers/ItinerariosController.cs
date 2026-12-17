using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Mappers;
using Turist.Services.DTOs.Parada;
using Microsoft.AspNetCore.Authorization;
using Turist.Services.DTOs.Paquete;
using Turist.Services.Interfaces;
using Turist.Services.DTOs.Usuario.Turista;
using Turist.Domain.Interfaces.Repositories;
using System.Security.Claims;

namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de gestión de itinerarios.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ItinerariosController : ControllerBase
{
    private readonly IItinerarioService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Servicio de lógica de negocio.</param>
    public ItinerariosController(IItinerarioService service)
    {
        _service = service;
    }

    private bool EsJefe() => User.IsInRole("JefeOperaciones");

    private int ObtenerUsuarioId()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(id, out var usuarioId) || usuarioId <= 0)
            throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");

        return usuarioId;
    }

    private async Task<bool> PuedeGestionarAsync(int itinerarioId)
    {
        if (EsJefe()) return true;

        var itinerario = await _service.GetByIdAsync(itinerarioId);
        return itinerario.GuiaID == ObtenerUsuarioId();
    }

    /// <summary>
    /// Obtiene todos los itinerarios.
    /// </summary>
    /// <returns>Lista de itinerarios; 500 si ocurre un error.</returns>
    [Authorize(Roles = "JefeOperaciones,GuiaTuristico")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ItinerarioResponseDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    /// <summary>
    /// Obtiene un itinerario por su identificador.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Itinerario encontrado; 404 si no existe.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ItinerarioResponseDto>> GetById(int id)
    {
        return Ok(await _service.GetByIdAsync(id));
    }

    /// <summary>
    /// Obtiene las paradas de un itinerario en orden de recorrido.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>Paradas ordenadas; 404 si el itinerario no existe.</returns>
    [HttpGet("{id:int}/paradas")]
    public async Task<ActionResult<IEnumerable<ParadaResponseDto>>> GetParadas(int id)
    {
        return Ok(await _service.GetParadasAsync(id));
    }

    /// <summary>
    /// Crea un itinerario.
    /// </summary>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>Mensaje de confirmación; 400 si los datos no son válidos.</returns>
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] ItinerarioCreateDto dto)
    {
        var datos = EsJefe() ? dto : dto with { GuiaID = ObtenerUsuarioId() };

        await _service.CreateAsync(datos);
        return Ok(new { mensaje = "Itinerario creado" });
    }

    /// <summary>
    /// Actualiza un itinerario existente.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Datos de la solicitud.</param>
    /// <returns>204 si se actualizó; 400 si los datos no son válidos; 403 si el itinerario pertenece a otro guía.</returns>
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] ItinerarioCreateDto dto)
    {
        if (!await PuedeGestionarAsync(id)) return Forbid();

        var datos = EsJefe() ? dto : dto with { GuiaID = ObtenerUsuarioId() };

        await _service.UpdateAsync(id, datos);
        return NoContent();
    }

    /// <summary>
    /// Elimina un itinerario.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <returns>204 si se eliminó; 404 si no existe; 403 si pertenece a otro guía.</returns>
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        if (!await PuedeGestionarAsync(id)) return Forbid();

        await _service.DeleteAsync(id);
        return NoContent();
    }

    //==============
    // Endpoint para asignar paradas
    //==============

    /// <summary>
    /// Asigna paradas al itinerario con su número de orden.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Paradas y orden en que se visitan.</param>
    /// <returns>Mensaje de confirmación; 400 si la asignación no es válida; 403 si el itinerario pertenece a otro guía.</returns>
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpPost("{id:int}/paradas")]
    public async Task<ActionResult> AsignarParadas(
        int id,
        [FromBody] List<AsignarParadaAItinerarioDto> dto)
    {
        if (!await PuedeGestionarAsync(id)) return Forbid();

        await _service.AsignarParadasAsync(id, dto);
        return Ok(new { mensaje = "Paradas asignadas" });
    }

    //==============
    // Endpoint para asignar paquetes
    //==============

    /// <summary>
    /// Asigna paquetes turísticos al itinerario.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Paquetes a asociar.</param>
    /// <returns>Mensaje de confirmación; 400 si la asignación no es válida; 403 si el itinerario pertenece a otro guía.</returns>
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpPost("{id:int}/paquetes")]
    public async Task<ActionResult> AsignarPaquetes(
        int id,
        [FromBody] List<AsignarPaqueteAItinerarioDto> dto)
    {
        if (!await PuedeGestionarAsync(id)) return Forbid();

        await _service.AsignarPaquetesAsync(id, dto);
        return Ok(new { mensaje = "Paquetes asignados" });
    }

    //==============
    // Endpoint para asignar turistas
    //==============

    /// <summary>
    /// Asigna turistas al itinerario y los deja en un grupo de viaje.
    /// </summary>
    /// <param name="id">Identificador del recurso.</param>
    /// <param name="dto">Turistas y fecha de incorporación.</param>
    /// <param name="grupoId">Identificador de un grupo existente (opcional, tiene prioridad sobre <paramref name="nombreGrupo"/>).</param>
    /// <param name="nombreGrupo">Nombre de un grupo existente; si no existe, se crea (opcional).</param>
    /// <returns>Mensaje de confirmación; 404 si falta un recurso, 400 si la asignación no es válida o 403 si el itinerario pertenece a otro guía.</returns>
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpPost("{id:int}/turistas")]
    public async Task<ActionResult> AsignarTuristas(
        int id,
        [FromBody] List<AsignarTuristaAItinerarioDto> dto,
        [FromQuery] int? grupoId = null,
        [FromQuery] string? nombreGrupo = null)
    {
        if (!await PuedeGestionarAsync(id)) return Forbid();

        // El controlador recibe la petición HTTP y la delega al Service.
        await _service.AsignarTuristasAsync(id, dto, grupoId, nombreGrupo);
        return Ok(new { mensaje = "Turistas asignados exitosamente" });
    }

    //==============
    // Endpoint para desapasignar turistas
    //==============

    /// <summary>
    /// Elimina la asignación de los turistas indicados de un itinerario.
    /// </summary>
    /// <param name="id">Identificador del itinerario.</param>
    /// <param name="turistaIds">Identificadores de los turistas a desapasignar.</param>
    /// <returns>Mensaje de confirmación; 404 si el itinerario no existe; 403 si pertenece a otro guía.</returns>
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpDelete("{id:int}/turistas")]
    public async Task<ActionResult> DesasignarTuristas(
        int id,
        [FromBody] List<int> turistaIds)
    {
        if (!await PuedeGestionarAsync(id)) return Forbid();

        if (turistaIds == null || !turistaIds.Any())
            return BadRequest(new { mensaje = "Debes indicar al menos un ID de turista." });

        await _service.DesasignarTuristasAsync(id, turistaIds);
        return Ok(new { mensaje = "Turistas desasignados exitosamente" });
    }

    /// <summary>
    /// Obtiene los turistas asignados a un itinerario con sus nombres de usuario.
    /// </summary>
    /// <param name="id">Identificador del itinerario.</param>
    /// <param name="itinerarioRepository">Repositorio utilizado para consultar los turistas asignados.</param>
    /// <returns>Lista de turistas asignados.</returns>
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpGet("{id:int}/turistas")]
    public async Task<ActionResult<IEnumerable<TuristaResponseDto>>> ObtenerTuristasAsignados(
        int id,
        [FromServices] IItinerarioRepository itinerarioRepository)
    {
        if (!await PuedeGestionarAsync(id)) return Forbid();

        var turistas = await itinerarioRepository.GetTuristasAsignadosAsync(id);

        var resultado = turistas.Select(t => new TuristaResponseDto(
            t.UsuarioID, t.Nombre, t.UserName, t.Edad, t.GrupoID
        ));

        return Ok(resultado);
    }

    /// <summary>
    /// Desasigna turistas de un itinerario utilizando sus nombres de usuario.
    /// </summary>
    /// <param name="id">Identificador del itinerario.</param>
    /// <param name="userNames">Nombres de usuario de los turistas que se desean desasignar.</param>
    /// <param name="turistaService">Servicio utilizado para obtener los identificadores de los turistas.</param>
    /// <returns>Respuesta HTTP de la operación de desasignación.</returns>
    [HttpDelete("{id:int}/turistas-por-username")]
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    public async Task<IActionResult> DesasignarTuristasPorUserName(
        int id,
        [FromBody] List<string> userNames,
        [FromServices] ITuristaService turistaService)
    {
        var turistaIds = new List<int>();

        foreach (var userName in userNames)
        {
            turistaIds.Add(await turistaService.ObtenerIdPorUserNameAsync(userName));
        }

        return await DesasignarTuristas(id, turistaIds);
    }

    //==============
    // Endpoint para generar itinerarios de forma automática
    //==============

    /// <summary>
    /// Genera un itinerario automáticamente con los parámetros indicados.
    /// </summary>
    /// <param name="dto">Parámetros de generación.</param>
    /// <returns>Itinerario generado; 400 si no se puede construir con esos parámetros.</returns>
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpPost("generar-automatico")]
    public async Task<IActionResult> GenerarAutomatico(
        [FromBody] ItineraryGenerationParametersDto dto)
    {
        var datos = EsJefe() ? dto : dto with { GuiaID = ObtenerUsuarioId() };

        var itinerarioCreado = await _service.GenerarItinerarioAutomaticoAsync(datos);

        var responseDto = ItinerarioMapper.ToResponseDto(itinerarioCreado);

        return Ok(responseDto);
    }

    /// <summary>
    /// Obtiene los itinerarios del turista autenticado.
    /// </summary>
    /// <returns>Itinerarios del turista; 401 si no se puede identificar.</returns>
    [Authorize(Roles = "Turista")]
    [HttpGet("mis-itinerarios")]
    public async Task<ActionResult<IEnumerable<MiItinerarioDto>>> GetMisItinerarios()
    {
        var turistaId = ObtenerUsuarioId();

        var itinerarios = await _service.GetByTuristaIdAsync(turistaId);

        return Ok(itinerarios);
    }

    /// <summary>
    /// Registra y procesa la cancelación de una parada dentro de un itinerario,
    /// sustituyéndola por una alternativa válida.
    /// </summary>
    /// <param name="dto">Información de la parada cancelada y parámetros de búsqueda de alternativas.</param>
    /// <returns>Respuesta HTTP con el itinerario actualizado o el error correspondiente; 403 si el itinerario pertenece a otro guía.</returns>
    [Authorize(Roles = "GuiaTuristico,JefeOperaciones")]
    [HttpPost("cancelar-parada")]
    public async Task<IActionResult> CancelarParada(
        [FromBody] CancelarParadaItinerarioDto dto)
    {
        if (!await PuedeGestionarAsync(dto.ItinerarioId)) return Forbid();

        var itinerarioActualizado = await _service.ReemplazarParadaCanceladaAsync(dto);
        return Ok(itinerarioActualizado);
    }

    /// <summary>
    /// Devuelve únicamente los itinerarios del guía autenticado.
    /// El identificador se obtiene del JWT, nunca de la petición.
    /// </summary>
    /// <returns>Lista de itinerarios del guía autenticado.</returns>
    [Authorize(Roles = "GuiaTuristico")]
    [HttpGet("mis-itinerarios-guia")]
    public async Task<ActionResult<IEnumerable<ItinerarioResponseDto>>> GetMisItinerariosGuia()
    {
        var guiaId = ObtenerUsuarioId();

        var itinerarios = await _service.GetByGuiaIdAsync(guiaId);

        return Ok(itinerarios);
    }
}
