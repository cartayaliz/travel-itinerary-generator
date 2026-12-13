namespace Turist.Services.Interfaces.Itinerarios;

/// <summary>
/// Fachada de gestión de itinerarios: agrupa los servicios enfocados de CRUD,
/// consultas, asignaciones, generación automática y reemplazo de paradas.
/// </summary>
/// <remarks>
/// El controlador solo depende de esta interfaz; su implementación
/// (<c>ItinerarioService</c>) actúa como dispatcher y delega cada operación
/// en el servicio especializado correspondiente (patrón Facade).
/// </remarks>
public interface IItinerarioService :
    IItinerarioCrudService,
    IItinerarioConsultaService,
    IItinerarioAsignacionService,
    IItinerarioGeneracionService,
    IItinerarioReemplazoService
{
}
