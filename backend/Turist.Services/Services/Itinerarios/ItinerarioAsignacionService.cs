using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces.Itinerarios;

namespace Turist.Services.Services.Itinerarios;

/// <summary>
/// Implementación de <see cref="IItinerarioAsignacionService"/>: asignaciones N:M
/// de paradas, paquetes turísticos y turistas sobre un itinerario.
/// </summary>
public class ItinerarioAsignacionService : IItinerarioAsignacionService
{
    private readonly IItinerarioRepository _repository;
    private readonly IGuiaRepository _guiaRepository;

    /// <summary>Inicializa una nueva instancia de <see cref="ItinerarioAsignacionService"/>.</summary>
    /// <param name="repository">Repositorio de itinerarios.</param>
    /// <param name="guiaRepository">Repositorio de guías, para validar la autorización por paquete.</param>
    public ItinerarioAsignacionService(
        IItinerarioRepository repository,
        IGuiaRepository guiaRepository)
    {
        _repository = repository;
        _guiaRepository = guiaRepository;
    }

    /// <inheritdoc/>
    public async Task AsignarParadasAsync(int itinerarioId, List<AsignarParadaAItinerarioDto> paradas)
    {
        var itinerario = await _repository.GetByIdAsync(itinerarioId)
            ?? throw new EntidadNoEncontradaException($"No se encontró el itinerario con ID {itinerarioId}.");

        if (paradas.GroupBy(p => p.Orden).Any(g => g.Count() > 1))
        {
            throw new ReglaDeNegocioException("No se puede asignar el mismo número de orden a dos paradas.");
        }

        var paradasDuplicadas = paradas
            .GroupBy(p => p.ParadaID)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (paradasDuplicadas.Any())
        {
            throw new ReglaDeNegocioException($"El itinerario no puede tener la misma parada asignada 2 veces. ParadaID(s) duplicado(s): {string.Join(", ", paradasDuplicadas)}");
        }

        await _repository.LimpiarParadasAsync(itinerarioId);

        var lista = paradas.Select(p => new Itinerario_Parada
        {
            ItinerarioID = itinerarioId,
            ParadaID = p.ParadaID,
            Orden = p.Orden
        }).ToList();

        await _repository.AsignarParadasAsync(lista);
    }

    /// <inheritdoc/>
    public async Task AsignarPaquetesAsync(int itinerarioId, List<AsignarPaqueteAItinerarioDto> paquetes)
    {
        // Buscamos el itinerario para saber qué guía lo creó
        var itinerario = await _repository.GetByIdAsync(itinerarioId)
            ?? throw new EntidadNoEncontradaException($"No se encontró el itinerario con ID {itinerarioId}.");

        // Validamos que el guía esté autorizado
        foreach (var p in paquetes)
        {
            var isAuthorized = await _guiaRepository.IsAuthorizedForPackageAsync(itinerario.GuiaID, p.PaqueteID);
            if (!isAuthorized)
            {
                throw new NoAutorizadoException($"El guía con ID {itinerario.GuiaID} no está autorizado para el paquete {p.PaqueteID}.");
            }
        }

        await _repository.LimpiarPaquetesAsync(itinerarioId);

        var lista = paquetes.Select(p => new Itinerario_Paquete
        {
            ItinerarioID = itinerarioId,
            PaqueteID = p.PaqueteID
        }).ToList();

        await _repository.AsignarPaquetesAsync(lista);
    }

    /// <inheritdoc/>
    public async Task AsignarTuristasAsync(int itinerarioId, List<AsignarTuristaAItinerarioDto> turistas)
    {
        var itinerario = await _repository.GetByIdAsync(itinerarioId)
            ?? throw new EntidadNoEncontradaException($"No se encontró el itinerario con ID {itinerarioId}.");

        var turistasDuplicados = turistas
            .GroupBy(t => t.TuristaID)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (turistasDuplicados.Any())
        {
            throw new ReglaDeNegocioException($"El itinerario no puede tener al mismo turista asignado 2 veces. TuristaID(s) duplicado(s): {string.Join(", ", turistasDuplicados)}");
        }

        await _repository.LimpiarTuristasAsync(itinerarioId);

        var lista = turistas.Select(t => new Itinerario_Turista
        {
            ItinerarioID = itinerarioId,
            TuristaID = t.TuristaID,
            FechaAsignacion = t.FechaAsignacion
        }).ToList();

        await _repository.AsignarTuristasAsync(lista);
    }
}
