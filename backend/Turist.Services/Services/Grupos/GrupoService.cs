using Turist.Services.DTOs.Grupo;
using Turist.Services.Interfaces.Grupos;

namespace Turist.Services.Services.Grupos;

/// <summary>
/// Fachada que delega el CRUD y la gestión de membresía en servicios especializados.
/// </summary>
public class GrupoService : IGrupoService
{
    private readonly IGrupoCrudService _crud;
    private readonly IGrupoMembresiaService _membresia;

    /// <summary>
    /// Inicializa la fachada con los servicios especializados de grupos.
    /// </summary>
    /// <param name="crud">Servicio de operaciones CRUD.</param>
    /// <param name="membresia">Servicio de gestión de miembros y eliminación segura.</param>
    public GrupoService(IGrupoCrudService crud, IGrupoMembresiaService membresia)
    {
        _crud = crud;
        _membresia = membresia;
    }

    /// <inheritdoc/>
    public Task<IEnumerable<GrupoResponseDto>> GetAllAsync() =>
        _crud.GetAllAsync();

    /// <inheritdoc/>
    public Task<GrupoResponseDto> GetByIdAsync(int id) =>
        _crud.GetByIdAsync(id);

    /// <inheritdoc/>
    public Task CreateAsync(GrupoCreateDto dto) =>
        _crud.CreateAsync(dto);

    /// <inheritdoc/>
    public Task UpdateAsync(int id, GrupoCreateDto dto) =>
        _crud.UpdateAsync(id, dto);

    /// <inheritdoc/>
    public Task DeleteAsync(int id) =>
        _membresia.EliminarGrupoAsync(id);

    /// <inheritdoc/>
    public Task ReemplazarMiembrosAsync(int grupoId, List<int> turistaIds) =>
        _membresia.ReemplazarMiembrosAsync(grupoId, turistaIds);
}
