using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Usuario.Jefe;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Services.Security;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IJefeService"/>.
/// </summary>
public class JefeService : IJefeService
{
    private readonly IUsuarioRepository _repository;

    /// <summary>Inicializa una nueva instancia de <see cref="JefeService"/>.</summary>
    public JefeService(IUsuarioRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<JefeResponseDto>> GetAllAsync()
    {
        var usuarios = await _repository.GetAllAsync();
        var jefes = usuarios.OfType<JefeOperaciones>();
        return jefes.Select(j => new JefeResponseDto(j.UsuarioID, j.Nombre, j.UserName));
    }

    /// <inheritdoc/>
    public async Task<JefeResponseDto> GetByIdAsync(int id)
    {
        var usuario = await _repository.GetByIdAsync(id);
        if (usuario is not JefeOperaciones jefe) throw new EntidadNoEncontradaException("Jefe no encontrado.");
        return new JefeResponseDto(jefe.UsuarioID, jefe.Nombre, jefe.UserName);
    }

    /// <inheritdoc/>
    public async Task CreateAsync(JefeCreateDto dto)
    {
        var jefe = new JefeOperaciones
        {
            Nombre = dto.Nombre,
            UserName = dto.UserName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };
        await _repository.AddAsync(jefe);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(int id, JefeCreateDto dto)
    {
        var usuario = await _repository.GetByIdAsync(id);
        if (usuario is not JefeOperaciones jefe) throw new EntidadNoEncontradaException("Jefe no encontrado.");
        jefe.Nombre = dto.Nombre;
        jefe.UserName = dto.UserName;
        if (!string.IsNullOrWhiteSpace(dto.Password))
            jefe.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        await _repository.UpdateAsync(jefe);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
        var usuario = await _repository.GetByIdAsync(id);
        if (usuario is not JefeOperaciones) throw new EntidadNoEncontradaException("Jefe no encontrado.");
        await _repository.DeleteAsync(usuario);
    }
}
