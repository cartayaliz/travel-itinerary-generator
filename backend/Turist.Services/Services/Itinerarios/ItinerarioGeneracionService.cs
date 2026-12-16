using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Services.Interfaces.Itinerarios;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

namespace Turist.Services.Services.Itinerarios;

/// <summary>
/// Implementación de <see cref="IItinerarioGeneracionService"/>: construye y persiste
/// itinerarios automáticos delegando la selección de paradas en la estrategia configurada.
/// </summary>
public class ItinerarioGeneracionService : IItinerarioGeneracionService
{
    private readonly IItineraryGenerationStrategy _generationStrategy;
    private readonly IItinerarioRepository _repository;
    private readonly IItinerarioAsignacionRepository _asignaciones;
    private readonly IGuiaRepository _guiaRepository;
    private readonly IDistributedCache _cache;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="ItinerarioGeneracionService"/>.
    /// </summary>
    public ItinerarioGeneracionService(
        IItineraryGenerationStrategy generationStrategy,
        IItinerarioRepository repository,
        IItinerarioAsignacionRepository asignaciones,
        IGuiaRepository guiaRepository,
        IDistributedCache cache,
        IUnitOfWork unitOfWork)
    {
        _generationStrategy = generationStrategy;
        _repository = repository;
        _asignaciones = asignaciones;
        _guiaRepository = guiaRepository;
        _cache = cache;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc/>
    public async Task<Itinerario> GenerarItinerarioAutomaticoAsync(
        ItineraryGenerationParametersDto dto)
    {
        if (dto.CantidadTotal <= 0)
        {
            throw new ReglaDeNegocioException(
                "La cantidad total debe ser mayor a cero.");
        }

        // Validar los paquetes seleccionados.
        var paquetesIds = (dto.PaquetesID ?? [])
            .Distinct()
            .ToList();

        if (paquetesIds.Count == 0)
        {
            throw new ReglaDeNegocioException(
                "Debes seleccionar al menos un paquete.");
        }

        if (paquetesIds.Any(paqueteId => paqueteId <= 0))
        {
            throw new ReglaDeNegocioException(
                "La lista de paquetes contiene identificadores inválidos.");
        }

        // Comprobar que el guía esté autorizado para cada paquete.
        foreach (var paqueteId in paquetesIds)
        {
            var autorizado =
                await _guiaRepository.IsAuthorizedForPackageAsync(
                    dto.GuiaID,
                    paqueteId);

            if (!autorizado)
            {
                throw new NoAutorizadoException(
                    $"El guía con ID {dto.GuiaID} no está autorizado para el paquete {paqueteId}.");
            }
        }

        // Generar las actividades después de validar los paquetes.
        var seleccionFinal =
            (await _generationStrategy.GenerateAsync(dto)).ToList();

        if (!seleccionFinal.Any())
        {
            throw new ReglaDeNegocioException(
                "No hay actividades que cumplan con los criterios.");
        }

        // Extraer las actividades de la selección.
        var actividades = seleccionFinal.OfType<Actividad>().ToList();

        var itinerario = new Itinerario
        {
            Nombre = $"Itinerario Automático - {DateTime.UtcNow:yyyyMMdd-HHmmssfff}",
            FechaCreacion = DateTime.UtcNow,
            GuiaID = dto.GuiaID,
            Origen = OrigenItinerario.Automatico,

            // Guardar los parámetros originales de generación.
            CantidadSolicitada = dto.CantidadTotal,
            NivelEsfuerzoMaximo = dto.NivelEsfuerzoMaximo,
            TiposActividadPermitidos = dto.TiposActividadPermitidos ?? [],
            CoberturaCategoriasMinima = dto.CoberturaCategoriasMinima,
            HoraInicio = dto.HoraInicio,
            HorarioCierre = dto.HorarioCierre,

            // Asignar los campos estadísticos.
            CantidadActividades = actividades.Count,
            ProporcionVisitas = actividades.Count(
                a => a.Tipo == TipoActividad.Visita),
            ProporcionExcursiones = actividades.Count(
                a => a.Tipo == TipoActividad.Excursion),
            ProporcionTalleres = actividades.Count(
                a => a.Tipo == TipoActividad.Taller),
            CoberturaCategorias = actividades
                .Select(a => a.CategoriaID)
                .Distinct()
                .Count()
        };

        // Asignar las paradas con su orden correspondiente.
        for (int i = 0; i < seleccionFinal.Count; i++)
        {
            itinerario.ItinerarioParadas.Add(new Itinerario_Parada
            {
                ParadaID = seleccionFinal[i].ParadaID,
                Orden = i + 1,
                Itinerario = itinerario
            });
        }

        // Guardar el itinerario y sus paquetes dentro de una transacción.
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await _repository.AddAsync(itinerario);

            var relaciones = paquetesIds
                .Select(paqueteId => new Itinerario_Paquete
                {
                    ItinerarioID = itinerario.ItinerarioID,
                    PaqueteID = paqueteId
                })
                .ToList();

            await _asignaciones.AsignarPaquetesAsync(relaciones);
        });

        // RF-01: invalidar la caché después de confirmar la transacción.
        await InvalidarCacheRF01Async(paquetesIds);

        return itinerario;
    }

    /// <summary>
    /// Invalida la caché de RF-01 para los paquetes indicados.
    /// </summary>
    private async Task InvalidarCacheRF01Async(
        IEnumerable<int> paquetesIds)
    {
        foreach (var paqueteId in paquetesIds.Distinct())
        {
            try
            {
                await _cache.RemoveAsync(
                    $"reportes:auto:{paqueteId}");
            }
            catch (RedisException)
            {
                // El itinerario y sus asociaciones ya fueron guardados.
            }
        }
    }
}
