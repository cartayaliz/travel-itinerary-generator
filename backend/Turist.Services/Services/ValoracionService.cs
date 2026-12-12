using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Validacion;
using Turist.Services.DTOs.Valoracion;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Domain.Enums;
namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IValoracionService"/>.
/// </summary>
public class ValoracionService : IValoracionService
{
    private readonly IValoracionRepository _repository;
    private readonly IVisitaRepository _visitaRepository;
    private readonly IItinerarioRepository _itinerarioRepository;

    /// <summary>Inicializa una nueva instancia de <see cref="ValoracionService"/>.</summary>
    public ValoracionService(
        IValoracionRepository repository,
        IVisitaRepository visitaRepository,
        IItinerarioRepository itinerarioRepository)
    {
        _repository = repository;
        _visitaRepository = visitaRepository;
        _itinerarioRepository = itinerarioRepository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ValoracionResponseDto>> GetAllAsync()
    {
        var valoraciones = await _repository.GetAllAsync();
        return valoraciones.Select(v => new ValoracionResponseDto(
            v.ValoracionID, v.Comentario, v.Fecha, v.Puntuacion, v.TuristaID, v.ItinerarioID, v.VisitaID
        ));
    }

    /// <inheritdoc/>
    public async Task<ValoracionResponseDto> GetByIdAsync(int id)
    {
        var valoracion = await _repository.GetByIdAsync(id);
        if (valoracion == null) throw new EntidadNoEncontradaException("Valoración no encontrada.");

        return new ValoracionResponseDto(
            valoracion.ValoracionID, valoracion.Comentario, valoracion.Fecha,
            valoracion.Puntuacion, valoracion.TuristaID, valoracion.ItinerarioID, valoracion.VisitaID
        );
    }

    /// <inheritdoc/>
    public async Task CreateAsync(ValoracionCreateDto dto)
    {
        // Validación del Arco Exclusivo (Regla de Negocio)
        if (dto.ItinerarioID.HasValue == dto.VisitaID.HasValue)
            throw new ReglaDeNegocioException("La valoración debe estar asociada a un Itinerario o a una Visita (no a ambos).");

        if (dto.Puntuacion < 1 || dto.Puntuacion > 5)
            throw new ReglaDeNegocioException("La puntuación debe estar entre 1 y 5.");

        var valoracion = new Valoracion
        {
            Comentario = dto.Comentario,
            Fecha = dto.Fecha,
            Puntuacion = dto.Puntuacion,
            TuristaID = dto.TuristaID,
            ItinerarioID = dto.ItinerarioID,
            VisitaID = dto.VisitaID
        };
        await _repository.AddAsync(valoracion);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(int id, ValoracionCreateDto dto)
    {
        var valoracion = await _repository.GetByIdAsync(id);
        if (valoracion == null) throw new EntidadNoEncontradaException("Valoración no encontrada.");

        // Mismas validaciones que en el Create
        if (dto.ItinerarioID.HasValue == dto.VisitaID.HasValue)
            throw new ReglaDeNegocioException("La valoración debe estar asociada a un Itinerario o a una Visita.");

        if (dto.Puntuacion < 1 || dto.Puntuacion > 5)
            throw new ReglaDeNegocioException("La puntuación debe estar entre 1 y 5.");

        valoracion.Comentario = dto.Comentario;
        valoracion.Fecha = dto.Fecha;
        valoracion.Puntuacion = dto.Puntuacion;
        valoracion.TuristaID = dto.TuristaID;
        valoracion.ItinerarioID = dto.ItinerarioID;
        valoracion.VisitaID = dto.VisitaID;

        await _repository.UpdateAsync(valoracion);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
        var valoracion = await _repository.GetByIdAsync(id);
        if (valoracion == null) throw new EntidadNoEncontradaException("Valoración no encontrada.");
        await _repository.DeleteAsync(valoracion);
    }
    //=========
    //Un turista valora una visita suya o un itinerario al que está asignado
    //=========

    /// <inheritdoc/>
    public async Task ValorarAsync(ValorarDto dto, int turistaId)
    {
        //Arco exclusivo y puntuación
        if (dto.ItinerarioID.HasValue == dto.VisitaID.HasValue)
            throw new ReglaDeNegocioException("La valoración debe estar asociada a un Itinerario o a una Visita.");
        if (dto.Puntuacion < 1 || dto.Puntuacion > 5)
            throw new ReglaDeNegocioException("La puntuación debe estar entre 1 y 5.");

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
        return valoraciones.Select(v => new ValoracionResponseDto(
            v.ValoracionID, v.Comentario, v.Fecha, v.Puntuacion, v.TuristaID, v.ItinerarioID, v.VisitaID
        ));
    }
}
