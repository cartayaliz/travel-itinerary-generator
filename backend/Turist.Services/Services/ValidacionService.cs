using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Validacion;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Domain.Enums;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IValidacionService"/>.
/// </summary>
public class ValidacionService : IValidacionService
{
    private readonly IValidacionRepository _repository;
    private readonly IItinerarioRepository _ItinerarioRepository;

    /// <summary>Inicializa una nueva instancia de <see cref="ValidacionService"/>.</summary>
    public ValidacionService(IValidacionRepository repository, IItinerarioRepository ItinerarioRepository)
    {
        _repository = repository;
        _ItinerarioRepository = ItinerarioRepository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ValidacionResponseDto>> GetAllAsync()
    {
        var validaciones = await _repository.GetAllAsync();
        return validaciones.Select(v => new ValidacionResponseDto(
            v.ValidacionID, v.Estado, v.FechaValidacion, v.Observaciones, v.ItinerarioID, v.JefeID
        ));
    }

    /// <inheritdoc/>
    public async Task<ValidacionResponseDto> GetByIdAsync(int id)
    {
        var validacion = await _repository.GetByIdAsync(id);
        if (validacion == null) throw new EntidadNoEncontradaException("Validación no encontrada.");

        return new ValidacionResponseDto(
            validacion.ValidacionID, validacion.Estado, validacion.FechaValidacion,
            validacion.Observaciones, validacion.ItinerarioID, validacion.JefeID
        );
    }

    /// <inheritdoc/>
    public async Task CreateAsync(ValidacionCreateDto dto)
    {
        var validacion = new Validacion
        {
            Estado = dto.Estado,
            FechaValidacion = dto.FechaValidacion,
            Observaciones = dto.Observaciones,
            ItinerarioID = dto.ItinerarioID,
            JefeID = dto.JefeID
        };
        await _repository.AddAsync(validacion);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(int id, ValidacionCreateDto dto)
    {
        var validacion = await _repository.GetByIdAsync(id);
        if (validacion == null) throw new EntidadNoEncontradaException("Validación no encontrada.");

        validacion.Estado = dto.Estado;
        validacion.FechaValidacion = dto.FechaValidacion;
        validacion.Observaciones = dto.Observaciones;
        validacion.ItinerarioID = dto.ItinerarioID;
        validacion.JefeID = dto.JefeID;

        await _repository.UpdateAsync(validacion);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
        var validacion = await _repository.GetByIdAsync(id);
        if (validacion == null) throw new EntidadNoEncontradaException("Validación no encontrada.");
        await _repository.DeleteAsync(validacion);
    }

    /// <inheritdoc/>
    public async Task ValidacionJefeDeOperaciones(int JefeID, ValidacionItinerarioDto dto)
    {
        // Obtenemos el itinerario
        var itinerario = await _ItinerarioRepository.GetByIdWithValidacionesAsync(dto.ItinerarioID);
        if (itinerario == null)
        {
            throw new EntidadNoEncontradaException("El itinerario especificado no existe.");
        }

        // Verificamos el estado actual
        var ultimaValidacion = itinerario.Validaciones
            .OrderByDescending(v => v.FechaValidacion)
            .FirstOrDefault();

        if (ultimaValidacion != null &&
            (ultimaValidacion.Estado == EstadoValidacion.Aprobado ||
            ultimaValidacion.Estado == EstadoValidacion.Rechazado))
        {
            throw new ReglaDeNegocioException($"El itinerario ya se encuentra en estado '{ultimaValidacion.Estado}' y no puede ser modificado.");
        }

        // Guardamos la nueva validación
        var nuevaValidacion = new Validacion
        {
            Estado = dto.Estado,
            Observaciones = dto.Observaciones,
            ItinerarioID = dto.ItinerarioID,
            JefeID = JefeID,
            FechaValidacion = DateTime.UtcNow
        };
        await _repository.AddAsync(nuevaValidacion);

        // Quitamos la marca de editado porque el Jefe ya lo revisó
        itinerario.FueEditadoPorGuia = false;
        await _ItinerarioRepository.UpdateAsync(itinerario);
    }
    /// <inheritdoc/>
    public async Task<IEnumerable<ItinerarioParaValidarDto>>
        ObtenerItinerariosParaValidarAsync()
    {
        var itinerarios = await _ItinerarioRepository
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
