namespace Turist.Domain.Models;

/// <summary>
/// Usuario con rol de guía turístico que crea y conduce itinerarios.
/// </summary>
public class GuiaTuristico : Usuario
{
    /// <summary>
    /// Especialidad o área de conocimiento del guía.
    /// </summary>
    public string Especialidad { get; set; } = string.Empty;

    /// <summary>
    /// Paquetes turísticos autorizados para el guía.
    /// </summary>
    public List<Guia_Paquete> GuiaPaquetes { get; set; } = new();

    /// <summary>
    /// Itinerarios creados por el guía.
    /// </summary>
    public List<Itinerario> Itinerarios { get; set; } = new();

    /// <summary>
    /// Paradas registradas por el guía.
    /// </summary>
    public List<Parada> Paradas { get; set; } = new();

    /// <summary>
    /// Solicitudes de modificación atendidas por el guía.
    /// </summary>
    public List<Modificacion> Modificaciones { get; set; } = new();
}
