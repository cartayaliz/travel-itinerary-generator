using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Modificacion;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Domain.Enums;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IModificacionService"/>.
/// </summary>
public class ModificacionService : IModificacionService
{
    private readonly IModificacionRepository _repository;
    private readonly IItinerarioRepository _itinerarioRepository;

    /// <summary>Inicializa una nueva instancia de <see cref="ModificacionService"/>.</summary>
    public ModificacionService(IModificacionRepository repository, IItinerarioRepository itinerarioRepository)
    {
        _repository = repository;
        _itinerarioRepository = itinerarioRepository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ModificacionResponseDto>> GetAllAsync()
    {
        var modificaciones = await _repository.GetAllAsync();
        return modificaciones.Select(m => new ModificacionResponseDto(
            m.ModificacionID,
            m.FechaSolicitud,
            m.FechaRespuesta,
            m.Estado,
            m.Resultado,
            m.ItinerarioID,
            m.TuristaID,
            m.GuiaID
        ));
    }

    /// <inheritdoc/>
    public async Task<ModificacionResponseDto> GetByIdAsync(int id)
    {
        var modificacion = await _repository.GetByIdAsync(id);
        if (modificacion == null) throw new EntidadNoEncontradaException("Modificación no encontrada.");

        return new ModificacionResponseDto(
            modificacion.ModificacionID,
            modificacion.FechaSolicitud,
            modificacion.FechaRespuesta,
            modificacion.Estado,
            modificacion.Resultado,
            modificacion.ItinerarioID,
            modificacion.TuristaID,
            modificacion.GuiaID
        );
    }

    /// <inheritdoc/>
    public async Task CreateAsync(ModificacionCreateDto dto)
    {
        var modificacion = new Modificacion
        {
            FechaSolicitud = dto.FechaSolicitud,
            FechaRespuesta = dto.FechaRespuesta,
            Estado = dto.Estado,
            Resultado = dto.Resultado,
            ItinerarioID = dto.ItinerarioID,
            TuristaID = dto.TuristaID,
            GuiaID = dto.GuiaID
        };
        await _repository.AddAsync(modificacion);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(int id, ModificacionCreateDto dto)
    {
        var modificacion = await _repository.GetByIdAsync(id);
        if (modificacion == null) throw new EntidadNoEncontradaException("Modificación no encontrada.");

        modificacion.FechaSolicitud = dto.FechaSolicitud;
        modificacion.FechaRespuesta = dto.FechaRespuesta;
        modificacion.Estado = dto.Estado;
        modificacion.Resultado = dto.Resultado;
        modificacion.ItinerarioID = dto.ItinerarioID;
        modificacion.TuristaID = dto.TuristaID;
        modificacion.GuiaID = dto.GuiaID;

        await _repository.UpdateAsync(modificacion);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
        var modificacion = await _repository.GetByIdAsync(id);
        if (modificacion == null) throw new EntidadNoEncontradaException("Modificación no encontrada.");
        await _repository.DeleteAsync(modificacion);
    }
   
    //nuevo para filtrar por turista id, revisar si las funciones anteriores siguen siendo necesarias

    /// <inheritdoc/>
    public async Task<IEnumerable<ModificacionResponseDto>> GetByTuristaIdAsync(int turistaId)
    {
        var modificaciones = await _repository.GetByTuristaIdAsync(turistaId);

        return modificaciones.Select(m => new ModificacionResponseDto(
            m.ModificacionID,
            m.FechaSolicitud,
            m.FechaRespuesta,
            m.Estado,
            m.Resultado,
            m.ItinerarioID,
            m.TuristaID,
            m.GuiaID
        ));
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ModificacionResponseDto>> GetByGuiaIdAsync(int guiaId)
    {
        var modificaciones = await _repository.GetByGuiaIdAsync(guiaId);

        return modificaciones.Select(m => new ModificacionResponseDto(
            m.ModificacionID,
            m.FechaSolicitud,
            m.FechaRespuesta,
            m.Estado,
            m.Resultado,
            m.ItinerarioID,
            m.TuristaID,
            m.GuiaID
        ));
    }

    /// <inheritdoc/>
    public async Task ResponderModificacionGuiaAsync(
        int modificacionID,
        int guiaID,
        EstadoModificacion estado)
    {
        if (estado != EstadoModificacion.Aprobada && estado != EstadoModificacion.Rechazada)
            throw new ReglaDeNegocioException("El estado debe ser Aprobada o Rechazada.");

        var modificacion = await _repository.GetByIdAsync(modificacionID);
        if (modificacion == null)
            throw new EntidadNoEncontradaException("Modificación no encontrada.");

        var itinerario = await _itinerarioRepository.GetByIdAsync(modificacion.ItinerarioID);
        if (itinerario == null)
            throw new EntidadNoEncontradaException("Itinerario no encontrado.");

        if (itinerario.GuiaID != guiaID)
            throw new NoAutorizadoException("No puedes responder solicitudes de itinerarios de otro guía.");

        modificacion.Estado = estado;
        modificacion.FechaRespuesta = DateTime.UtcNow;

        await _repository.UpdateAsync(modificacion);
    }

    //=============
    //Solicita una modificacion de un itinerario por un turista
    //===============

    /// <inheritdoc/>
    public async Task SolicitarModificacionAsync(SolicitarModificacionDto dto, int turistaId)
    {
         // Validar que el itinerario existe
        var itinerario = await _itinerarioRepository.GetByIdAsync(dto.ItinerarioID);

        if (itinerario == null)
            throw new EntidadNoEncontradaException("Itinerario no encontrado.");

        var turistaAsignado = await _itinerarioRepository
            .IsTuristaAssignedAsync(dto.ItinerarioID, turistaId);
 // Validar que el turista esté asignado al itinerario 
        if (!turistaAsignado)
            throw new ReglaDeNegocioException("El turista no está asignado a este itinerario.");
  // Crear la Modificación
        var modificacion = new Modificacion
        {
            FechaSolicitud = DateTime.UtcNow,
            FechaRespuesta = null,
            Estado = EstadoModificacion.Pendiente, // <-- Siempre empieza Pendiente
            Resultado = dto.Motivo,
            ItinerarioID = dto.ItinerarioID,
            TuristaID = turistaId,
            GuiaID = dto.GuiaID // Puede ser null si no pide apoyo
        };

        await _repository.AddAsync(modificacion);
    }
}
