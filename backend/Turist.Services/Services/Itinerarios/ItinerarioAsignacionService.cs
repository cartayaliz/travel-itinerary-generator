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
    private readonly IItinerarioAsignacionRepository _asignaciones;
    private readonly IGuiaRepository _guiaRepository;
    private readonly IGrupoRepository _grupoRepository;
    private readonly ITuristaRepository _turistaRepository;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Inicializa una nueva instancia de <see cref="ItinerarioAsignacionService"/>.</summary>
    /// <param name="repository">Repositorio de itinerarios, para validar la existencia.</param>
    /// <param name="asignaciones">Repositorio de las relaciones N:M del itinerario (ISP).</param>
    /// <param name="guiaRepository">Repositorio de guías, para validar la autorización por paquete.</param>
    /// <param name="grupoRepository">Repositorio de grupos, para resolver el grupo de viaje.</param>
    /// <param name="turistaRepository">Repositorio de turistas, para aplicarles el grupo de viaje.</param>
    /// <param name="unitOfWork">Unidad de trabajo que agrupa las asignaciones y cambios de grupo en una transacción.</param>
    public ItinerarioAsignacionService(
        IItinerarioRepository repository,
        IItinerarioAsignacionRepository asignaciones,
        IGuiaRepository guiaRepository,
        IGrupoRepository grupoRepository,
        ITuristaRepository turistaRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _asignaciones = asignaciones;
        _guiaRepository = guiaRepository;
        _grupoRepository = grupoRepository;
        _turistaRepository = turistaRepository;
        _unitOfWork = unitOfWork;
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

        await _asignaciones.LimpiarParadasAsync(itinerarioId);

        var lista = paradas.Select(p => new Itinerario_Parada
        {
            ItinerarioID = itinerarioId,
            ParadaID = p.ParadaID,
            Orden = p.Orden
        }).ToList();

        await _asignaciones.AsignarParadasAsync(lista);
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

        await _asignaciones.LimpiarPaquetesAsync(itinerarioId);

        var lista = paquetes.Select(p => new Itinerario_Paquete
        {
            ItinerarioID = itinerarioId,
            PaqueteID = p.PaqueteID
        }).ToList();

        await _asignaciones.AsignarPaquetesAsync(lista);
    }

    /// <inheritdoc/>
    public async Task AsignarTuristasAsync(
        int itinerarioId,
        List<AsignarTuristaAItinerarioDto> turistas,
        int? grupoId = null,
        string? nombreGrupo = null)
    {
        _ = await _repository.GetByIdAsync(itinerarioId)
            ?? throw new EntidadNoEncontradaException($"No se encontró el itinerario con ID {itinerarioId}.");

        var solicitados = turistas ?? [];
        var duplicados = solicitados.GroupBy(t => t.TuristaID)
            .Where(grupo => grupo.Count() > 1).Select(grupo => grupo.Key).ToList();
        if (duplicados.Count > 0)
            throw new ReglaDeNegocioException(
                $"El itinerario no puede tener al mismo turista asignado 2 veces. TuristaID(s) duplicado(s): {string.Join(", ", duplicados)}");

        var entidades = new List<Turista>();
        foreach (var item in solicitados)
        {
            var usuario = await _turistaRepository.GetByIdAsync(item.TuristaID);
            if (usuario is not Turista turista)
                throw new EntidadNoEncontradaException($"No se encontró el turista con ID {item.TuristaID}.");
            entidades.Add(turista);
        }

        var grupoExplicito = grupoId.HasValue || !string.IsNullOrWhiteSpace(nombreGrupo);
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            // La asignación al itinerario no modifica grupos salvo instrucción explícita.
            var destino = grupoExplicito
                ? await ResolverGrupoAsync(grupoId, nombreGrupo)
                : null;

            var relacionesNuevas = new List<Itinerario_Turista>();
            foreach (var item in solicitados)
            {
                if (await _repository.IsTuristaAssignedAsync(itinerarioId, item.TuristaID))
                    continue;

                relacionesNuevas.Add(new Itinerario_Turista
                {
                    ItinerarioID = itinerarioId,
                    TuristaID = item.TuristaID,
                    FechaAsignacion = item.FechaAsignacion
                });
            }

            if (relacionesNuevas.Count > 0)
                await _asignaciones.AsignarTuristasAsync(relacionesNuevas);

            if (destino is null) return;
            foreach (var turista in entidades)
            {
                if (turista.GrupoID == destino.GrupoID) continue;
                turista.GrupoID = destino.GrupoID;
                await _turistaRepository.UpdateAsync(turista);
            }
        });
    }

    private async Task<Grupo> ResolverGrupoAsync(int? grupoId, string? nombreGrupo)
    {
        if (grupoId.HasValue)
            return await _grupoRepository.GetByIdAsync(grupoId.Value)
                ?? throw new EntidadNoEncontradaException($"No se encontró el grupo con ID {grupoId.Value}.");

        var nombre = (nombreGrupo ?? string.Empty).Trim();
        if (nombre.Length == 0)
            throw new ReglaDeNegocioException("El nombre del grupo no puede quedar vacío.");

        var existente = (await _grupoRepository.GetAllAsync()).FirstOrDefault(grupo =>
            string.Equals(grupo.Nombre.Trim(), nombre, StringComparison.OrdinalIgnoreCase));
        if (existente is not null) return existente;

        var nuevo = new Grupo { Nombre = nombre };
        await _grupoRepository.AddAsync(nuevo);
        return nuevo;
    }

    /// <inheritdoc/>
    public async Task DesasignarTuristasAsync(int itinerarioId, List<int> turistaIds)
    {
        var itinerario = await _repository.GetByIdAsync(itinerarioId)
            ?? throw new EntidadNoEncontradaException($"No se encontró el itinerario con ID {itinerarioId}.");

        if (turistaIds == null || !turistaIds.Any()) return;

        var noAsignados = new List<int>();
        foreach (var turistaId in turistaIds)
        {
            var pertenece = await _repository.IsTuristaAssignedAsync(itinerarioId, turistaId);
            if (!pertenece) noAsignados.Add(turistaId);
        }

        if (noAsignados.Any())
        {
            throw new ReglaDeNegocioException(
                $"Los siguientes turistas no están asignados a este itinerario: {string.Join(", ", noAsignados)}");
        }

        await _asignaciones.DesasignarTuristasAsync(itinerarioId, turistaIds);
    }
}
