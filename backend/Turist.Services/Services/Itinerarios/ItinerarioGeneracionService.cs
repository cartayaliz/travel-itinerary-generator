using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Services.Interfaces.Itinerarios;

namespace Turist.Services.Services.Itinerarios;

/// <summary>
/// Implementación de <see cref="IItinerarioGeneracionService"/>: construye y persiste
/// itinerarios automáticos delegando la selección de paradas en la estrategia configurada.
/// </summary>
public class ItinerarioGeneracionService : IItinerarioGeneracionService
{
    private readonly IItineraryGenerationStrategy _generationStrategy;
    private readonly IItinerarioRepository _repository;

    /// <summary>Inicializa una nueva instancia de <see cref="ItinerarioGeneracionService"/>.</summary>
    /// <param name="generationStrategy">Estrategia que selecciona y ordena las paradas candidatas.</param>
    /// <param name="repository">Repositorio de itinerarios, donde se persiste el resultado.</param>
    public ItinerarioGeneracionService(
        IItineraryGenerationStrategy generationStrategy,
        IItinerarioRepository repository)
    {
        _generationStrategy = generationStrategy;
        _repository = repository;
    }

    /// <inheritdoc/>
    public async Task<Itinerario> GenerarItinerarioAutomaticoAsync(ItineraryGenerationParametersDto dto)
    {
        if (dto.CantidadTotal <= 0)
            throw new ReglaDeNegocioException("La cantidad total debe ser mayor a cero.");

        var seleccionFinal = (await _generationStrategy.GenerateAsync(dto)).ToList();

        if (!seleccionFinal.Any())
            throw new ReglaDeNegocioException("No hay actividades que cumplan con los criterios.");

        // Extraer las actividades de la selección.
        var actividades = seleccionFinal.OfType<Actividad>().ToList();

        var itinerario = new Itinerario
        {
            Nombre = $"Itinerario Automático - {DateTime.UtcNow:yyyyMMdd-HHmmssfff}",
            FechaCreacion = DateTime.UtcNow,
            GuiaID = dto.GuiaID,
            Origen = OrigenItinerario.Automatico,

            // Asignar los campos estadísticos directamente en la entidad.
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
                Orden = i + 1, // Guardar el orden de la ruta.
                Itinerario = itinerario
            });
        }

        await _repository.AddAsync(itinerario);

        return itinerario;
    }
}
