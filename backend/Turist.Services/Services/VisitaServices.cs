using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Visita;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IVisitaService"/> sobre
/// <see cref="CrudServiceBase{TEntity, TCreateDto, TResponseDto}"/>.
/// </summary>
public class VisitaService
    : CrudServiceBase<Visita, VisitaCreateDto, VisitaResponseDto>, IVisitaService
{
    private readonly IVisitaRepository _repository;
    private readonly IItinerarioRepository _itinerarioRepository;
    private readonly ITuristaRepository _turistaRepository;

    /// <summary>Inicializa una nueva instancia de <see cref="VisitaService"/>.</summary>
    /// <param name="repository">Repositorio de visitas.</param>
    /// <param name="itinerarioRepository">Repositorio de itinerarios, para validar la asignación.</param>
    /// <param name="turistaRepository">Repositorio de turistas, para resolver el nombre de usuario.</param>
    public VisitaService(IVisitaRepository repository, IItinerarioRepository itinerarioRepository, ITuristaRepository turistaRepository)
        : base(repository)
    {
        _repository = repository;
        _itinerarioRepository = itinerarioRepository;
        _turistaRepository = turistaRepository;
    }

    /// <inheritdoc/>
    protected override VisitaResponseDto MapearARespuesta(Visita visita) =>
        new(visita.VisitaID, visita.Fecha, visita.Estado,
            visita.ItinerarioID, visita.Turista.UserName, visita.ParadaID);

    /// <inheritdoc/>
    protected override Visita CrearEntidad(VisitaCreateDto dto) =>
        new()
        {
            Fecha = dto.Fecha,
            Estado = dto.Estado,
            ItinerarioID = dto.ItinerarioID,
            TuristaID = dto.TuristaID,
            ParadaID = dto.ParadaID
        };

    /// <inheritdoc/>
    protected override void AplicarActualizacion(Visita visita, VisitaCreateDto dto)
    {
        visita.Fecha = dto.Fecha;
        visita.Estado = dto.Estado;
        visita.ItinerarioID = dto.ItinerarioID;
        visita.TuristaID = dto.TuristaID;
        visita.ParadaID = dto.ParadaID;
    }

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado => "Visita no encontrada.";

    /// <inheritdoc/>

    public async Task RegistrarVisitaAsync(RegistrarVisitaDto dto, int? guiaId = null)
    {
        var itinerario = await _itinerarioRepository.GetByIdAsync(dto.ItinerarioID);

        if (itinerario == null)
            throw new EntidadNoEncontradaException("Itinerario no encontrado.");

        //si registra un guía el itinerario tiene que ser suyo
        if (guiaId.HasValue && itinerario.GuiaID != guiaId.Value)
            throw new NoAutorizadoException("No puedes registrar visitas en itinerarios de otro guía.");

        var turista = await _turistaRepository.GetByUserNameAsync(dto.UserName);
        if (turista == null)
            throw new EntidadNoEncontradaException($"No se encontró el turista con nombre de usuario '{dto.UserName}'.");

        var turistaId = turista.UsuarioID;

        var turistaAsignado = await _itinerarioRepository
            .IsTuristaAssignedAsync(dto.ItinerarioID, turistaId);

        if (!turistaAsignado)
            throw new ReglaDeNegocioException("El turista no está asignado a este itinerario.");

        var yaVisitado = await _repository.ExisteVisitaAsync(
            dto.ItinerarioID,
            turistaId,
            dto.ParadaID
        );

        if (yaVisitado)
            throw new ReglaDeNegocioException("El turista ya ha registrado una visita para esta parada en este itinerario.");

        var visita = new Visita
        {
            Fecha = DateTime.UtcNow,
            Estado = dto.Estado,
            ItinerarioID = dto.ItinerarioID,
            TuristaID = turistaId,
            ParadaID = dto.ParadaID
        };

        await _repository.AddAsync(visita);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<VisitaResponseDto>> GetByTuristaIdAsync(int turistaId)
    {
        var visitas = await _repository.GetByTuristaIdAsync(turistaId);
        return visitas.Select(MapearARespuesta);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<VisitaResponseDto>> GetByGuiaIdAsync(int guiaId)
    {
        var visitas = await _repository.GetByGuiaIdAsync(guiaId);
        return visitas.Select(MapearARespuesta);
    }
}
