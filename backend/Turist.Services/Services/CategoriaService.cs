using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Categoria;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="ICategoriaService"/>.
/// </summary>
public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;

    /// <summary>Inicializa una nueva instancia de <see cref="CategoriaService"/>.</summary>
    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<CategoriaResponseDto>> GetAllAsync()
    {
        var categorias = await _repository.GetAllAsync();
        return categorias.Select(c => new CategoriaResponseDto(c.CategoriaID, c.Nombre));
    }

    /// <inheritdoc/>
    public async Task<CategoriaResponseDto> GetByIdAsync(int id)
    {
        var categoria = await _repository.GetByIdAsync(id);
        if (categoria == null) throw new EntidadNoEncontradaException("Categoría no encontrada.");
        return new CategoriaResponseDto(categoria.CategoriaID, categoria.Nombre);
    }

    /// <inheritdoc/>
    public async Task CreateAsync(CategoriaCreateDto dto)
    {
        var categoria = new Categoria { Nombre = dto.Nombre };
        await _repository.AddAsync(categoria);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(int id, CategoriaCreateDto dto)
    {
        var categoria = await _repository.GetByIdAsync(id);
        if (categoria == null) throw new EntidadNoEncontradaException("Categoría no encontrada.");
        categoria.Nombre = dto.Nombre;
        await _repository.UpdateAsync(categoria);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
        var categoria = await _repository.GetByIdAsync(id);
        if (categoria == null) throw new EntidadNoEncontradaException("Categoría no encontrada.");
        await _repository.DeleteAsync(categoria);
    }
}
