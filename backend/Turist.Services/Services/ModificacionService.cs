using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Modificacion;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Domain.Enums;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IModificacionService"/> sobre
/// <see cref="CrudServiceBase{TEntity, TCreateDto, TResponseDto}"/>.
/// </summary>
public class ModificacionService
    : CrudServiceBase<Modificacion, ModificacionCreateDto, ModificacionResponseDto>,
      IModificacionService
{
    private const string CacheRF06 = "reportes:comparacion-modificaciones-grupo";

    private readonly IModificacionRepository _repository;
    private readonly IItinerarioRepository _itinerarioRepository;
    private readonly IDistributedCache _cache;

    /// <summary>Inicializa una nueva instancia de <see cref="ModificacionService"/>.</summary>
    public ModificacionService(
        IModificacionRepository repository,
        IItinerarioRepository itinerarioRepository,
        IDistributedCache cache)
    private readonly ITuristaRepository _turistaRepository;

    /// <summary>Inicializa una nueva instancia de <see cref="ModificacionService"/>.</summary>
    /// <param name="repository">Repositorio de modificaciones.</param>
    /// <param name="itinerarioRepository">Repositorio de itinerarios, para solicitar y responder.</param>
    /// <param name="turistaRepository">Repositorio de turistas, para obtener el nombre de usuario.</param>
    public ModificacionService(IModificacionRepository repository, IItinerarioRepository itinerarioRepository, ITuristaRepository turistaRepository)
        : base(repository)
    {
        _repository = repository;
        _itinerarioRepository = itinerarioRepository;
        _cache = cache;
        _turistaRepository = turistaRepository;
    }

    /// <inheritdoc/>
    protected override ModificacionResponseDto MapearARespuesta(Modificacion modificacion) =>
        new(
            modificacion.ModificacionID,
            modificacion.FechaSolicitud,
            modificacion.FechaRespuesta,
            modificacion.Estado,
            modificacion.Resultado,
            modificacion.Itinerario.Nombre,
            modificacion.Turista.UserName,
            modificacion.GuiaID
        );

    /// <inheritdoc/>
    protected override Modificacion CrearEntidad(ModificacionCreateDto dto) =>
        new()
        {
            FechaSolicitud = dto.FechaSolicitud,
            FechaRespuesta = dto.FechaRespuesta,
            Estado = dto.Estado,
            Resultado = dto.Resultado,
            ItinerarioID = dto.ItinerarioID,
            TuristaID = dto.TuristaID,
            GuiaID = dto.GuiaID
        };

    /// <inheritdoc/>
    protected override void AplicarActualizacion(
        Modificacion modificacion,
        ModificacionCreateDto dto)
    {
        modificacion.FechaSolicitud = dto.FechaSolicitud;
        modificacion.FechaRespuesta = dto.FechaRespuesta;
        modificacion.Estado = dto.Estado;
        modificacion.Resultado = dto.Resultado;
        modificacion.ItinerarioID = dto.ItinerarioID;
        modificacion.TuristaID = dto.TuristaID;
        modificacion.GuiaID = dto.GuiaID;
    }

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado => "Modificación no encontrada.";

    /// <summary>
    /// Invalida la caché del reporte RF-06 relacionado con las modificaciones
    /// solicitadas por turistas y la comparación de valoraciones por grupo.
    /// </summary>
    private async Task InvalidarCacheRF06Async()
    {
        try
        {
            await _cache.RemoveAsync(CacheRF06);
        }
        catch (RedisException)
        {
            // La modificación ya fue persistida.
            // Si Redis falla, el TTL permitirá renovar el reporte posteriormente.
        }
    }

    /// <inheritdoc/>
    public override async Task CreateAsync(ModificacionCreateDto dto)
    {
        await base.CreateAsync(dto);

        await InvalidarCacheRF06Async();
    }

    /// <inheritdoc/>
    public override async Task UpdateAsync(int id, ModificacionCreateDto dto)
    {
        await base.UpdateAsync(id, dto);

        await InvalidarCacheRF06Async();
    }

    /// <inheritdoc/>
    public override async Task DeleteAsync(int id)
    {
        await base.DeleteAsync(id);

        await InvalidarCacheRF06Async();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ModificacionResponseDto>> GetByTuristaIdAsync(
        int turistaId)
    {
        var modificaciones = await _repository.GetByTuristaIdAsync(turistaId);
        return modificaciones.Select(MapearARespuesta);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ModificacionResponseDto>> GetByGuiaIdAsync(
        int guiaId)
    {
        var modificaciones = await _repository.GetByGuiaIdAsync(guiaId);
        return modificaciones.Select(MapearARespuesta);
    }

    /// <inheritdoc/>
    public async Task ResponderModificacionGuiaAsync(
        int modificacionID,
        int guiaID,
        EstadoModificacion estado)
    {
        if (estado != EstadoModificacion.Aprobada &&
            estado != EstadoModificacion.Rechazada)
        {
            throw new ReglaDeNegocioException(
                "El estado debe ser Aprobada o Rechazada.");
        }

        var modificacion = await _repository.GetByIdAsync(modificacionID);

        if (modificacion == null)
            throw new EntidadNoEncontradaException("Modificación no encontrada.");

        var itinerario = await _itinerarioRepository.GetByIdAsync(
            modificacion.ItinerarioID);

        if (itinerario == null)
            throw new EntidadNoEncontradaException("Itinerario no encontrado.");

        if (itinerario.GuiaID != guiaID)
        {
            throw new NoAutorizadoException(
                "No puedes responder solicitudes de itinerarios de otro guía.");
        }

        modificacion.Estado = estado;
        modificacion.FechaRespuesta = DateTime.UtcNow;

        await _repository.UpdateAsync(modificacion);

        await InvalidarCacheRF06Async();
    }

    /// <inheritdoc/>
    public async Task SolicitarModificacionAsync(
        SolicitarModificacionDto dto,
        int turistaId)
    {
        // Validar que el itinerario existe.
        var itinerario = await _itinerarioRepository.GetByIdAsync(dto.ItinerarioID);

        if (itinerario == null)
            throw new EntidadNoEncontradaException("Itinerario no encontrado.");

        var turistaAsignado = await _itinerarioRepository
            .IsTuristaAssignedAsync(dto.ItinerarioID, turistaId);

        // Validar que el turista esté asignado al itinerario.
        if (!turistaAsignado)
        {
            throw new ReglaDeNegocioException(
                "El turista no está asignado a este itinerario.");
        }

        // Crear la modificación.
        var modificacion = new Modificacion
        {
            FechaSolicitud = DateTime.UtcNow,
            FechaRespuesta = null,
            Estado = EstadoModificacion.Pendiente,
            Resultado = dto.Motivo,
            ItinerarioID = dto.ItinerarioID,
            TuristaID = turistaId,
            GuiaID = dto.GuiaID
        };

        await _repository.AddAsync(modificacion);

        await InvalidarCacheRF06Async();
    }
}
