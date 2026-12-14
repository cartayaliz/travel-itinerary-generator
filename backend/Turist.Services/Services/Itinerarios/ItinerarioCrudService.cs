using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Mappers;

namespace Turist.Services.Services.Itinerarios;

/// <summary>
/// Implementación de <see cref="IItinerarioCrudService"/>: operaciones CRUD de itinerarios.
/// </summary>
public class ItinerarioCrudService : IItinerarioCrudService
{
    private readonly IItinerarioRepository _repository;
    private readonly IItinerarioValidacionRepository _itinerarioValidaciones;
    private readonly IGuiaRepository _guiaRepository;
    private readonly IValidacionRepository _validacionRepository;

    /// <summary>Inicializa una nueva instancia de <see cref="ItinerarioCrudService"/>.</summary>
    /// <param name="repository">Repositorio de itinerarios.</param>
    /// <param name="itinerarioValidaciones">Repositorio de itinerarios con sus validaciones (ISP).</param>
    /// <param name="guiaRepository">Repositorio de guías, para resolver el nombre del creador.</param>
    /// <param name="validacionRepository">Repositorio de validaciones, para reiniciar el estado al editar.</param>
    public ItinerarioCrudService(
        IItinerarioRepository repository,
        IItinerarioValidacionRepository itinerarioValidaciones,
        IGuiaRepository guiaRepository,
        IValidacionRepository validacionRepository)
    {
        _repository = repository;
        _itinerarioValidaciones = itinerarioValidaciones;
        _guiaRepository = guiaRepository;
        _validacionRepository = validacionRepository;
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
                nombresGuias.TryGetValue(i.GuiaID, out var nombreGuia) ? nombreGuia : null))
            .ToList();
    }

    /// <inheritdoc/>
    public async Task<ItinerarioResponseDto> GetByIdAsync(int id)
    {
        var itinerario = await _itinerarioValidaciones.GetByIdWithValidacionesAsync(id)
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
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(int id, ItinerarioCreateDto dto)
    {
        var itinerario = await _repository.GetByIdAsync(id)
            ?? throw new EntidadNoEncontradaException("Itinerario no encontrado.");

        itinerario.Nombre = dto.Nombre;
        itinerario.Origen = dto.Origen;
        itinerario.GuiaID = dto.GuiaID;
        itinerario.CantidadActividades = dto.CantidadActividades;
        itinerario.ProporcionVisitas = dto.ProporcionVisitas;
        itinerario.ProporcionExcursiones = dto.ProporcionExcursiones;
        itinerario.ProporcionTalleres = dto.ProporcionTalleres;
        itinerario.CoberturaCategorias = dto.CoberturaCategorias;

        // Actualizamos fecha
        itinerario.FechaCreacion = DateTime.UtcNow;

        itinerario.FueEditadoPorGuia = true;

        // Borramos las validaciones anteriores para que vuelva a estar EnRevision
        await _validacionRepository.EliminarValidacionesPorItinerarioIdAsync(id);

        await _repository.UpdateAsync(itinerario);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
        var itinerario = await _repository.GetByIdAsync(id)
            ?? throw new EntidadNoEncontradaException("Itinerario no encontrado.");

        await _repository.DeleteAsync(itinerario);
    }
}
