namespace Turist.Services.DTOs.Usuario.Guia;

/// <summary>
/// Representación de un guía turístico devuelta por la API.
/// </summary>
/// <param name="UsuarioID">Identificador único del guía.</param>
/// <param name="Nombre">Nombre completo del guía.</param>
/// <param name="UserName">Nombre de usuario usado para iniciar sesión.</param>
/// <param name="Especialidad">Especialidad o área de conocimiento del guía.</param>
public record GuiaResponseDto(
    int UsuarioID,
    string Nombre,
    string UserName,
    string Especialidad
);
