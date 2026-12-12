using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.DTOs.Parada;
using Turist.Services.Interfaces;
using Turist.Domain.Enums;
using Turist.Services.Mappers;
using Turist.Domain.Graph;
using Turist.Domain.Distances;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IItinerarioService"/>.
/// </summary>
public class ItinerarioService : IItinerarioService
{
    private readonly IItinerarioRepository _repository;
    private readonly IGuiaRepository _guiaRepository;
    private readonly IItineraryGenerationStrategy _generationStrategy;
    private readonly IParadaRepository _paradaRepository;
    private readonly ITransportWebService _transportWebService;
    private readonly IValidacionRepository _validacionRepository;

    /// <summary>Inicializa una nueva instancia de <see cref="ItinerarioService"/>.</summary>
    public ItinerarioService(
         IItinerarioRepository repository,
         IGuiaRepository guiaRepository, IItineraryGenerationStrategy generationStrategy,
         IParadaRepository paradaRepository, ITransportWebService transportWebService,
         IValidacionRepository validacionRepository)
    {
        _repository = repository;
        _guiaRepository = guiaRepository;
        _generationStrategy = generationStrategy;
        _paradaRepository = paradaRepository;
        _transportWebService = transportWebService;
        _validacionRepository = validacionRepository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ItinerarioResponseDto>> GetAllAsync()
    {
        var itinerarios = await _repository.GetAllAsync();
        var guias = await _guiaRepository.GetAllAsync();

        var nombresGuias = guias
            .GroupBy(g => g.UsuarioID)
            .ToDictionary(g => g.Key, g => g.First().Nombre);

        return itinerarios.Select(i => new ItinerarioResponseDto(
            i.ItinerarioID, i.Nombre, i.Origen, i.FechaCreacion, i.GuiaID,
            nombresGuias.TryGetValue(i.GuiaID, out var nombreGuia) ? nombreGuia : null,
            i.CantidadActividades, i.ProporcionVisitas, i.ProporcionExcursiones,
            i.ProporcionTalleres, i.CoberturaCategorias,
            "Pendiente",
            "",
            i.FueEditadoPorGuia

        ));
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ItinerarioResponseDto>> GetByGuiaIdAsync(int guiaId)
    {
        var itinerarios = await _repository.GetByGuiaIdAsync(guiaId);
        var guia = await _guiaRepository.GetByIdAsync(guiaId);

        return itinerarios.Select(i =>
        {
            // Buscamos la última validación del itinerario
            var ultimaValidacion = i.Validaciones?
                .OrderByDescending(v => v.FechaValidacion)
                .FirstOrDefault();

            //  Resolvemos el estado
            var estadoResuelto = ultimaValidacion != null
                ? ultimaValidacion.Estado.ToString()
                : "Pendiente";

            return new ItinerarioResponseDto(
                i.ItinerarioID,
                i.Nombre,
                i.Origen,
                i.FechaCreacion,
                i.GuiaID,
                guia?.Nombre,
                i.CantidadActividades,
                i.ProporcionVisitas,
                i.ProporcionExcursiones,
                i.ProporcionTalleres,
                i.CoberturaCategorias,
                estadoResuelto,
                ultimaValidacion?.Observaciones ?? "",
                i.FueEditadoPorGuia
            );
        });
    }

    /// <inheritdoc/>
    public async Task<ItinerarioResponseDto> GetByIdAsync(int id)
    {

        var itinerario = await _repository.GetByIdWithValidacionesAsync(id);
        if (itinerario == null) throw new Exception("Itinerario no encontrado.");

        var guia = await _guiaRepository.GetByIdAsync(itinerario.GuiaID);


        var ultimaValidacion = itinerario.Validaciones?
            .OrderByDescending(v => v.FechaValidacion)
            .FirstOrDefault();

        return new ItinerarioResponseDto(
            itinerario.ItinerarioID, itinerario.Nombre, itinerario.Origen,
            itinerario.FechaCreacion, itinerario.GuiaID, guia?.Nombre,
            itinerario.CantidadActividades, itinerario.ProporcionVisitas,
            itinerario.ProporcionExcursiones, itinerario.ProporcionTalleres,
            itinerario.CoberturaCategorias,
            ultimaValidacion?.Estado.ToString() ?? "Pendiente", // Estado
            ultimaValidacion?.Observaciones ?? "",              // Observaciones
            itinerario.FueEditadoPorGuia
        );
    }

    /// <inheritdoc/>
    public async Task CreateAsync(ItinerarioCreateDto dto)
    {
        var itinerario = new Itinerario
        {
            Nombre = dto.Nombre,
            Origen = dto.Origen,
            GuiaID = dto.GuiaID,
            FechaCreacion = DateTime.UtcNow,
            CantidadActividades = dto.CantidadActividades,
            ProporcionVisitas = dto.ProporcionVisitas,
            ProporcionExcursiones = dto.ProporcionExcursiones,
            ProporcionTalleres = dto.ProporcionTalleres,
            CoberturaCategorias = dto.CoberturaCategorias
        };

        await _repository.AddAsync(itinerario);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(int id, ItinerarioCreateDto dto)
    {
        var itinerario = await _repository.GetByIdAsync(id);
        if (itinerario == null) throw new Exception("Itinerario no encontrado.");

        itinerario.Nombre = dto.Nombre;
        itinerario.Origen = dto.Origen;
        itinerario.GuiaID = dto.GuiaID;
        itinerario.CantidadActividades = dto.CantidadActividades;
        itinerario.ProporcionVisitas = dto.ProporcionVisitas;
        itinerario.ProporcionExcursiones = dto.ProporcionExcursiones;
        itinerario.ProporcionTalleres = dto.ProporcionTalleres;
        itinerario.CoberturaCategorias = dto.CoberturaCategorias;

        // Actualizamos fecha
        itinerario.FechaCreacion = DateTime.UtcNow;

        itinerario.FueEditadoPorGuia = true;

        // Borramos las validaciones anteriores para que vuelva a estar Pendiente
        await _validacionRepository.EliminarValidacionesPorItinerarioIdAsync(id);

        await _repository.UpdateAsync(itinerario);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
        var itinerario = await _repository.GetByIdAsync(id);
        if (itinerario == null) throw new Exception("Itinerario no encontrado.");

        await _repository.DeleteAsync(itinerario);
    }

    // ==========================================
    // ASIGNACIONES N:M
    // ==========================================

    /// <inheritdoc/>
    public async Task AsignarParadasAsync(int itinerarioId, List<AsignarParadaAItinerarioDto> paradas)
    {
        var itinerario = await _repository.GetByIdAsync(itinerarioId);
        if (itinerario == null)
        {
            throw new KeyNotFoundException($"No se encontró el itinerario con ID {itinerarioId}.");
        }

        if (paradas.GroupBy(p => p.Orden).Any(g => g.Count() > 1))
        {
            throw new InvalidOperationException("No se puede asignar el mismo número de orden a dos paradas.");
        }

        var paradasDuplicadas = paradas
            .GroupBy(p => p.ParadaID)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (paradasDuplicadas.Any())
        {
            throw new InvalidOperationException($"El itinerario no puede tener la misma parada asignada 2 veces. ParadaID(s) duplicado(s): {string.Join(", ", paradasDuplicadas)}");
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
        //Buscamos el itinerario para saber qué guía lo creó
        var itinerario = await _repository.GetByIdAsync(itinerarioId);
        if (itinerario == null) throw new Exception("Itinerario no encontrado.");

        //  Validamos que el guía esté autorizado
        foreach (var p in paquetes)
        {
            var isAuthorized = await _guiaRepository.IsAuthorizedForPackageAsync(itinerario.GuiaID, p.PaqueteID);
            if (!isAuthorized)
            {
                throw new Exception($"El guía con ID {itinerario.GuiaID} no está autorizado para el paquete {p.PaqueteID}.");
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
        var itinerario = await _repository.GetByIdAsync(itinerarioId);
        if (itinerario == null)
        {
            throw new KeyNotFoundException($"No se encontró el itinerario con ID {itinerarioId}.");
        }

        var turistasDuplicados = turistas
            .GroupBy(t => t.TuristaID)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (turistasDuplicados.Any())
        {
            throw new InvalidOperationException($"El itinerario no puede tener al mismo turista asignado 2 veces. TuristaID(s) duplicado(s): {string.Join(", ", turistasDuplicados)}");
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

    /// <inheritdoc/>
    public async Task<Itinerario> GenerarItinerarioAutomaticoAsync(ItineraryGenerationParametersDto dto)
    {
        if (dto.CantidadTotal <= 0)
            throw new ArgumentException("La cantidad total debe ser mayor a cero.");

        var seleccionFinal = (await _generationStrategy.GenerateAsync(dto)).ToList();

        if (!seleccionFinal.Any())
            throw new InvalidOperationException("No hay actividades que cumplan con los criterios.");

        //Extraer las actividades de la selección.
        var actividades = seleccionFinal.OfType<Actividad>().ToList();

        var itinerario = new Itinerario
        {
            Nombre = $"Itinerario Automático - {DateTime.UtcNow:yyyyMMdd-HHmmssfff}",
            FechaCreacion = DateTime.UtcNow,
            GuiaID = dto.GuiaID,
            Origen = OrigenItinerario.Automatico,

            //Asignar los campos estadísticos directamente en la entidad.
            CantidadActividades = actividades.Count,
            ProporcionVisitas = actividades.Count(a => a.Tipo == TipoActividad.Visita),
            ProporcionExcursiones = actividades.Count(a => a.Tipo == TipoActividad.Excursion),
            ProporcionTalleres = actividades.Count(a => a.Tipo == TipoActividad.Taller),
            CoberturaCategorias = actividades.Select(a => a.CategoriaID).Distinct().Count()
        };

        // Asignar las paradas con su orden correspondiente.
        for (int i = 0; i < seleccionFinal.Count; i++)
        {
            itinerario.ItinerarioParadas.Add(new Itinerario_Parada
            {
                ParadaID = seleccionFinal[i].ParadaID,
                Orden = i + 1, //Guardar el orden de la ruta.
                Itinerario = itinerario
            });
        }

        await _repository.AddAsync(itinerario);

        return itinerario;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<MiItinerarioDto>> GetByTuristaIdAsync(int turistaId)
    {
        var itinerarios = await _repository.GetByTuristaIdWithParadasOrderedAsync(turistaId);
        return itinerarios.Select(ItinerarioMapper.ToMiItinerarioDto);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ParadaResponseDto>> GetParadasAsync(int itinerarioId)
    {
        var itinerario = await _repository.GetByIdWithParadasAsync(itinerarioId);
        if (itinerario == null)
            throw new KeyNotFoundException($"Itinerario con ID {itinerarioId} no encontrado");

        return itinerario.ItinerarioParadas
            .OrderBy(ip => ip.Orden)
            .Select(ip => ParadaMapper.ToDto(ip.Parada));
    }
    /// <summary>
    /// Reemplaza una parada cancelada dentro de un itinerario existente buscando alternativas en el grafo,
    /// conservando el orden de la ruta y recalculando las estadísticas del itinerario.
    /// </summary>
    /// <param name="dto">Datos de la cancelación, incluyendo el itinerario, la parada cancelada y los límites de búsqueda.</param>
    /// <returns>El itinerario actualizado y persistido con la parada de reemplazo.</returns>
    /// <exception cref="KeyNotFoundException">Se lanza cuando no existe el itinerario indicado.</exception>
    /// <exception cref="InvalidOperationException">Se lanza si la parada no pertenece al itinerario o no se encuentra una alternativa válida.</exception>
    public async Task<CancelarParadaRespuestaDto> ReemplazarParadaCanceladaAsync(CancelarParadaItinerarioDto dto)
    {
        var itinerario = await _repository.GetByIdWithParadasAsync(dto.ItinerarioId)
            ?? throw new KeyNotFoundException($"No se encontró el itinerario {dto.ItinerarioId}.");

        var paradasOrdenadas = itinerario.ItinerarioParadas
            .OrderBy(p => p.Orden)
            .ToList();

        int indice = paradasOrdenadas.FindIndex(p => p.ParadaID == dto.ParadaCanceladaId);
        if (indice < 0)
            throw new InvalidOperationException("La parada indicada no pertenece al itinerario.");

        await _transportWebService.LoadAsync();

        var idsEnItinerario = paradasOrdenadas.Select(p => p.ParadaID).ToHashSet();

        int originId = indice > 0
            ? paradasOrdenadas[indice - 1].ParadaID
            : (indice + 1 < paradasOrdenadas.Count ? paradasOrdenadas[indice + 1].ParadaID : dto.ParadaCanceladaId);

        int destinationId = indice + 1 < paradasOrdenadas.Count
            ? paradasOrdenadas[indice + 1].ParadaID
            : originId;

        int? nuevaParadaId = null;

        if (originId != dto.ParadaCanceladaId || destinationId != dto.ParadaCanceladaId)
        {
            var alternativas = _transportWebService.ProposeAlternatives(
                maxStopsCnt: dto.MaxAlternativas,
                originId: originId,
                destinationId: destinationId,
                maxWeight: new Weight(dto.MaxDistanciaKm),
                filterStop: candidata =>
                    candidata.ParadaID != dto.ParadaCanceladaId &&
                    !idsEnItinerario.Contains(candidata.ParadaID));

            nuevaParadaId = alternativas.LastOrDefault();
        }

        if (!nuevaParadaId.HasValue || nuevaParadaId.Value == 0)
        {
            var todasParadas = await _paradaRepository.GetAllAsync();
            var referencia = _transportWebService.TryGetParada(originId, out var pOrig)
                ? pOrig
                : paradasOrdenadas[indice].Parada;

            var candidataCercana = todasParadas
                .Where(p => p.ParadaID != dto.ParadaCanceladaId && !idsEnItinerario.Contains(p.ParadaID))
                .OrderBy(p => GeodesicCalculator.HaversineKm(
                    referencia.Latitud, referencia.Longitud,
                    p.Latitud, p.Longitud))
                .FirstOrDefault();

            if (candidataCercana == null)
                throw new InvalidOperationException("No se encontró ninguna parada alternativa disponible para reemplazar la cancelada.");

            nuevaParadaId = candidataCercana.ParadaID;
        }

        var itemAfectado = itinerario.ItinerarioParadas.First(p => p.ParadaID == dto.ParadaCanceladaId);
        var itemNuevo = new Itinerario_Parada
        {
            ItinerarioID = itinerario.ItinerarioID,
            ParadaID = nuevaParadaId.Value,
            Orden = itemAfectado.Orden
        };

        await RecalcularMetricasItinerarioAsync(itinerario, itemAfectado.ParadaID, itemNuevo.ParadaID);

        await _repository.ReemplazarParadaAsync(itinerario, itemAfectado, itemNuevo);

        var guia = await _guiaRepository.GetByIdAsync(itinerario.GuiaID);

        return new CancelarParadaRespuestaDto(
            ParadaCanceladaId: dto.ParadaCanceladaId,
            NuevaParadaId: itemNuevo.ParadaID,
            Itinerario: ItinerarioMapper.ToResponseDto(itinerario, guia?.Nombre));
    }

    /// <summary>
    /// Recalcula los contadores de actividades, proporciones por tipo y cobertura de categorías
    /// a partir de las paradas actuales del itinerario.
    /// </summary>
    /// <param name="itinerario">Itinerario cuyas métricas estadísticas deben actualizarse.</param>
    /// <param name="paradaCanceladaId">Parada que se retira del itinerario.</param>
    /// <param name="nuevaParadaId">Parada que reemplaza a la cancelada.</param>
    private async Task RecalcularMetricasItinerarioAsync(Itinerario itinerario, int paradaCanceladaId,
        int nuevaParadaId)
    {
        var paradasActuales = new List<Parada>();

        foreach (var ip in itinerario.ItinerarioParadas.OrderBy(x => x.Orden))
        {
            int paradaIdEfectiva = ip.ParadaID == paradaCanceladaId ? nuevaParadaId : ip.ParadaID;

            if (_transportWebService.TryGetParada(paradaIdEfectiva, out var parada))
            {
                paradasActuales.Add(parada);
            }
            else
            {
                var desdeRepo = await _paradaRepository.GetByIdAsync(paradaIdEfectiva);
                if (desdeRepo != null) paradasActuales.Add(desdeRepo);
            }
        }

        var actividades = paradasActuales.OfType<Actividad>().ToList();
        itinerario.CantidadActividades = actividades.Count;
        itinerario.ProporcionVisitas = actividades.Count(a => a.Tipo == TipoActividad.Visita);
        itinerario.ProporcionExcursiones = actividades.Count(a => a.Tipo == TipoActividad.Excursion);
        itinerario.ProporcionTalleres = actividades.Count(a => a.Tipo == TipoActividad.Taller);
        itinerario.CoberturaCategorias = actividades.Select(a => a.CategoriaID).Distinct().Count();
    }
}
