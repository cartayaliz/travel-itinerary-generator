namespace Turist.Services.DTOs.Usuario.Turista;

/// <summary>
/// Datos necesarios para registrar un turista.
/// </summary>
/// <param name="Nombre">Nombre completo del turista.</param>
/// <param name="UserName">Nombre de usuario único usado para iniciar sesión.</param>
/// <param name="Password">Contraseña en texto plano que se almacenará como hash.</param>
/// <param name="Edad">Edad del turista en años.</param>
/// <param name="GrupoID">Identificador del grupo al que pertenece; puede ser nulo.</param>
public record TuristaCreateDto(
    string Nombre,
    string UserName,
    string Password,
    int Edad,
    int? GrupoID = null
);
