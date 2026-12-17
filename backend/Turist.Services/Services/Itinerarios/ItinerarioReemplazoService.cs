using Turist.Domain.Distances;
using Turist.Domain.Enums;
using Turist.Domain.Graph;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Mappers;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace Turist.Services.Services.Itinerarios;

/// <summary>
/// Implementación de <see cref="IItinerarioReemplazoService"/>: sustituye una parada
/// cancelada por la alternativa más conveniente de la red de transporte y recalcula
/// las métricas estadísticas del itinerario.
/// </summary>
public class ItinerarioReemplazoService : IItinerarioReemplazoService
{
    private readonly IItinerarioParadasRepository _repository;
    private readonly IParadaRepository _paradaRepository;
    private readonly ITransportWebService _transportWebService;
    private readonly IGuiaRepository _guiaRepository;
    private readonly IItinerarioValidacionRepository _itinerarioValidaciones;
    private readonly IDistributedCache _cache;
    private readonly ILogger<ItinerarioReemplazoService> _logger;

    /// <summary>Inicializa una nueva instancia de <see cref="ItinerarioReemplazoService"/>.</summary>
    /// <param name="repository">Repositorio de itinerarios con sus paradas (ISP).</param>
    /// <param name="paradaRepository">Repositorio de paradas, para la alternativa por cercanía.</param>
    /// <param name="transportWebService">Grafo de transporte con las alternativas de ruta.</param>
    /// <param name="guiaRepository">Repositorio de guías, para devolver el nombre del creador.</param>
    /// <param name="itinerarioValidaciones">Repositorio de itinerarios que permite consultar sus validaciones.</param>
    /// <param name="cache">Caché distribuida utilizada para invalidar el reporte RF-02.</param>
    /// <param name="logger">Registro de diagnósticos e incidencias de caché.</param>
    public ItinerarioReemplazoService(
        IItinerarioParadasRepository repository,
        IParadaRepository paradaRepository,
        ITransportWebService transportWebService,
        IGuiaRepository guiaRepository,
        IItinerarioValidacionRepository itinerarioValidaciones,
        IDistributedCache cache,
        ILogger<ItinerarioReemplazoService> logger)
    {
        _repository = repository;
        _paradaRepository = paradaRepository;
        _transportWebService = transportWebService;
        _guiaRepository = guiaRepository;
        _itinerarioValidaciones = itinerarioValidaciones;
        _cache = cache;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<CancelarParadaRespuestaDto> ReemplazarParadaCanceladaAsync(CancelarParadaItinerarioDto dto)
    {
        var itinerario = await _repository.GetByIdWithParadasAsync(dto.ItinerarioId)
            ?? throw new EntidadNoEncontradaException($"No se encontró el itinerario {dto.ItinerarioId}.");

        // Obtenemos el itinerario con sus validaciones para consultar su último estado.
        var itinerarioValidaciones = await _itinerarioValidaciones
            .GetByIdWithValidacionesAsync(dto.ItinerarioId)
            ?? throw new EntidadNoEncontradaException($"No se encontró el itinerario {dto.ItinerarioId}.");

        var paradasOrdenadas = itinerario.ItinerarioParadas
            .OrderBy(p => p.Orden)
            .ToList();

        int indice = paradasOrdenadas.FindIndex(p => p.ParadaID == dto.ParadaCanceladaId);
        if (indice < 0)
            throw new ReglaDeNegocioException("La parada indicada no pertenece al itinerario.");

        await _transportWebService.LoadAsync();

        var idsEnItinerario = paradasOrdenadas.Select(p => p.ParadaID).ToHashSet();

        int originId = indice > 0
            ? paradasOrdenadas[indice - 1].ParadaID
            : (indice + 1 < paradasOrdenadas.Count ? paradasOrdenadas[indice + 1].ParadaID : dto.ParadaCanceladaId);

        int destinationId = indice + 1 < paradasOrdenadas.Count
            ? paradasOrdenadas[indice + 1].ParadaID
            : originId;

        int? nuevaParadaId = null;

        if (originId != dto.ParadaCanceladaId || destinationId != dto.ParadaCanceladaId)
        {
            var alternativas = _transportWebService.ProposeAlternatives(
                maxStopsCnt: dto.MaxAlternativas,
                originId: originId,
                destinationId: destinationId,
                maxWeight: new Weight(dto.MaxDistanciaKm),
                filterStop: candidata =>
                    candidata.ParadaID != dto.ParadaCanceladaId &&
                    !idsEnItinerario.Contains(candidata.ParadaID));

            nuevaParadaId = alternativas.LastOrDefault();
        }

        if (!nuevaParadaId.HasValue || nuevaParadaId.Value == 0)
        {
            var todasParadas = await _paradaRepository.GetAllAsync();
            var referencia = _transportWebService.TryGetParada(originId, out var pOrig)
                ? pOrig
                : paradasOrdenadas[indice].Parada;

            var candidataCercana = todasParadas
                .Where(p => p.ParadaID != dto.ParadaCanceladaId && !idsEnItinerario.Contains(p.ParadaID))
                .OrderBy(p => GeodesicCalculator.HaversineKm(
                    referencia.Latitud, referencia.Longitud,
                    p.Latitud, p.Longitud))
                .FirstOrDefault();

            if (candidataCercana == null)
                throw new ReglaDeNegocioException("No se encontró ninguna parada alternativa disponible para reemplazar la cancelada.");

            nuevaParadaId = candidataCercana.ParadaID;
        }

        var itemAfectado = itinerario.ItinerarioParadas.First(p => p.ParadaID == dto.ParadaCanceladaId);
        var itemNuevo = new Itinerario_Parada
        {
            ItinerarioID = itinerario.ItinerarioID,
            ParadaID = nuevaParadaId.Value,
            Orden = itemAfectado.Orden
        };

        await RecalcularMetricasItinerarioAsync(itinerario, itemAfectado.ParadaID, itemNuevo.ParadaID);

        await _repository.ReemplazarParadaAsync(itinerario, itemAfectado, itemNuevo);

        // Identificamos la última validación del itinerario.
        var ultimaValidacion = itinerarioValidaciones.Validaciones
            .OrderByDescending(v => v.FechaValidacion)
            .ThenByDescending(v => v.ValidacionID)
            .FirstOrDefault();

        _logger.LogDebug(
            "RF-02: reemplazo de parada evaluado. ItinerarioId={ItinerarioId}, Validaciones={Validaciones}, UltimoEstado={UltimoEstado}, UltimaValidacionId={UltimaValidacionId}",
            dto.ItinerarioId,
            itinerarioValidaciones.Validaciones.Count,
            ultimaValidacion?.Estado,
            ultimaValidacion?.ValidacionID);

        // Si el itinerario está aprobado, invalidamos RF-02.
        if (ultimaValidacion?.Estado == EstadoValidacion.Aprobado)
        {
            try
            {
                await _cache.RemoveAsync("reportes:actividades-mas-usadas");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex,
                    "No se pudo invalidar la caché de RF-02 (actividades-mas-usadas) tras reemplazar una parada. La entrada expirará por TTL.");
            }
        }

        var guia = await _guiaRepository.GetByIdAsync(itinerario.GuiaID);

        return new CancelarParadaRespuestaDto(
            ParadaCanceladaId: dto.ParadaCanceladaId,
            NuevaParadaId: itemNuevo.ParadaID,
            Itinerario: ItinerarioMapper.ToResponseDto(itinerario, guia?.Nombre));
    }

