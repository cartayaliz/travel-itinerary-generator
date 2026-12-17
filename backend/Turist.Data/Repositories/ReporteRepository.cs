using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Reportes;

namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio compuesto de reportes (patrón Composite): implementa
/// <see cref="IReporteRepository"/> delegando cada consulta en la clase de su
/// familia, de modo que las 8 consultas viven en 4 clases cohesivas de ~80
/// líneas en lugar de un único archivo monolítico.
/// </summary>
/// <remarks>
/// Cada familia se registra por separado en el contenedor; el agregado solo
/// las orquesta. Agregar un reporte nuevo implica tocar únicamente la clase e
/// interfaz de su familia.
/// </remarks>
public class ReporteRepository : IReporteRepository
{
    private readonly IReporteActividadRepository _actividades;
    private readonly IReporteItinerarioRepository _itinerarios;
    private readonly IReporteValoracionRepository _valoraciones;
    private readonly IReporteComparacionRepository _comparaciones;

    /// <summary>
    /// Crea el repositorio compuesto con las cuatro familias indicadas.
    /// </summary>
    /// <param name="actividades">Familia de reportes de actividades.</param>
    /// <param name="itinerarios">Familia de reportes de itinerarios.</param>
    /// <param name="valoraciones">Familia de reportes de valoraciones.</param>
    /// <param name="comparaciones">Familia de reportes comparativos.</param>
    public ReporteRepository(
        IReporteActividadRepository actividades,
        IReporteItinerarioRepository itinerarios,
        IReporteValoracionRepository valoraciones,
        IReporteComparacionRepository comparaciones)
    {
        _actividades = actividades;
        _itinerarios = itinerarios;
        _valoraciones = valoraciones;
        _comparaciones = comparaciones;
    }

    /// <summary>
    /// Crea el repositorio compuesto sobre un mismo contexto, instanciando las
    /// cuatro familias con él (conveniencia para pruebas y código de integración).
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core compartido.</param>
    public ReporteRepository(TuristDbContext context)
        : this(
            new ReporteActividadRepository(context),
            new ReporteItinerarioRepository(context),
            new ReporteValoracionRepository(context),
            new ReporteComparacionRepository(context))
    {
    }

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteActividad>> GetActividadesMasUsadasAsync() =>
        _actividades.GetActividadesMasUsadasAsync();

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteActividadAbandono>> GetTop10ActividadesAbandonoAsync() =>
        _actividades.GetTop10ActividadesAbandonoAsync();

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteItinerario>> GetAutomaticosByPaqueteIdAsync(int paqueteId) =>
        _itinerarios.GetAutomaticosByPaqueteIdAsync(paqueteId);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteItinerarioRevisor>> GetItinerariosValidadosByJefeIdAsync(int jefeId) =>
        _itinerarios.GetItinerariosValidadosByJefeIdAsync(jefeId);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteItinerarioRevisor>> GetItinerariosValidadosByJefeUserNameAsync(string userName) =>
        _itinerarios.GetItinerariosValidadosByJefeUserNameAsync(userName);

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteSatisfaccion>> GetSatisfaccionPorEsfuerzoAsync() =>
        _valoraciones.GetSatisfaccionPorEsfuerzoAsync();

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteCorrelacionEsfuerzoValoracion>> GetCorrelacionEsfuerzoValoracionAsync() =>
        _valoraciones.GetCorrelacionEsfuerzoValoracionAsync();

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteComparacionInterPaquete>> GetComparacionPaquetesAsync() =>
        _comparaciones.GetComparacionPaquetesAsync();

    /// <inheritdoc/>
    public Task<IEnumerable<ReporteComparacionModificacion>> GetComparacionModificacionesGrupoAsync() =>
        _comparaciones.GetComparacionModificacionesGrupoAsync();
}
