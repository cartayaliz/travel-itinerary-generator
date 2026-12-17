using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.DTOs.Parada;
using Turist.Services.Interfaces.Itinerarios;

namespace Turist.Services.Services.Itinerarios;

/// <summary>
/// Fachada de <see cref="IItinerarioService"/>: actúa como dispatcher y delega cada
/// operación en el servicio enfocado correspondiente (patrón Facade).
/// </summary>
/// <remarks>
/// El controlador inyecta únicamente esta clase; la composición de los cinco
/// servicios especializados es un detalle interno de la fachada.
/// </remarks>
public class ItinerarioService : IItinerarioService
{
    private readonly IItinerarioCrudService _crud;
    private readonly IItinerarioConsultaService _consulta;
    private readonly IItinerarioAsignacionService _asignacion;
    private readonly IItinerarioGeneracionService _generacion;
    private readonly IItinerarioReemplazoService _reemplazo;

    /// <summary>Inicializa una nueva instancia de la fachada <see cref="ItinerarioService"/>.</summary>
    /// <param name="crud">Servicio CRUD de itinerarios.</param>
    /// <param name="consulta">Servicio de consultas de itinerarios.</param>
    /// <param name="asignacion">Servicio de asignaciones N:M.</param>
    /// <param name="generacion">Servicio de generación automática.</param>
    /// <param name="reemplazo">Servicio de reemplazo de paradas canceladas.</param>
    public ItinerarioService(
        IItinerarioCrudService crud,
        IItinerarioConsultaService consulta,
        IItinerarioAsignacionService asignacion,
        IItinerarioGeneracionService generacion,
        IItinerarioReemplazoService reemplazo)
    {
        _crud = crud;
        _consulta = consulta;
        _asignacion = asignacion;
        _generacion = generacion;
        _reemplazo = reemplazo;
    }

    // ==========================================
    // CRUD (IItinerarioCrudService)
    // ==========================================

    /// <inheritdoc/>
    public Task<IEnumerable<ItinerarioResponseDto>> GetAllAsync() => _crud.GetAllAsync();

    /// <inheritdoc/>
    public Task<ItinerarioResponseDto> GetByIdAsync(int id) => _crud.GetByIdAsync(id);

    /// <inheritdoc/>
    public Task CreateAsync(ItinerarioCreateDto dto) => _crud.CreateAsync(dto);

    /// <inheritdoc/>
    public Task UpdateAsync(int id, ItinerarioCreateDto dto) => _crud.UpdateAsync(id, dto);

    /// <inheritdoc/>
    public Task DeleteAsync(int id) => _crud.DeleteAsync(id);

    // ==========================================
    // Consultas (IItinerarioConsultaService)
    // ==========================================

    /// <inheritdoc/>
    public Task<IEnumerable<ItinerarioResponseDto>> GetByGuiaIdAsync(int guiaId)
        => _consulta.GetByGuiaIdAsync(guiaId);

    /// <inheritdoc/>
    public Task<IEnumerable<MiItinerarioDto>> GetByTuristaIdAsync(int turistaId)
        => _consulta.GetByTuristaIdAsync(turistaId);

    /// <inheritdoc/>
    public Task<IEnumerable<ParadaResponseDto>> GetParadasAsync(int itinerarioId)
        => _consulta.GetParadasAsync(itinerarioId);

    // ==========================================
    // Asignaciones (IItinerarioAsignacionService)
    // ==========================================

    /// <inheritdoc/>
    public Task AsignarParadasAsync(int itinerarioId, List<AsignarParadaAItinerarioDto> paradas)
        => _asignacion.AsignarParadasAsync(itinerarioId, paradas);

    /// <inheritdoc/>
    public Task AsignarPaquetesAsync(int itinerarioId, List<AsignarPaqueteAItinerarioDto> paquetes)
        => _asignacion.AsignarPaquetesAsync(itinerarioId, paquetes);

    /// <inheritdoc/>
    public Task AsignarTuristasAsync(
        int itinerarioId,
        List<AsignarTuristaAItinerarioDto> turistas,
        int? grupoId = null,
        string? nombreGrupo = null)
        => _asignacion.AsignarTuristasAsync(itinerarioId, turistas, grupoId, nombreGrupo);

    /// <inheritdoc/>
    public Task DesasignarTuristasAsync(int itinerarioId, List<int> turistaIds)
        => _asignacion.DesasignarTuristasAsync(itinerarioId, turistaIds);

    // ==========================================
    // Generación (IItinerarioGeneracionService)
    // ==========================================

    /// <inheritdoc/>
    public Task<Itinerario> GenerarItinerarioAutomaticoAsync(ItineraryGenerationParametersDto dto)
        => _generacion.GenerarItinerarioAutomaticoAsync(dto);

    // ==========================================
    // Reemplazo de paradas (IItinerarioReemplazoService)
    // ==========================================

    /// <inheritdoc/>
    public Task<CancelarParadaRespuestaDto> ReemplazarParadaCanceladaAsync(CancelarParadaItinerarioDto dto)
        => _reemplazo.ReemplazarParadaCanceladaAsync(dto);
}
