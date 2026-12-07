using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.DTOs.Parada;
namespace Turist.Services.Interfaces;

public interface IItinerarioService : ICrudService<ItinerarioResponseDto, ItinerarioCreateDto>
{
    Task<Itinerario> GenerarItinerarioAutomaticoAsync(ItineraryGenerationParametersDto dto);
    Task AsignarPaquetesAsync(int itinerarioId, List<AsignarPaqueteAItinerarioDto> paquetes);
    Task AsignarTuristasAsync(int itinerarioId, List<AsignarTuristaAItinerarioDto> turistas);
    Task AsignarParadasAsync(int itinerarioId, List<AsignarParadaAItinerarioDto> paradas);
    Task<IEnumerable<MiItinerarioDto>> GetByTuristaIdAsync(int turistaId);
    Task<IEnumerable<ParadaResponseDto>> GetParadasAsync(int itinerarioId);
    Task<CancelarParadaRespuestaDto> ReemplazarParadaCanceladaAsync(CancelarParadaItinerarioDto dto);
    Task<IEnumerable<ItinerarioResponseDto>> GetByGuiaIdAsync(int guiaId);
}
