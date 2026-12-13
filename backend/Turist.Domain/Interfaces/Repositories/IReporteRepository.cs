namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Agrupador de todas las familias de consultas de reportes del sistema.
/// </summary>
/// <remarks>
/// Es un agregado de las cuatro interfaces estrechas de familia
/// (<see cref="IReporteActividadRepository"/>, <see cref="IReporteItinerarioRepository"/>,
/// <see cref="IReporteValoracionRepository"/> y <see cref="IReporteComparacionRepository"/>):
/// el servicio de reportes, que sirve las cuatro familias, depende de este
/// agregado, mientras que cualquier consumidor parcial puede inyectar solo la
/// familia que necesita (ISP).
/// </remarks>
public interface IReporteRepository :
    IReporteActividadRepository,
    IReporteItinerarioRepository,
    IReporteValoracionRepository,
    IReporteComparacionRepository
{
}
