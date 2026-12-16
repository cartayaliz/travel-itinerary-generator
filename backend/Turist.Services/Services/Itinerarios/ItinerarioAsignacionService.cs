using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces.Itinerarios;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using Turist.Domain.Enums;

namespace Turist.Services.Services.Itinerarios;

/// <summary>
/// Implementación de <see cref="IItinerarioAsignacionService"/>: asignaciones N:M
/// de paradas, paquetes turísticos y turistas sobre un itinerario.
/// </summary>
public class ItinerarioAsignacionService : IItinerarioAsignacionService
{
    private readonly IItinerarioRepository _repository;
    private readonly IItinerarioAsignacionRepository _asignaciones;
    private readonly IGuiaRepository _guiaRepository;
    private readonly IItinerarioValidacionRepository _itinerarioValidaciones;
    private readonly IDistributedCache _cache;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="ItinerarioAsignacionService"/>.
    /// </summary>
    public ItinerarioAsignacionService(
        IItinerarioRepository repository,
        IItinerarioAsignacionRepository asignaciones,
        IGuiaRepository guiaRepository,
        IItinerarioValidacionRepository itinerarioValidaciones,
        IDistributedCache cache)
    {
        _repository = repository;
        _asignaciones = asignaciones;
        _guiaRepository = guiaRepository;
        _itinerarioValidaciones = itinerarioValidaciones;
        _cache = cache;
    }

    /// <inheritdoc/>
    public async Task AsignarParadasAsync(
        int itinerarioId,
        List<AsignarParadaAItinerarioDto> paradas)
    {
        var itinerario = await _itinerarioValidaciones
            .GetByIdWithValidacionesAsync(itinerarioId)
            ?? throw new EntidadNoEncontradaException(
                $"No se encontró el itinerario con ID {itinerarioId}.");

        if (paradas.GroupBy(p => p.Orden).Any(g => g.Count() > 1))
        {
            throw new ReglaDeNegocioException(
                "No se puede asignar el mismo número de orden a dos paradas.");
        }

        var paradasDuplicadas = paradas
            .GroupBy(p => p.ParadaID)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (paradasDuplicadas.Any())
        {
            throw new ReglaDeNegocioException(
                $"El itinerario no puede tener la misma parada asignada 2 veces. ParadaID(s) duplicado(s): {string.Join(", ", paradasDuplicadas)}");
        }

        var lista = paradas.Select(p => new Itinerario_Parada
        {
            ItinerarioID = itinerarioId,
            ParadaID = p.ParadaID,
            Orden = p.Orden
        }).ToList();

        // Reemplazamos las paradas en una sola operación.
        await _asignaciones.ReemplazarParadasAsync(itinerarioId, lista);

        // RF-05: las paradas afectan las categorías y el esfuerzo físico.
        await InvalidarCacheRF05Async();

        // Identificamos la última validación del itinerario.
        var ultimaValidacion = itinerario.Validaciones
            .OrderByDescending(v => v.FechaValidacion)
            .ThenByDescending(v => v.ValidacionID)
            .FirstOrDefault();

        // Si el itinerario está aprobado, invalidamos RF-02.
        if (ultimaValidacion?.Estado == EstadoValidacion.Aprobado)
        {
            try
            {
                await _cache.RemoveAsync(
                    "reportes:actividades-mas-usadas");
            }
            catch (RedisException)
            {
                // La modificación de las paradas ya fue guardada.
            }
        }
    }

    /// <inheritdoc/>
    public async Task AsignarPaquetesAsync(
        int itinerarioId,
        List<AsignarPaqueteAItinerarioDto> paquetes)
    {
        // Buscamos el itinerario para saber qué guía lo creó.
        var itinerario = await _repository.GetByIdAsync(itinerarioId)
            ?? throw new EntidadNoEncontradaException(
                $"No se encontró el itinerario con ID {itinerarioId}.");

        // Validamos que el guía esté autorizado.
        foreach (var p in paquetes)
        {
            var isAuthorized =
                await _guiaRepository.IsAuthorizedForPackageAsync(
                    itinerario.GuiaID,
                    p.PaqueteID);

            if (!isAuthorized)
            {
                throw new NoAutorizadoException(
                    $"El guía con ID {itinerario.GuiaID} no está autorizado para el paquete {p.PaqueteID}.");
            }
        }

        await _asignaciones.LimpiarPaquetesAsync(itinerarioId);

        var lista = paquetes.Select(p => new Itinerario_Paquete
        {
            ItinerarioID = itinerarioId,
            PaqueteID = p.PaqueteID
        }).ToList();

        await _asignaciones.AsignarPaquetesAsync(lista);

        // RF-05: cambia la relación entre itinerarios y paquetes.
        await InvalidarCacheRF05Async();
    }

    /// <inheritdoc/>
    public async Task AsignarTuristasAsync(
        int itinerarioId,
        List<AsignarTuristaAItinerarioDto> turistas)
    {
        var itinerario = await _repository.GetByIdAsync(itinerarioId)
            ?? throw new EntidadNoEncontradaException(
                $"No se encontró el itinerario con ID {itinerarioId}.");

        var turistasDuplicados = turistas
            .GroupBy(t => t.TuristaID)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (turistasDuplicados.Any())
        {
            throw new ReglaDeNegocioException(
                $"El itinerario no puede tener al mismo turista asignado 2 veces. TuristaID(s) duplicado(s): {string.Join(", ", turistasDuplicados)}");
        }

        await _asignaciones.LimpiarTuristasAsync(itinerarioId);

        var lista = turistas.Select(t => new Itinerario_Turista
        {
            ItinerarioID = itinerarioId,
            TuristaID = t.TuristaID,
            FechaAsignacion = t.FechaAsignacion
        }).ToList();

        await _asignaciones.AsignarTuristasAsync(lista);
    }

    /// <inheritdoc/>
    public async Task DesasignarTuristasAsync(
        int itinerarioId,
        List<int> turistaIds)
    {
        var itinerario = await _repository.GetByIdAsync(itinerarioId)
            ?? throw new EntidadNoEncontradaException(
                $"No se encontró el itinerario con ID {itinerarioId}.");

        if (turistaIds == null || !turistaIds.Any())
            return;

        var noAsignados = new List<int>();

        foreach (var turistaId in turistaIds)
        {
            var pertenece =
                await _repository.IsTuristaAssignedAsync(itinerarioId, turistaId);

            if (!pertenece)
                noAsignados.Add(turistaId);
        }

        if (noAsignados.Any())
        {
            throw new ReglaDeNegocioException(
                $"Los siguientes turistas no están asignados a este itinerario: {string.Join(", ", noAsignados)}");
        }

        await _asignaciones.DesasignarTuristasAsync(itinerarioId, turistaIds);
    }

    /// <summary>
    /// Invalida la caché del reporte de comparación entre paquetes (RF-05).
    /// </summary>
    private async Task InvalidarCacheRF05Async()
    {
        try
        {
            await _cache.RemoveAsync("reportes:comparacion-paquetes");
        }
        catch (RedisException)
        {
            // La operación principal ya fue guardada.
        }
    }
}