    /// <summary>
    /// Recalcula los contadores de actividades, proporciones por tipo y cobertura de categorías
    /// a partir de las paradas actuales del itinerario.
    /// </summary>
    /// <param name="itinerario">Itinerario cuyas métricas estadísticas deben actualizarse.</param>
    /// <param name="paradaCanceladaId">Parada que se retira del itinerario.</param>
    /// <param name="nuevaParadaId">Parada que reemplaza a la cancelada.</param>
    private async Task RecalcularMetricasItinerarioAsync(Itinerario itinerario, int paradaCanceladaId,
        int nuevaParadaId)
    {
        var paradasActuales = new List<Parada>();

        foreach (var ip in itinerario.ItinerarioParadas.OrderBy(x => x.Orden))
        {
            int paradaIdEfectiva = ip.ParadaID == paradaCanceladaId ? nuevaParadaId : ip.ParadaID;

            if (_transportWebService.TryGetParada(paradaIdEfectiva, out var parada))
            {
                paradasActuales.Add(parada);
            }
            else
            {
                var desdeRepo = await _paradaRepository.GetByIdAsync(paradaIdEfectiva);
                if (desdeRepo != null) paradasActuales.Add(desdeRepo);
            }
        }

        var actividades = paradasActuales.OfType<Actividad>().ToList();
        itinerario.CantidadActividades = actividades.Count;
        itinerario.ProporcionVisitas = actividades.Count(a => a.Tipo == TipoActividad.Visita);
        itinerario.ProporcionExcursiones = actividades.Count(a => a.Tipo == TipoActividad.Excursion);
        itinerario.ProporcionTalleres = actividades.Count(a => a.Tipo == TipoActividad.Taller);
        itinerario.CoberturaCategorias = actividades.Select(a => a.CategoriaID).Distinct().Count();
    }
}
