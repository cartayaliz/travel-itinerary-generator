using Turist.Domain.Interfaces.Repositories;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.DTOs.Parada;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Mappers;

namespace Turist.Services.Services.Itinerarios;

/// <summary>
/// Implementación de <see cref="IItinerarioConsultaService"/>: consultas de solo lectura
/// de itinerarios por guía, por turista y sus paradas.
/// </summary>
public class ItinerarioConsultaService : IItinerarioConsultaService
{
    private readonly IItinerarioRepository _repository;
    private readonly IItinerarioParadasRepository _paradasRepository;
    private readonly IGuiaRepository _guiaRepository;

    /// <summary>Inicializa una nueva instancia de <see cref="ItinerarioConsultaService"/>.</summary>
    /// <param name="repository">Repositorio de itinerarios, para las consultas por guía.</param>
    /// <param name="paradasRepository">Repositorio de itinerarios con sus paradas (ISP).</param>
    /// <param name="guiaRepository">Repositorio de guías, para resolver el nombre del creador.</param>
    public ItinerarioConsultaService(
        IItinerarioRepository repository,
        IItinerarioParadasRepository paradasRepository,
        IGuiaRepository guiaRepository)
    {
        _repository = repository;
        _paradasRepository = paradasRepository;
        _guiaRepository = guiaRepository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ItinerarioResponseDto>> GetByGuiaIdAsync(int guiaId)
    {
        var itinerarios = await _repository.GetByGuiaIdAsync(guiaId);
        var guia = await _guiaRepository.GetByIdAsync(guiaId);

        return itinerarios
            .Select(i => ItinerarioMapper.ToResponseDto(i, guia?.Nombre))
            .ToList();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<MiItinerarioDto>> GetByTuristaIdAsync(int turistaId)
    {
        var itinerarios = await _paradasRepository.GetByTuristaIdWithParadasOrderedAsync(turistaId);
        return itinerarios.Select(ItinerarioMapper.ToMiItinerarioDto).ToList();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ParadaResponseDto>> GetParadasAsync(int itinerarioId)
    {
        var itinerario = await _paradasRepository.GetByIdWithParadasAsync(itinerarioId)
            ?? throw new EntidadNoEncontradaException($"Itinerario con ID {itinerarioId} no encontrado");

        return itinerario.ItinerarioParadas
            .OrderBy(ip => ip.Orden)
            .Select(ip => ParadaMapper.ToDto(ip.Parada))
            .ToList();
    }
}
