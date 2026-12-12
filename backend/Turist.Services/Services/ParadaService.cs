using Turist.Domain.Interfaces.Repositories;
using Turist.Services.DTOs.Parada;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Services.Mappers;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IParadaService"/>.
/// </summary>
public class ParadaService : IParadaService
{
    private readonly IParadaRepository _repository;

    /// <summary>Inicializa una nueva instancia de <see cref="ParadaService"/>.</summary>
    public ParadaService(IParadaRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ParadaResponseDto>> GetAllAsync()
    {
        var paradas = await _repository.GetAllAsync();
        return paradas.Select(p => p.ToDto());
    }

    /// <inheritdoc/>
    public async Task<ParadaResponseDto> GetByIdAsync(int id)
    {
        var parada = await _repository.GetByIdAsync(id);
        if (parada == null) throw new EntidadNoEncontradaException("Parada no encontrada.");

        return parada.ToDto();
    }

    /// <inheritdoc/>
    public async Task CreateAsync(ParadaCreateDto dto)
    {
        var paradasExistentes = await _repository.GetAllAsync();
        var existeNombre = paradasExistentes.Any(p => p.Nombre.Equals(dto.Nombre, StringComparison.OrdinalIgnoreCase));

        if (existeNombre)
        {
            throw new ReglaDeNegocioException($"Ya existe una parada registrada con el nombre '{dto.Nombre}'.");
        }
        var parada = dto.ToEntity();
        await _repository.AddAsync(parada);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(int id, ParadaCreateDto dto)
    {
        var parada = await _repository.GetByIdAsync(id);
        if (parada == null) throw new EntidadNoEncontradaException("Parada no encontrada.");

        dto.UpdateEntity(parada);
        await _repository.UpdateAsync(parada);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
        var parada = await _repository.GetByIdAsync(id);
        if (parada == null) throw new EntidadNoEncontradaException("Parada no encontrada.");

        await _repository.DeleteAsync(parada);
    }
}
