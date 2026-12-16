using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Validacion;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Domain.Enums;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IValidacionService"/> sobre
/// <see cref="CrudServiceBase{TEntity, TCreateDto, TResponseDto}"/>.
/// </summary>
public class ValidacionService
    : CrudServiceBase<Validacion, ValidacionCreateDto, ValidacionResponseDto>,
      IValidacionService
{
    private readonly IValidacionRepository _validacionRepository;
    private readonly IItinerarioRepository _ItinerarioRepository;
    private readonly IItinerarioValidacionRepository _itinerarioValidaciones;
    private readonly IDistributedCache _cache;

    /// <summary>Inicializa una nueva instancia de <see cref="ValidacionService"/>.</summary>
    /// <param name="repository">Repositorio de validaciones.</param>
    /// <param name="ItinerarioRepository">Repositorio de itinerarios, para el flujo del jefe.</param>
    /// <param name="itinerarioValidaciones">Repositorio de itinerarios con sus validaciones (ISP).</param>
    /// <param name="cache">Caché distribuida utilizada para invalidar los reportes.</param>
    public ValidacionService(
        IValidacionRepository repository,
        IItinerarioRepository ItinerarioRepository,
        IItinerarioValidacionRepository itinerarioValidaciones,
        IDistributedCache cache)
        : base(repository)
    {
        _validacionRepository = repository;
        _ItinerarioRepository = ItinerarioRepository;
        _itinerarioValidaciones = itinerarioValidaciones;
        _cache = cache;
    }

    /// <inheritdoc/>
    protected override ValidacionResponseDto MapearARespuesta(Validacion validacion) =>
        new(
            validacion.ValidacionID,
            validacion.Estado,
            validacion.FechaValidacion,
            validacion.Observaciones,
            validacion.ItinerarioID,
            validacion.JefeID
        );

    /// <inheritdoc/>
    protected override Validacion CrearEntidad(ValidacionCreateDto dto) =>
        new()
        {
            Estado = dto.Estado,
            FechaValidacion = dto.FechaValidacion,
            Observaciones = dto.Observaciones,
            ItinerarioID = dto.ItinerarioID,
            JefeID = dto.JefeID
        };

    /// <inheritdoc/>
    protected override void AplicarActualizacion(
        Validacion validacion,
        ValidacionCreateDto dto)
    {
        validacion.Estado = dto.Estado;
        validacion.FechaValidacion = dto.FechaValidacion;
        validacion.Observaciones = dto.Observaciones;
        validacion.ItinerarioID = dto.ItinerarioID;
        validacion.JefeID = dto.JefeID;
    }

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado =>
        "Validación no encontrada.";

    // ==========================================
    // CRUD e invalidación de RF-03
    // ==========================================

    /// <inheritdoc/>
    public override async Task CreateAsync(ValidacionCreateDto dto)
    {
        await base.CreateAsync(dto);

        await InvalidarRF03Async(dto.JefeID);
    }

    /// <inheritdoc/>
    public override async Task UpdateAsync(int id, ValidacionCreateDto dto)
    {
        // Obtenemos el jefe anterior antes de actualizar.
        var validacion = await ObtenerExistenteAsync(id);
        var jefeAnterior = validacion.JefeID;

        await base.UpdateAsync(id, dto);

        // Invalidamos al jefe anterior.
        await InvalidarRF03Async(jefeAnterior);

        // Si cambió el jefe, también invalidamos al nuevo.
        if (jefeAnterior != dto.JefeID)
        {
            await InvalidarRF03Async(dto.JefeID);
        }
    }

    /// <inheritdoc/>
    public override async Task DeleteAsync(int id)
    {
        // Obtenemos el jefe antes de eliminar la validación.
        var validacion = await ObtenerExistenteAsync(id);
        var jefeId = validacion.JefeID;

        await base.DeleteAsync(id);

        await InvalidarRF03Async(jefeId);
    }

    // ==========================================
    // Validación del Jefe de Operaciones
    // ==========================================

    /// <inheritdoc/>
    public async Task ValidacionJefeDeOperaciones(
        int JefeID,
        ValidacionItinerarioDto dto)
    {
        // Obtenemos el itinerario.
        var itinerario = await _itinerarioValidaciones
            .GetByIdWithValidacionesAsync(dto.ItinerarioID);

        if (itinerario == null)
        {
            throw new EntidadNoEncontradaException(
                "El itinerario especificado no existe.");
        }

        // Verificamos el estado actual.
        var ultimaValidacion = itinerario.Validaciones
            .OrderByDescending(v => v.FechaValidacion)
            .FirstOrDefault();

        if (ultimaValidacion != null &&
            (ultimaValidacion.Estado == EstadoValidacion.Aprobado ||
             ultimaValidacion.Estado == EstadoValidacion.Rechazado))
        {
            throw new ReglaDeNegocioException(
                $"El itinerario ya se encuentra en estado '{ultimaValidacion.Estado}' y no puede ser modificado.");
        }

        // Guardamos la nueva validación.
        var nuevaValidacion = new Validacion
        {
            Estado = dto.Estado,
            Observaciones = dto.Observaciones,
            ItinerarioID = dto.ItinerarioID,
            JefeID = JefeID,
            FechaValidacion = DateTime.UtcNow
        };

        await Repository.AddAsync(nuevaValidacion);

        // Quitamos la marca de editado porque el Jefe ya lo revisó.
        itinerario.FueEditadoPorGuia = false;

        await _ItinerarioRepository.UpdateAsync(itinerario);

        // Invalidamos RF-02 únicamente cuando el itinerario es aprobado.
        if (dto.Estado == EstadoValidacion.Aprobado)
        {
            try
            {
                await _cache.RemoveAsync(
                    "reportes:actividades-mas-usadas");
            }
            catch (RedisException)
            {
                // Redis no está disponible, pero la validación ya fue guardada.
            }
        }

        // RF-03 incluye todos los estados de validación.
        await InvalidarRF03Async(JefeID);
    }

    // ==========================================
    // Invalidación de caché RF-03
    // ==========================================

    /// <summary>
    /// Invalida las variantes del reporte RF-03 correspondientes a un jefe.
    /// </summary>
    private async Task InvalidarRF03Async(int jefeId)
    {
        // Invalidamos la caché identificada por JefeID.
        try
        {
            await _cache.RemoveAsync(
                $"reportes:validados:{jefeId}");
        }
        catch (RedisException)
        {
            // La operación en base de datos ya fue realizada.
        }

        // Obtenemos el nombre de usuario del jefe.
        var userName = await _validacionRepository
            .ObtenerUserNameJefeAsync(jefeId);

        if (string.IsNullOrWhiteSpace(userName))
        {
            return;
        }

        // Invalidamos la caché identificada por UserName.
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

    // ==========================================
    // Consultas
    // ==========================================

    /// <inheritdoc/>
    public async Task<IEnumerable<ItinerarioParaValidarDto>>
        ObtenerItinerariosParaValidarAsync()
    {
        var itinerarios = await _itinerarioValidaciones
            .GetAllWithUltimaValidacionAsync();

        return itinerarios
            .Select(itinerario =>
            {
                var ultimaValidacion = itinerario.Validaciones
                    .FirstOrDefault();

                return new ItinerarioParaValidarDto(
                    itinerario.ItinerarioID,
                    itinerario.Nombre,
                    itinerario.GuiaID,
                    itinerario.Guia?.Nombre,
                    ultimaValidacion?.Estado.ToString() ?? "EnRevision",
                    ultimaValidacion?.Observaciones ?? string.Empty,
                    itinerario.FechaCreacion,
                    itinerario.FueEditadoPorGuia
                );
            })
            .OrderByDescending(itinerario => itinerario.FechaCreacion)
            .ToList();
    }
}
