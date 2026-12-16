using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Validacion;
using Turist.Services.DTOs.Valoracion;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Domain.Enums;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IValoracionService"/> sobre
/// <see cref="CrudServiceBase{TEntity, TCreateDto, TResponseDto}"/>.
/// Gestiona las valoraciones de turistas e invalida la caché del reporte RF-04
/// cuando se modifican valoraciones asociadas a visitas.
/// </summary>
public class ValoracionService
    : CrudServiceBase<Valoracion, ValoracionCreateDto, ValoracionResponseDto>,
      IValoracionService
{
    private readonly IValoracionRepository _repository;
    private readonly IVisitaRepository _visitaRepository;
    private readonly IItinerarioRepository _itinerarioRepository;
    private readonly IDistributedCache _cache;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="ValoracionService"/>.
    /// </summary>
    /// <param name="repository">Repositorio de valoraciones.</param>
    /// <param name="visitaRepository">Repositorio de visitas.</param>
    /// <param name="itinerarioRepository">Repositorio de itinerarios.</param>
    /// <param name="cache">Servicio de caché distribuida.</param>
    public ValoracionService(
        IValoracionRepository repository,
        IVisitaRepository visitaRepository,
        IItinerarioRepository itinerarioRepository,
        IDistributedCache cache)
        : base(repository)
    {
        _repository = repository;
        _visitaRepository = visitaRepository;
        _itinerarioRepository = itinerarioRepository;
        _cache = cache;
    }

    /// <summary>
    /// Convierte una entidad de valoración en su DTO de respuesta.
    /// </summary>
    /// <param name="valoracion">Valoración que se desea convertir.</param>
    /// <returns>DTO con los datos de la valoración.</returns>
    protected override ValoracionResponseDto MapearARespuesta(Valoracion valoracion) =>
        new(
            valoracion.ValoracionID,
            valoracion.Comentario,
            valoracion.Fecha,
            valoracion.Puntuacion,
            valoracion.TuristaID,
            valoracion.ItinerarioID,
            valoracion.VisitaID
        );

    /// <summary>
    /// Crea una entidad de valoración a partir de un DTO.
    /// </summary>
    /// <param name="dto">Datos necesarios para crear la valoración.</param>
    /// <returns>Nueva entidad de valoración.</returns>
    protected override Valoracion CrearEntidad(ValoracionCreateDto dto) =>
        new()
        {
            Comentario = dto.Comentario,
            Fecha = dto.Fecha,
            Puntuacion = dto.Puntuacion,
            TuristaID = dto.TuristaID,
            ItinerarioID = dto.ItinerarioID,
            VisitaID = dto.VisitaID
        };

    /// <summary>
    /// Actualiza los datos de una valoración existente.
    /// </summary>
    /// <param name="valoracion">Entidad que se actualizará.</param>
    /// <param name="dto">Nuevos datos de la valoración.</param>
    protected override void AplicarActualizacion(
        Valoracion valoracion,
        ValoracionCreateDto dto)
    {
        valoracion.Comentario = dto.Comentario;
        valoracion.Fecha = dto.Fecha;
        valoracion.Puntuacion = dto.Puntuacion;
        valoracion.TuristaID = dto.TuristaID;
        valoracion.ItinerarioID = dto.ItinerarioID;
        valoracion.VisitaID = dto.VisitaID;
    }

    /// <summary>
    /// Obtiene el mensaje utilizado cuando una valoración no existe.
    /// </summary>
    protected override string MensajeNoEncontrado =>
        "Valoración no encontrada.";

    /// <summary>
    /// Comprueba las reglas de negocio de una valoración.
    /// </summary>
    /// <param name="itinerarioId">Identificador opcional del itinerario.</param>
    /// <param name="visitaId">Identificador opcional de la visita.</param>
    /// <param name="puntuacion">Puntuación asignada por el turista.</param>
    /// <exception cref="ReglaDeNegocioException">
    /// Se produce si la valoración no está asociada exactamente a un itinerario
    /// o una visita, o si la puntuación no está entre 1 y 5.
    /// </exception>
    private static void ValidarReglas(
        int? itinerarioId,
        int? visitaId,
        int puntuacion)
    {
        if (itinerarioId.HasValue == visitaId.HasValue)
        {
            throw new ReglaDeNegocioException(
                "La valoración debe estar asociada a un Itinerario o a una Visita (no a ambos).");
        }

        if (puntuacion < 1 || puntuacion > 5)
            throw new ReglaDeNegocioException(
                "La puntuación debe estar entre 1 y 5.");
    }

    /// <summary>
    /// Valida los datos antes de crear una valoración.
    /// </summary>
    /// <param name="dto">Datos de la valoración que se desea crear.</param>
    /// <returns>Tarea que representa la validación.</returns>
    protected override Task ValidarCreacionAsync(ValoracionCreateDto dto)
    {
        ValidarReglas(dto.ItinerarioID, dto.VisitaID, dto.Puntuacion);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Valida los datos antes de actualizar una valoración.
    /// </summary>
    /// <param name="valoracion">Valoración existente.</param>
    /// <param name="dto">Nuevos datos de la valoración.</param>
    /// <returns>Tarea que representa la validación.</returns>
    protected override Task ValidarActualizacionAsync(
        Valoracion valoracion,
        ValoracionCreateDto dto)
    {
        ValidarReglas(dto.ItinerarioID, dto.VisitaID, dto.Puntuacion);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Crea una valoración e invalida RF-04 si está asociada a una visita.
    /// </summary>
    /// <param name="dto">Datos de la valoración.</param>
    /// <returns>Tarea que representa la operación.</returns>
    public override async Task CreateAsync(ValoracionCreateDto dto)
    {
        await base.CreateAsync(dto);

        if (dto.VisitaID.HasValue)
            await InvalidarCacheRF04Async();
    }

    /// <summary>
    /// Actualiza una valoración e invalida RF-04 si afecta a una visita.
    /// </summary>
    /// <param name="id">Identificador de la valoración.</param>
    /// <param name="dto">Nuevos datos de la valoración.</param>
    /// <returns>Tarea que representa la operación.</returns>
    public override async Task UpdateAsync(int id, ValoracionCreateDto dto)
    {
        var existente = await ObtenerExistenteAsync(id);
        var afectaReporte =
            existente.VisitaID.HasValue || dto.VisitaID.HasValue;

        await base.UpdateAsync(id, dto);

        if (afectaReporte)
            await InvalidarCacheRF04Async();
    }

    /// <summary>
    /// Elimina una valoración e invalida RF-04 si estaba asociada a una visita.
    /// </summary>
    /// <param name="id">Identificador de la valoración.</param>
    /// <returns>Tarea que representa la operación.</returns>
    public override async Task DeleteAsync(int id)
    {
        var existente = await ObtenerExistenteAsync(id);
        var afectaReporte = existente.VisitaID.HasValue;

        await base.DeleteAsync(id);

        if (afectaReporte)
            await InvalidarCacheRF04Async();
    }

    /// <inheritdoc/>
    public async Task ValorarAsync(ValorarDto dto, int turistaId)
    {
        ValidarReglas(dto.ItinerarioID, dto.VisitaID, dto.Puntuacion);

        Valoracion? valoracionExistente = null;

        if (dto.VisitaID is int visitaId)
        {
            var visita = await _visitaRepository.GetByIdAsync(visitaId);

            if (visita == null)
                throw new EntidadNoEncontradaException("Visita no encontrada.");

            if (visita.TuristaID != turistaId)
                throw new NoAutorizadoException(
                    "No puedes valorar una visita que no es tuya.");

            if (visita.Estado != EstadoVisita.Completada)
                throw new ReglaDeNegocioException(
                    "Solo puedes valorar visitas completadas.");

            valoracionExistente =
                await _repository.GetByVisitaAndTuristaAsync(turistaId, visitaId);
        }
        else if (dto.ItinerarioID is int itinerarioId)
        {
            var asignado = await _itinerarioRepository
                .IsTuristaAssignedAsync(itinerarioId, turistaId);

            if (!asignado)
                throw new NoAutorizadoException(
                    "No estás asignado a este itinerario.");

            valoracionExistente =
                await _repository.GetByItinerarioAndTuristaAsync(
                    turistaId, itinerarioId);
        }

        // Si existe, se actualiza.
        if (valoracionExistente != null)
        {
            valoracionExistente.Puntuacion = dto.Puntuacion;
            valoracionExistente.Comentario = dto.Comentario;
            valoracionExistente.Fecha = DateTime.UtcNow;

            await _repository.UpdateAsync(valoracionExistente);

            if (dto.VisitaID.HasValue)
                await InvalidarCacheRF04Async();

            return;
        }

        // Si no existe, se crea.
        var nuevaValoracion = new Valoracion
        {
            Comentario = dto.Comentario,
            Fecha = DateTime.UtcNow,
            Puntuacion = dto.Puntuacion,
            TuristaID = turistaId,
            ItinerarioID = dto.ItinerarioID,
            VisitaID = dto.VisitaID
        };

        await _repository.AddAsync(nuevaValoracion);

        if (dto.VisitaID.HasValue)
            await InvalidarCacheRF04Async();
    }

    /// <summary>
    /// Invalida la caché del reporte RF-04.
    /// </summary>
    /// <returns>Tarea que representa la operación de invalidación.</returns>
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
    /// Obtiene todas las valoraciones registradas por un turista.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns>Lista de DTO de las valoraciones del turista.</returns>
    public async Task<IEnumerable<ValoracionResponseDto>> GetByTuristaIdAsync(
        int turistaId)
    {
        var valoraciones = await _repository.GetByTuristaIdAsync(turistaId);
        return valoraciones.Select(MapearARespuesta);
    }
}
