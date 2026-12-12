using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Turist.Services.DTOs.Reporte;
using Turist.Services.Interfaces;

namespace Turist.Api.Controllers;

/// <summary>
/// Controlador de reportes operativos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "JefeOperaciones")]
public class ReportesController : ControllerBase
{
    private readonly IReporteService _service;

    /// <summary>
    /// Crea el controlador con sus dependencias.
    /// </summary>
    /// <param name="service">Servicio de lógica de negocio.</param>
    public ReportesController(IReporteService service) => _service = service;

    /// <summary>
    /// Obtiene los itinerarios automáticos de un paquete.
    /// </summary>
    /// <param name="paqueteId">Identificador del paquete turístico.</param>
    /// <returns>Filas del reporte; 500 si ocurre un error.</returns>
    [HttpGet("paquete/{paqueteId:int}/itinerarios-automaticos")]
    public async Task<ActionResult<IEnumerable<ReporteItinerariosAutomaticosPorPaqueteDto>>>
        GetItinerariosAutomaticosPorPaquete(int paqueteId)
    {
        try
        {
            return Ok(
                await _service.GetItinerariosAutomaticosPorPaqueteAsync(paqueteId)
            );
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    /// <summary>
    /// Obtiene las actividades más usadas en los itinerarios.
    /// </summary>
    /// <returns>Filas del reporte ordenadas por uso; 500 si ocurre un error.</returns>
    [HttpGet("actividades-mas-usadas")]
    public async Task<ActionResult<IEnumerable<ReporteActividadesUsadasDto>>>
        GetActividadesMasUsadas()
    {
        try
        {
            return Ok(await _service.GetActividadesMasUsadasAsync());
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    /// <summary>
    /// Obtiene los itinerarios validados por un jefe.
    /// </summary>
    /// <param name="jefeId">Identificador del jefe de operaciones.</param>
    /// <returns>Filas del reporte; 500 si ocurre un error.</returns>
    [HttpGet("jefe/{jefeId:int}/itinerarios-validados")]
    public async Task<ActionResult<IEnumerable<ReporteItinerariosPorRevisorDto>>>
        GetItinerariosValidadosPorJefe(int jefeId)
    {
        try
        {
            return Ok(
                await _service.GetItinerariosValidadosPorJefeAsync(jefeId)
            );
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    /// <summary>
    /// Obtiene la satisfacción agrupada por nivel de esfuerzo.
    /// </summary>
    /// <returns>Filas del reporte; 500 si ocurre un error.</returns>
    [HttpGet("satisfaccion-esfuerzo")]
    public async Task<ActionResult<IEnumerable<ReporteSatisfaccionEsfuerzoDto>>>
        GetSatisfaccionEsfuerzo()
    {
        try
        {
            return Ok(await _service.GetSatisfaccionPorEsfuerzoAsync());
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    /// <summary>
    /// Compara los paquetes por itinerarios, paradas y distribución.
    /// </summary>
    /// <returns>Filas del reporte; 500 si ocurre un error.</returns>
    [HttpGet("comparacion-paquetes")]
    public async Task<ActionResult<IEnumerable<ReporteComparacionPaquetesDto>>>
        GetComparacionPaquetes()
    {
        try
        {
            return Ok(await _service.GetComparacionPaquetesAsync());
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    /// <summary>
    /// Correlaciona el nivel de esfuerzo con la valoración promedio.
    /// </summary>
    /// <returns>Filas del reporte; 500 si ocurre un error.</returns>
    [HttpGet("correlacion-esfuerzo-valoracion")]
    public async Task<ActionResult<IEnumerable<ReporteCorrelacionEsfuerzoValoracionDto>>>
        GetCorrelacionEsfuerzoValoracion()
    {
        try
        {
            return Ok(await _service.GetCorrelacionEsfuerzoValoracionAsync());
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    /// <summary>
    /// Obtiene las diez actividades con mayor tasa de abandono.
    /// </summary>
    /// <returns>Filas del reporte; 500 si ocurre un error.</returns>
    [HttpGet("actividades-mayor-abandono")]
    public async Task<ActionResult<IEnumerable<ReporteActividadAbandonoDto>>>
        GetTop10ActividadesAbandono()
    {
        try
        {
            return Ok(await _service.GetTop10ActividadesAbandonoAsync());
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    /// <summary>
    /// Compara las modificaciones de cada turista con su grupo.
    /// </summary>
    /// <returns>Filas del reporte; 500 si ocurre un error.</returns>
    [HttpGet("comparacion-modificaciones")]
    public async Task<ActionResult<IEnumerable<ReporteComparacionModificacionDto>>>
        GetComparacionModificacionesGrupo()
    {
        try
        {
            var resultado = await _service.GetComparacionModificacionesGrupoAsync();
            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}