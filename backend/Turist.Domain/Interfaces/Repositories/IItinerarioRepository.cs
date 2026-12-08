using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

public interface IItinerarioRepository
{
    Task<IEnumerable<Itinerario>> GetAllAsync();
    Task<Itinerario?> GetByIdAsync(int id);
    Task AddAsync(Itinerario itinerario);
    Task UpdateAsync(Itinerario itinerario);
    Task DeleteAsync(Itinerario itinerario);

    Task LimpiarParadasAsync(int itinerarioId);
    Task AsignarParadasAsync(List<Itinerario_Parada> paradas);

    Task LimpiarPaquetesAsync(int itinerarioId);
    Task AsignarPaquetesAsync(List<Itinerario_Paquete> paquetes);

    Task LimpiarTuristasAsync(int itinerarioId);
    Task AsignarTuristasAsync(List<Itinerario_Turista> turistas);

    Task<IEnumerable<Itinerario>> GetAllWithParadasOrderedAsync();

    Task<bool> IsTuristaAssignedAsync(int itinerarioId, int turistaId);
    Task<Itinerario?> GetByIdWithValidacionesAsync(int id);
    Task<IEnumerable<Itinerario>> GetByTuristaIdWithParadasOrderedAsync(int turistaId);

    Task<Itinerario?> GetByIdWithParadasAsync(int id);
    Task ReemplazarParadaAsync(Itinerario itinerario, Itinerario_Parada itemAnterior,
    Itinerario_Parada itemNuevo);

    Task<IEnumerable<Itinerario>> GetByGuiaIdAsync(int guiaId);
    Task<IEnumerable<Itinerario>> GetAllWithUltimaValidacionAsync();
}
