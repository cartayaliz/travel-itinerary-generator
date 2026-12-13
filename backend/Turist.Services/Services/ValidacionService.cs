using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Validacion;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Domain.Enums;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IValidacionService"/> sobre
/// <see cref="CrudServiceBase{TEntity, TCreateDto, TResponseDto}"/>.
/// </summary>
public class ValidacionService
    : CrudServiceBase<Validacion, ValidacionCreateDto, ValidacionResponseDto>,
      IValidacionService
{
    private readonly IItinerarioRepository _ItinerarioRepository;
    private readonly IItinerarioValidacionRepository _itinerarioValidaciones;

    /// <summary>Inicializa una nueva instancia de <see cref="ValidacionService"/>.</summary>
    /// <param name="repository">Repositorio de validaciones.</param>
    /// <param name="ItinerarioRepository">Repositorio de itinerarios, para el flujo del jefe.</param>
    /// <param name="itinerarioValidaciones">Repositorio de itinerarios con sus validaciones (ISP).</param>
    public ValidacionService(
        IValidacionRepository repository,
        IItinerarioRepository ItinerarioRepository,
        IItinerarioValidacionRepository itinerarioValidaciones)
        : base(repository)
    {
        _ItinerarioRepository = ItinerarioRepository;
        _itinerarioValidaciones = itinerarioValidaciones;
    }

    /// <inheritdoc/>
    protected override ValidacionResponseDto MapearARespuesta(Validacion validacion) =>
        new(validacion.ValidacionID, validacion.Estado, validacion.FechaValidacion,
            validacion.Observaciones, validacion.ItinerarioID, validacion.JefeID);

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
    protected override void AplicarActualizacion(Validacion validacion, ValidacionCreateDto dto)
    {
        validacion.Estado = dto.Estado;
        validacion.FechaValidacion = dto.FechaValidacion;
        validacion.Observaciones = dto.Observaciones;
        validacion.ItinerarioID = dto.ItinerarioID;
        validacion.JefeID = dto.JefeID;
    }

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado => "Validación no encontrada.";

    /// <inheritdoc/>
    public async Task ValidacionJefeDeOperaciones(int JefeID, ValidacionItinerarioDto dto)
    {
        // Obtenemos el itinerario
        var itinerario = await _itinerarioValidaciones.GetByIdWithValidacionesAsync(dto.ItinerarioID);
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
        await Repository.AddAsync(nuevaValidacion);

        // Quitamos la marca de editado porque el Jefe ya lo revisó
        itinerario.FueEditadoPorGuia = false;
        await _ItinerarioRepository.UpdateAsync(itinerario);
    }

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
