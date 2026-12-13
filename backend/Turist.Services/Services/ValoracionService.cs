using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Validacion;
using Turist.Services.DTOs.Valoracion;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Domain.Enums;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IValoracionService"/> sobre
/// <see cref="CrudServiceBase{TEntity, TCreateDto, TResponseDto}"/>.
/// </summary>
public class ValoracionService
    : CrudServiceBase<Valoracion, ValoracionCreateDto, ValoracionResponseDto>,
      IValoracionService
{
    private readonly IValoracionRepository _repository;
    private readonly IVisitaRepository _visitaRepository;
    private readonly IItinerarioRepository _itinerarioRepository;

    /// <summary>Inicializa una nueva instancia de <see cref="ValoracionService"/>.</summary>
    /// <param name="repository">Repositorio de valoraciones.</param>
    /// <param name="visitaRepository">Repositorio de visitas, para la valoración de visitas.</param>
    /// <param name="itinerarioRepository">Repositorio de itinerarios, para la valoración de itinerarios.</param>
    public ValoracionService(
        IValoracionRepository repository,
        IVisitaRepository visitaRepository,
        IItinerarioRepository itinerarioRepository)
        : base(repository)
    {
        _repository = repository;
        _visitaRepository = visitaRepository;
        _itinerarioRepository = itinerarioRepository;
    }

    /// <inheritdoc/>
    protected override ValoracionResponseDto MapearARespuesta(Valoracion valoracion) =>
        new(valoracion.ValoracionID, valoracion.Comentario, valoracion.Fecha,
            valoracion.Puntuacion, valoracion.TuristaID, valoracion.ItinerarioID,
            valoracion.VisitaID);

    /// <inheritdoc/>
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

    /// <inheritdoc/>
    protected override void AplicarActualizacion(Valoracion valoracion, ValoracionCreateDto dto)
    {
        valoracion.Comentario = dto.Comentario;
        valoracion.Fecha = dto.Fecha;
        valoracion.Puntuacion = dto.Puntuacion;
        valoracion.TuristaID = dto.TuristaID;
        valoracion.ItinerarioID = dto.ItinerarioID;
        valoracion.VisitaID = dto.VisitaID;
    }

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado => "Valoración no encontrada.";

    /// <summary>
    /// Aplica las reglas comunes de toda valoración (arco exclusivo y
    /// puntuación); se invoca desde la creación, la actualización y
    /// <see cref="ValorarAsync"/> para no duplicarlas.
    /// </summary>
    /// <param name="itinerarioId">Itinerario valorado, si lo hay.</param>
    /// <param name="visitaId">Visita valorada, si lo hay.</param>
    /// <param name="puntuacion">Puntuación informada.</param>
    /// <exception cref="ReglaDeNegocioException">Si alguna regla no se cumple.</exception>
    private static void ValidarReglas(int? itinerarioId, int? visitaId, int puntuacion)
    {
        if (itinerarioId.HasValue == visitaId.HasValue)
            throw new ReglaDeNegocioException(
                "La valoración debe estar asociada a un Itinerario o a una Visita (no a ambos).");

        if (puntuacion < 1 || puntuacion > 5)
            throw new ReglaDeNegocioException("La puntuación debe estar entre 1 y 5.");
    }

    /// <summary>
    /// Valida las reglas comunes antes de crear la valoración.
    /// </summary>
    /// <param name="dto">Datos de la valoración a crear.</param>
    /// <returns>Tarea asincrónica de la validación.</returns>
    /// <exception cref="ReglaDeNegocioException">Si alguna regla no se cumple.</exception>
    protected override Task ValidarCreacionAsync(ValoracionCreateDto dto)
    {
        ValidarReglas(dto.ItinerarioID, dto.VisitaID, dto.Puntuacion);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Valida las mismas reglas comunes antes de actualizar.
    /// </summary>
    /// <param name="valoracion">Valoración que se va a actualizar.</param>
    /// <param name="dto">Datos de actualización.</param>
    /// <returns>Tarea asincrónica de la validación.</returns>
    /// <exception cref="ReglaDeNegocioException">Si alguna regla no se cumple.</exception>
    protected override Task ValidarActualizacionAsync(
        Valoracion valoracion, ValoracionCreateDto dto)
    {
        ValidarReglas(dto.ItinerarioID, dto.VisitaID, dto.Puntuacion);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public async Task ValorarAsync(ValorarDto dto, int turistaId)
    {
        ValidarReglas(dto.ItinerarioID, dto.VisitaID, dto.Puntuacion);

        //Comprobar que lo que se valora es del turista y buscar si ya lo valoró
        Valoracion? valoracionExistente = null;

        if (dto.VisitaID is int visitaId)
        {
            var visita = await _visitaRepository.GetByIdAsync(visitaId);
            if (visita == null)
                throw new EntidadNoEncontradaException("Visita no encontrada.");
            if (visita.TuristaID != turistaId)
                throw new NoAutorizadoException("No puedes valorar una visita que no es tuya.");
            if (visita.Estado != EstadoVisita.Completada)
                throw new ReglaDeNegocioException("Solo puedes valorar visitas completadas.");
            valoracionExistente = await _repository.GetByVisitaAndTuristaAsync(turistaId, visitaId);
        }
        else if (dto.ItinerarioID is int itinerarioId)
        {
            var asignado = await _itinerarioRepository.IsTuristaAssignedAsync(itinerarioId, turistaId);
            if (!asignado)
                throw new NoAutorizadoException("No estás asignado a este itinerario.");

            valoracionExistente = await _repository.GetByItinerarioAndTuristaAsync(turistaId, itinerarioId);
        }

        //Si existe se actualiza 
        if (valoracionExistente != null)
        {
            valoracionExistente.Puntuacion = dto.Puntuacion;
            valoracionExistente.Comentario = dto.Comentario;
            valoracionExistente.Fecha = DateTime.UtcNow;
            await _repository.UpdateAsync(valoracionExistente);
            return;
        }

        //Si no existe se crea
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
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ValoracionResponseDto>> GetByTuristaIdAsync(int turistaId)
    {
        var valoraciones = await _repository.GetByTuristaIdAsync(turistaId);
        return valoraciones.Select(MapearARespuesta);
    }
}
