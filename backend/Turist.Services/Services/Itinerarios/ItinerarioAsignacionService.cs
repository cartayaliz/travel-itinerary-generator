using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Domain.Enums;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces.Itinerarios;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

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
    private readonly IGrupoRepository _grupoRepository;
    private readonly ITuristaRepository _turistaRepository;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="ItinerarioAsignacionService"/>.
    /// </summary>
    public ItinerarioAsignacionService(
        IItinerarioRepository repository,
        IItinerarioAsignacionRepository asignaciones,
        IGuiaRepository guiaRepository,
        IItinerarioValidacionRepository itinerarioValidaciones,
        IDistributedCache cache,
        IGrupoRepository grupoRepository,
        ITuristaRepository turistaRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _asignaciones = asignaciones;
        _guiaRepository = guiaRepository;
        _itinerarioValidaciones = itinerarioValidaciones;
        _cache = cache;
        _grupoRepository = grupoRepository;
        _turistaRepository = turistaRepository;
        _unitOfWork = unitOfWork;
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

        // Recuperamos los paquetes anteriores antes de eliminarlos.
        var paquetesAnteriores =
            await _asignaciones.ObtenerPaqueteIdsPorItinerarioAsync(
                itinerarioId);

        // Identificamos los paquetes que quedarán asociados.
        var paquetesNuevos = paquetes
            .Select(p => p.PaqueteID)
            .Distinct()
            .ToList();

        await _asignaciones.LimpiarPaquetesAsync(itinerarioId);

        var lista = paquetes.Select(p => new Itinerario_Paquete
        {
            ItinerarioID = itinerarioId,
            PaqueteID = p.PaqueteID
        }).ToList();

        await _asignaciones.AsignarPaquetesAsync(lista);

        // RF-01: invalidamos los reportes de los paquetes anteriores y nuevos.
        // Esto también cubre el caso en que se eliminen todas las asociaciones.
        var paquetesAInvalidar = paquetesAnteriores
            .Concat(paquetesNuevos)
            .Distinct()
            .ToList();

        await InvalidarCacheRF01Async(paquetesAInvalidar);

        // RF-05: cambia la relación entre itinerarios y paquetes.
        await InvalidarCacheRF05Async();
    }

    /// <inheritdoc/>
    public async Task AsignarTuristasAsync(
        int itinerarioId,
        List<AsignarTuristaAItinerarioDto> turistas,
        int? grupoId = null,
        string? nombreGrupo = null)
    {
        _ = await _repository.GetByIdAsync(itinerarioId)
            ?? throw new EntidadNoEncontradaException(
                $"No se encontró el itinerario con ID {itinerarioId}.");

        var solicitados = turistas ?? [];

        var duplicados = solicitados
            .GroupBy(t => t.TuristaID)
            .Where(grupo => grupo.Count() > 1)
            .Select(grupo => grupo.Key)
            .ToList();

        if (duplicados.Count > 0)
        {
            throw new ReglaDeNegocioException(
                $"El itinerario no puede tener al mismo turista asignado 2 veces. TuristaID(s) duplicado(s): {string.Join(", ", duplicados)}");
        }

        var entidades = new List<Turista>();

        foreach (var item in solicitados)
        {
            var usuario = await _turistaRepository.GetByIdAsync(item.TuristaID);

            if (usuario is not Turista turista)
            {
                throw new EntidadNoEncontradaException(
                    $"No se encontró el turista con ID {item.TuristaID}.");
            }

            entidades.Add(turista);
        }

        var grupoExplicito =
            grupoId.HasValue || !string.IsNullOrWhiteSpace(nombreGrupo);

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            // La asignación al itinerario no modifica grupos salvo instrucción explícita.
            var destino = grupoExplicito
                ? await ResolverGrupoAsync(grupoId, nombreGrupo)
                : null;

            var relacionesNuevas = new List<Itinerario_Turista>();

            foreach (var item in solicitados)
            {
                if (await _repository.IsTuristaAssignedAsync(
                    itinerarioId,
                    item.TuristaID))
                {
                    continue;
                }

                relacionesNuevas.Add(new Itinerario_Turista
                {
                    ItinerarioID = itinerarioId,
                    TuristaID = item.TuristaID,
                    FechaAsignacion = item.FechaAsignacion
                });
            }

            if (relacionesNuevas.Count > 0)
            {
                await _asignaciones.AsignarTuristasAsync(relacionesNuevas);
            }

            if (destino is null)
            {
                return;
            }

            foreach (var turista in entidades)
            {
                if (turista.GrupoID == destino.GrupoID)
                {
                    continue;
                }

                turista.GrupoID = destino.GrupoID;
                await _turistaRepository.UpdateAsync(turista);
            }
        });

        // RF-06: el reporte compara resultados según los grupos de viaje.
        if (grupoExplicito)
        {
            await InvalidarCacheRF06Async();
        }
    }

    private async Task<Grupo> ResolverGrupoAsync(
        int? grupoId,
        string? nombreGrupo)
    {
        if (grupoId.HasValue)
        {
            return await _grupoRepository.GetByIdAsync(grupoId.Value)
                ?? throw new EntidadNoEncontradaException(
                    $"No se encontró el grupo con ID {grupoId.Value}.");
        }

        var nombre = (nombreGrupo ?? string.Empty).Trim();

        if (nombre.Length == 0)
        {
            throw new ReglaDeNegocioException(
                "El nombre del grupo no puede quedar vacío.");
        }

        var existente = (await _grupoRepository.GetAllAsync())
            .FirstOrDefault(grupo =>
                string.Equals(
                    grupo.Nombre.Trim(),
                    nombre,
                    StringComparison.OrdinalIgnoreCase));

        if (existente is not null)
        {
            return existente;
        }

        var nuevo = new Grupo { Nombre = nombre };
        await _grupoRepository.AddAsync(nuevo);

        return nuevo;
    }

    /// <inheritdoc/>
    public async Task DesasignarTuristasAsync(
        int itinerarioId,
        List<int> turistaIds)
    {
        _ = await _repository.GetByIdAsync(itinerarioId)
            ?? throw new EntidadNoEncontradaException(
                $"No se encontró el itinerario con ID {itinerarioId}.");

        if (turistaIds == null || !turistaIds.Any())
        {
            return;
        }

        var noAsignados = new List<int>();

        foreach (var turistaId in turistaIds)
        {
            var pertenece =
                await _repository.IsTuristaAssignedAsync(
                    itinerarioId,
                    turistaId);

            if (!pertenece)
            {
                noAsignados.Add(turistaId);
            }
        }

        if (noAsignados.Any())
        {
            throw new ReglaDeNegocioException(
                $"Los siguientes turistas no están asignados a este itinerario: {string.Join(", ", noAsignados)}");
        }

        await _asignaciones.DesasignarTuristasAsync(
            itinerarioId,
            turistaIds);
    }

    /// <summary>
    /// Invalida la caché de RF-01 para los paquetes indicados.
    /// </summary>
    private async Task InvalidarCacheRF01Async(
        IEnumerable<int> paqueteIds)
    {
        foreach (var paqueteId in paqueteIds.Distinct())
        {
            try
            {
                await _cache.RemoveAsync(
                    $"reportes:auto:{paqueteId}");
            }
            catch (RedisException)
            {
                // La modificación de las asociaciones ya fue guardada.
            }
        }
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

    /// <summary>
    /// Invalida la caché del reporte de comparación de modificaciones por grupo (RF-06).
    /// </summary>
    private async Task InvalidarCacheRF06Async()
    {
        try
        {
            await _cache.RemoveAsync(
                "reportes:comparacion-modificaciones-grupo");
        }
        catch (RedisException)
        {
            // La operación principal ya fue guardada.
        }
    }
}
