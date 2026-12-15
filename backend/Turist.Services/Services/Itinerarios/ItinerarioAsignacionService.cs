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

    /// <summary>Inicializa una nueva instancia de <see cref="ItinerarioAsignacionService"/>.</summary>
    /// <param name="repository">Repositorio de itinerarios, para validar la existencia.</param>
    /// <param name="asignaciones">Repositorio de las relaciones N:M del itinerario (ISP).</param>
    /// <param name="guiaRepository">Repositorio de guías, para validar la autorización por paquete.</param>
    /// <param name="grupoRepository">Repositorio de grupos, para resolver el grupo de viaje.</param>
    /// <param name="turistaRepository">Repositorio de turistas, para aplicarles el grupo de viaje.</param>
    public ItinerarioAsignacionService(
        IItinerarioRepository repository,
        IItinerarioAsignacionRepository asignaciones,
        IGuiaRepository guiaRepository,
        IGrupoRepository grupoRepository,
        ITuristaRepository turistaRepository)
    {
        _repository = repository;
        _asignaciones = asignaciones;
        _guiaRepository = guiaRepository;
        _grupoRepository = grupoRepository;
        _turistaRepository = turistaRepository;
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

        // Cargamos los turistas antes de tocar nada para no dejar la
        // asignación (ni el grupo) a medias si alguno no existe.
        var turistasAAsignar = new List<Turista>();
        foreach (var t in turistas)
        {
            var usuario = await _turistaRepository.GetByIdAsync(t.TuristaID);
            if (usuario is not Turista turista)
                throw new EntidadNoEncontradaException($"No se encontró el turista con ID {t.TuristaID}.");
            turistasAAsignar.Add(turista);
        }

        // Grupo explícito (id o nombre) = intención deliberada del guía: se
        // mueve a todos los turistas asignados. Sin indicar nada, el grupo
        // automático solo rellena a los que aún no tienen grupo, para no
        // scindir familias ya existentes (regla sticky).
        var grupoExplicito = grupoId.HasValue || !string.IsNullOrWhiteSpace(nombreGrupo);

        // Solo tiene sentido resolver (y quizá crear) el grupo si hay turistas
        // y hace falta asignarlo; una lista vacía no debe dejar grupos
        // huérfanos en la base de datos.
        var hayTuristasSinGrupo = turistasAAsignar.Any(t => t.GrupoID is null);
        var grupo = turistas.Count > 0 && (grupoExplicito || hayTuristasSinGrupo)
            ? await ResolverGrupoAsync(itinerario, grupoId, nombreGrupo)
            : null;

        await _asignaciones.LimpiarTuristasAsync(itinerarioId);

        var lista = turistas.Select(t => new Itinerario_Turista
        {
            ItinerarioID = itinerarioId,
            TuristaID = t.TuristaID,
            FechaAsignacion = t.FechaAsignacion
        }).ToList();

        await _asignaciones.AsignarTuristasAsync(lista);

        if (grupo is not null)
        {
            foreach (var turista in turistasAAsignar)
            {
                // Explícito: todos pasan al grupo indicado (última asignación
                // gana). Automático: solo los que no tienen grupo aún.
                if (!grupoExplicito && turista.GrupoID is not null) continue;
                if (turista.GrupoID == grupo.GrupoID) continue;

                turista.GrupoID = grupo.GrupoID;
                await _turistaRepository.UpdateAsync(turista);
            }
        }
    }

    /// <summary>
    /// Resuelve el grupo de viaje de la asignación: el existente indicado por
    /// <paramref name="grupoId"/>, el que coincida con <paramref name="nombreGrupo"/>
    /// (creándolo si hace falta) o, en su defecto, uno automático con el nombre
    /// del itinerario para que ningún turista quede sin grupo.
    /// </summary>
    private async Task<Grupo> ResolverGrupoAsync(Itinerario itinerario, int? grupoId, string? nombreGrupo)
    {
        if (grupoId.HasValue)
        {
            return await _grupoRepository.GetByIdAsync(grupoId.Value)
                ?? throw new EntidadNoEncontradaException($"No se encontró el grupo con ID {grupoId.Value}.");
        }

        var nombre = string.IsNullOrWhiteSpace(nombreGrupo)
            ? $"{itinerario.Nombre} #{itinerario.ItinerarioID}"
            : nombreGrupo.Trim();

        // El nombre del grupo tiene índice único, así que se reutiliza el existente.
        var existente = (await _grupoRepository.GetAllAsync())
            .FirstOrDefault(g => g.Nombre == nombre);

        if (existente is not null)
        {
            return existente;
        }

        var grupo = new Grupo { Nombre = nombre };
        await _grupoRepository.AddAsync(grupo);
        return grupo;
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
