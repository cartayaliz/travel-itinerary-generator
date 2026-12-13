namespace Turist.Services.DTOs.Usuario.Guia;

/// <summary>
/// Datos necesarios para registrar un guía turístico.
/// </summary>
/// <param name="Nombre">Nombre completo del guía.</param>
/// <param name="UserName">Nombre de usuario único usado para iniciar sesión.</param>
/// <param name="Password">Contraseña en texto plano que se almacenará como hash.</param>
/// <param name="Especialidad">Especialidad o área de conocimiento del guía.</param>
public record GuiaCreateDto(
    string Nombre,
    string UserName,
    string Password,
    string Especialidad
);
