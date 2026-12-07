using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

public interface IPaqueteTuristicoRepository
{
    Task<IEnumerable<PaqueteTuristico>> GetAllAsync();
    Task<PaqueteTuristico?> GetByIdAsync(int id);
    Task AddAsync(PaqueteTuristico paquete);
    Task UpdateAsync(PaqueteTuristico paquete);
    Task DeleteAsync(PaqueteTuristico paquete);
    Task LimpiarCategoriasAsync(int paqueteId);
    Task AsignarCategoriasAsync(List<Paquete_Categoria> categorias);
    Task<List<int>> ObtenerIdsAutorizadosParaGuiaAsync(int guiaId, List<int> paqueteIds);
}