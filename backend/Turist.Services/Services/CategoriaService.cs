using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Categoria;
using Turist.Services.Interfaces;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="ICategoriaService"/> sobre
/// <see cref="CrudServiceBase{TEntity, TCreateDto, TResponseDto}"/>.
/// </summary>
public class CategoriaService
    : CrudServiceBase<Categoria, CategoriaCreateDto, CategoriaResponseDto>, ICategoriaService
{
    /// <summary>Inicializa una nueva instancia de <see cref="CategoriaService"/>.</summary>
    /// <param name="repository">Repositorio de categorías.</param>
    public CategoriaService(ICategoriaRepository repository)
        : base(repository)
    {
    }

    /// <inheritdoc/>
    protected override CategoriaResponseDto MapearARespuesta(Categoria categoria) =>
        new(categoria.CategoriaID, categoria.Nombre);

    /// <inheritdoc/>
    protected override Categoria CrearEntidad(CategoriaCreateDto dto) =>
        new() { Nombre = dto.Nombre };

    /// <inheritdoc/>
    protected override void AplicarActualizacion(Categoria categoria, CategoriaCreateDto dto) =>
        categoria.Nombre = dto.Nombre;

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado => "Categoría no encontrada.";
}
