using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Domain.Enums;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Mappers;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

namespace Turist.Services.Services.Itinerarios;

/// <summary>
/// Implementación de <see cref="IItinerarioCrudService"/>:
/// operaciones CRUD de itinerarios e invalidación de caché de reportes.
/// </summary>
public class ItinerarioCrudService : IItinerarioCrudService
{
    private readonly IItinerarioRepository _repository;
    private readonly IItinerarioValidacionRepository _itinerarioValidaciones;
    private readonly IGuiaRepository _guiaRepository;
    private readonly IValidacionRepository _validacionRepository;
    private readonly IDistributedCache _cache;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="ItinerarioCrudService"/>.
    /// </summary>
    /// <param name="repository">Repositorio de itinerarios.</param>
    /// <param name="itinerarioValidaciones">Repositorio de itinerarios con sus validaciones.</param>
    /// <param name="guiaRepository">Repositorio de guías.</param>
    /// <param name="validacionRepository">Repositorio de validaciones.</param>
    /// <param name="cache">Caché distribuida para invalidar los reportes.</param>
    public ItinerarioCrudService(
        IItinerarioRepository repository,
        IItinerarioValidacionRepository itinerarioValidaciones,
        IGuiaRepository guiaRepository,
        IValidacionRepository validacionRepository,
        IDistributedCache cache)
    {
        _repository = repository;
        _itinerarioValidaciones = itinerarioValidaciones;
        _guiaRepository = guiaRepository;
        _validacionRepository = validacionRepository;
        _cache = cache;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ItinerarioResponseDto>> GetAllAsync()
    {
        var itinerarios = await _repository.GetAllAsync();
        var guias = await _guiaRepository.GetAllAsync();

        var nombresGuias = guias
            .GroupBy(g => g.UsuarioID)
            .ToDictionary(g => g.Key, g => g.First().Nombre);

        return itinerarios
            .Select(i => ItinerarioMapper.ToResponseDto(
                i,
                nombresGuias.TryGetValue(i.GuiaID, out var nombreGuia)
                    ? nombreGuia
                    : null))
            .ToList();
    }

    /// <inheritdoc/>
    public async Task<ItinerarioResponseDto> GetByIdAsync(int id)
    {
        var itinerario = await _itinerarioValidaciones
            .GetByIdWithValidacionesAsync(id)
            ?? throw new EntidadNoEncontradaException("Itinerario no encontrado.");

        var guia = await _guiaRepository.GetByIdAsync(itinerario.GuiaID);

        return ItinerarioMapper.ToResponseDto(itinerario, guia?.Nombre);
    }

    /// <inheritdoc/>
    public async Task CreateAsync(ItinerarioCreateDto dto)
    {
        var itinerario = new Itinerario
        {
            Nombre = dto.Nombre,
            Origen = dto.Origen,
            GuiaID = dto.GuiaID,
            FechaCreacion = DateTime.UtcNow,
            CantidadActividades = dto.CantidadActividades,
            ProporcionVisitas = dto.ProporcionVisitas,
            ProporcionExcursiones = dto.ProporcionExcursiones,
            ProporcionTalleres = dto.ProporcionTalleres,
            CoberturaCategorias = dto.CoberturaCategorias
        };

        await _repository.AddAsync(itinerario);

        await InvalidarRF05Async();
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(int id, ItinerarioCreateDto dto)
    {
        var itinerario = await _repository.GetByIdAsync(id)
            ?? throw new EntidadNoEncontradaException("Itinerario no encontrado.");

        // Consultamos las validaciones antes de eliminarlas.
        var itinerarioValidaciones = await _itinerarioValidaciones
            .GetByIdWithValidacionesAsync(id)
            ?? throw new EntidadNoEncontradaException("Itinerario no encontrado.");

        // Guardamos los jefes que participaron en las validaciones.
        var jefesIds = itinerarioValidaciones.Validaciones
            .Select(v => v.JefeID)
            .Distinct()
            .ToList();

        // Comprobamos si su última validación lo había aprobado.
        var ultimaValidacion = itinerarioValidaciones.Validaciones
            .OrderByDescending(v => v.FechaValidacion)
            .ThenByDescending(v => v.ValidacionID)
            .FirstOrDefault();

        bool estabaAprobado =
            ultimaValidacion?.Estado == EstadoValidacion.Aprobado;

        itinerario.Nombre = dto.Nombre;
        itinerario.Origen = dto.Origen;
        itinerario.GuiaID = dto.GuiaID;
        itinerario.CantidadActividades = dto.CantidadActividades;
        itinerario.ProporcionVisitas = dto.ProporcionVisitas;
        itinerario.ProporcionExcursiones = dto.ProporcionExcursiones;
        itinerario.ProporcionTalleres = dto.ProporcionTalleres;
        itinerario.CoberturaCategorias = dto.CoberturaCategorias;

        itinerario.FechaCreacion = DateTime.UtcNow;
        itinerario.FueEditadoPorGuia = true;

        // Borramos las validaciones anteriores para que vuelva a estar EnRevision.
        await _validacionRepository.EliminarValidacionesPorItinerarioIdAsync(id);

        await _repository.UpdateAsync(itinerario);

        // Invalidamos RF-03 para todos los jefes asociados.
        await InvalidarRF03Async(jefesIds);

        // Si estaba aprobado, invalidamos RF-02.
        if (estabaAprobado)
        {
            await InvalidarRF02Async();
        }

        // Invalidamos RF-05.
        await InvalidarRF05Async();
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
        var itinerario = await _repository.GetByIdAsync(id)
            ?? throw new EntidadNoEncontradaException("Itinerario no encontrado.");

        // Consultamos las validaciones antes de eliminar el itinerario.
        var itinerarioValidaciones = await _itinerarioValidaciones
            .GetByIdWithValidacionesAsync(id)
            ?? throw new EntidadNoEncontradaException("Itinerario no encontrado.");

        // Guardamos los jefes que participaron en las validaciones.
        var jefesIds = itinerarioValidaciones.Validaciones
            .Select(v => v.JefeID)
            .Distinct()
            .ToList();

        // Identificamos la última validación.
        var ultimaValidacion = itinerarioValidaciones.Validaciones
            .OrderByDescending(v => v.FechaValidacion)
            .ThenByDescending(v => v.ValidacionID)
            .FirstOrDefault();

        // Eliminamos el itinerario.
        await _repository.DeleteAsync(itinerario);

        // Invalidamos RF-03 para todos los jefes asociados.
        await InvalidarRF03Async(jefesIds);

        // Si estaba aprobado, invalidamos RF-02.
        if (ultimaValidacion?.Estado == EstadoValidacion.Aprobado)
        {
            await InvalidarRF02Async();
        }

        // Invalidamos RF-05.
        await InvalidarRF05Async();
    }

    // ==========================================
    // Invalidación de caché RF-02
    // ==========================================

    /// <summary>
    /// Invalida la caché del reporte RF-02.
    /// </summary>
    private async Task InvalidarRF02Async()
    {
        try
        {
            await _cache.RemoveAsync("reportes:actividades-mas-usadas");
        }
        catch (RedisException)
        {
            // La operación en base de datos ya fue realizada.
        }
    }

    // ==========================================
    // Invalidación de caché RF-03
    // ==========================================

    /// <summary>
    /// Invalida las variantes del reporte RF-03 correspondientes a varios jefes.
    /// </summary>
    private async Task InvalidarRF03Async(IEnumerable<int> jefesIds)
    {
        foreach (var jefeId in jefesIds.Distinct())
        {
            try
            {
                await _cache.RemoveAsync(
                    $"reportes:validados:{jefeId}");
            }
            catch (RedisException)
            {
                // La operación en base de datos ya fue realizada.
            }

            var userName = await _validacionRepository
                .ObtenerUserNameJefeAsync(jefeId);

            if (string.IsNullOrWhiteSpace(userName))
            {
                continue;
            }

            var claveUsuario = userName.Trim().ToLowerInvariant();

            try
            {
                await _cache.RemoveAsync(
                    $"reportes:validados-usuario:{claveUsuario}");
            }
            catch (RedisException)
            {
                // La operación en base de datos ya fue realizada.
            }
        }
    }

    // ==========================================
    // Invalidación de caché RF-05
    // ==========================================

    /// <summary>
    /// Invalida la caché del reporte RF-05.
    /// </summary>
    private async Task InvalidarRF05Async()
    {
        try
        {
            await _cache.RemoveAsync("reportes:comparacion-paquetes");
        }
        catch (RedisException)
        {
            // La operación en base de datos ya fue realizada.
        }
    }
}
