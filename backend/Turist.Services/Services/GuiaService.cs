using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Usuario.Guia;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Services.Security;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IGuiaService"/>.
/// </summary>
public class GuiaService : IGuiaService
{
    private readonly IGuiaRepository _repository;

    /// <summary>Inicializa una nueva instancia de <see cref="GuiaService"/>.</summary>
    public GuiaService(IGuiaRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<GuiaResponseDto>> GetAllAsync()
    {
        var usuarios = await _repository.GetAllAsync();

        // Filtramos solo a los Guías
        var guias = usuarios.OfType<GuiaTuristico>();

        return guias.Select(g => new GuiaResponseDto(g.UsuarioID, g.Nombre, g.UserName, g.Especialidad));
    }

    /// <inheritdoc/>
    public async Task<GuiaResponseDto> GetByIdAsync(int id)
    {
        var usuario = await _repository.GetByIdAsync(id);
        if (usuario is not GuiaTuristico guia)
            throw new EntidadNoEncontradaException("El usuario no es un Guía o no existe.");

        return new GuiaResponseDto(guia.UsuarioID, guia.Nombre, guia.UserName, guia.Especialidad);
    }

    /// <inheritdoc/>
    public async Task CreateAsync(GuiaCreateDto dto)
    {
        var guia = new GuiaTuristico
        {
            Nombre = dto.Nombre,
            UserName = dto.UserName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Especialidad = dto.Especialidad
        };
        await _repository.AddAsync(guia);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(int id, GuiaCreateDto dto)
    {
        var usuario = await _repository.GetByIdAsync(id);
        if (usuario is not GuiaTuristico guia)
            throw new EntidadNoEncontradaException("El usuario no es un Guía o no existe.");
        
        guia.UserName = dto.UserName;
        guia.Nombre = dto.Nombre;
        if (!string.IsNullOrWhiteSpace(dto.Password))
            guia.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        guia.Especialidad = dto.Especialidad;

        await _repository.UpdateAsync(guia);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
        var usuario = await _repository.GetByIdAsync(id);
        if (usuario is not GuiaTuristico)
            throw new EntidadNoEncontradaException("El usuario no es un Guía o no existe.");

        await _repository.DeleteAsync(usuario);
    }

    /// <inheritdoc/>
    public async Task AsignarPaquetesAutorizadosAsync(int guiaId, List<AsignarPaqueteAGuiaDto> paquetes)
    {
        await _repository.LimpiarPaquetesAutorizadosAsync(guiaId);

        var lista = paquetes.Select(p => new Guia_Paquete
        {
            GuiaID = guiaId,
            PaqueteID = p.PaqueteID
        }).ToList();

        await _repository.AsignarPaquetesAutorizadosAsync(lista);
    }
}
