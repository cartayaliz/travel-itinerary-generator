using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Visita;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IVisitaService"/> sobre
/// <see cref="CrudServiceBase{TEntity, TCreateDto, TResponseDto}"/>.
/// </summary>
public class VisitaService
    : CrudServiceBase<Visita, VisitaCreateDto, VisitaResponseDto>, IVisitaService
{
    private readonly IVisitaRepository _repository;
    private readonly IItinerarioRepository _itinerarioRepository;
    private readonly ITuristaRepository _turistaRepository;
    private readonly IDistributedCache _cache;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="VisitaService"/>.
    /// </summary>
    public VisitaService(
        IVisitaRepository repository,
        IItinerarioRepository itinerarioRepository,
        ITuristaRepository turistaRepository,
        IDistributedCache cache)
        : base(repository)
    {
        _repository = repository;
        _itinerarioRepository = itinerarioRepository;
        _turistaRepository = turistaRepository;
        _cache = cache;
    }

    /// <inheritdoc/>
    protected override VisitaResponseDto MapearARespuesta(Visita visita) =>
        new(
            visita.VisitaID,
            visita.Fecha,
            visita.Estado,
            visita.ItinerarioID,
            visita.Turista.UserName,
            visita.ParadaID
        );

    /// <inheritdoc/>
    protected override Visita CrearEntidad(VisitaCreateDto dto) =>
        new()
        {
            Fecha = dto.Fecha,
            Estado = dto.Estado,
            ItinerarioID = dto.ItinerarioID,
            TuristaID = dto.TuristaID,
            ParadaID = dto.ParadaID
        };

    /// <inheritdoc/>
    protected override void AplicarActualizacion(Visita visita, VisitaCreateDto dto)
    {
        visita.Fecha = dto.Fecha;
        visita.Estado = dto.Estado;
        visita.ItinerarioID = dto.ItinerarioID;
        visita.TuristaID = dto.TuristaID;
        visita.ParadaID = dto.ParadaID;
    }

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado => "Visita no encontrada.";

    /// <inheritdoc/>
    public override async Task CreateAsync(VisitaCreateDto dto)
    {
        await base.CreateAsync(dto);
        await InvalidarCacheRF06Async();
    }

    /// <inheritdoc/>
    public override async Task UpdateAsync(int id, VisitaCreateDto dto)
    {
        var visita = await ObtenerExistenteAsync(id);
        var tieneValoracion = visita.Valoracion is not null;

        await base.UpdateAsync(id, dto);
        await InvalidarCacheRF06Async();

        if (tieneValoracion)
            await InvalidarCacheRF04Async();
    }

    /// <inheritdoc/>
    public override async Task DeleteAsync(int id)
    {
        var visita = await ObtenerExistenteAsync(id);
        var tieneValoracion = visita.Valoracion is not null;

        await base.DeleteAsync(id);
        await InvalidarCacheRF06Async();

        if (tieneValoracion)
            await InvalidarCacheRF04Async();
    }

    /// <summary>
    /// Registra una visita validando la asignación del turista y los permisos del guía.
    /// </summary>
    public async Task RegistrarVisitaAsync(
        RegistrarVisitaDto dto,
        int? guiaId = null)
    {
        var itinerario = await _itinerarioRepository.GetByIdAsync(dto.ItinerarioID);

        if (itinerario == null)
            throw new EntidadNoEncontradaException("Itinerario no encontrado.");

        if (guiaId.HasValue && itinerario.GuiaID != guiaId.Value)
        {
            throw new NoAutorizadoException(
                "No puedes registrar visitas en itinerarios de otro guía.");
        }

        var turista = await _turistaRepository.GetByUserNameAsync(dto.UserName);

        if (turista == null)
        {
            throw new EntidadNoEncontradaException(
                $"No se encontró el turista con nombre de usuario '{dto.UserName}'.");
        }

        var turistaId = turista.UsuarioID;

        var turistaAsignado = await _itinerarioRepository
            .IsTuristaAssignedAsync(dto.ItinerarioID, turistaId);

        if (!turistaAsignado)
        {
            throw new ReglaDeNegocioException(
                "El turista no está asignado a este itinerario.");
        }

        var yaVisitado = await _repository.ExisteVisitaAsync(
            dto.ItinerarioID,
            turistaId,
            dto.ParadaID);

        if (yaVisitado)
        {
            throw new ReglaDeNegocioException(
                "El turista ya ha registrado una visita para esta parada en este itinerario.");
        }

        var visita = new Visita
        {
            Fecha = DateTime.UtcNow,
            Estado = dto.Estado,
            ItinerarioID = dto.ItinerarioID,
            TuristaID = turistaId,
            ParadaID = dto.ParadaID
        };

        await _repository.AddAsync(visita);
        await InvalidarCacheRF06Async();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<VisitaResponseDto>> GetByTuristaIdAsync(int turistaId)
    {
        var visitas = await _repository.GetByTuristaIdAsync(turistaId);
        return visitas.Select(MapearARespuesta);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<VisitaResponseDto>> GetByGuiaIdAsync(int guiaId)
    {
        var visitas = await _repository.GetByGuiaIdAsync(guiaId);
        return visitas.Select(MapearARespuesta);
    }

    /// <summary>
    /// Invalida la caché del reporte RF-04.
    /// </summary>
    private async Task InvalidarCacheRF04Async()
    {
        try
        {
            await _cache.RemoveAsync("satisfaccion-esfuerzo");
        }
        catch (RedisException)
        {
            // La operación en la base de datos ya fue completada.
            // La caché expirará según su política de expiración.
        }
    }

    /// <summary>
    /// Invalida la caché del reporte RF-06 de actividades con mayor abandono.
    /// </summary>
    private async Task InvalidarCacheRF06Async()
    {
        try
        {
            await _cache.RemoveAsync("reportes:top-10-actividades-abandono");
        }
        catch (RedisException)
        {
            // La operación en la base de datos ya fue completada.
            // La caché expirará según su política de expiración.
        }
    }
}

