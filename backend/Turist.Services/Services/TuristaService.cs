using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Usuario.Turista;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="ITuristaService"/>.
/// </summary>
public class TuristaService : ITuristaService
{
    private readonly ITuristaRepository _repository;
    private readonly IGuiaRepository _guiaRepository;

    /// <summary>Inicializa una nueva instancia de <see cref="TuristaService"/>.</summary>
    public TuristaService(ITuristaRepository repository, IGuiaRepository guiaRepository)
    {
        _repository = repository;
        _guiaRepository = guiaRepository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<TuristaResponseDto>> GetAllAsync()
    {
        var usuarios = await _repository.GetAllAsync();

        // Filtramos solo a los que son Turistas.
        var turistas = usuarios.OfType<Turista>();

        return turistas.Select(t => new TuristaResponseDto(
            t.UsuarioID, t.Nombre, t.UserName, t.Edad, t.GrupoID));
    }

    /// <inheritdoc/>
    public async Task<TuristaResponseDto> GetByIdAsync(int id)
    {
        var usuario = await _repository.GetByIdAsync(id);

        // Verificamos que sea un Turista.
        if (usuario is not Turista turista)
            throw new EntidadNoEncontradaException("El usuario no es un Turista o no existe.");

        return new TuristaResponseDto(
            turista.UsuarioID, turista.Nombre, turista.UserName, turista.Edad, turista.GrupoID);
    }

    /// <inheritdoc/>
    public async Task<TuristaPerfilDto> GetPerfilAsync(int turistaId)
    {
        var usuario = await _repository.GetByIdWithGroupMembersAsync(turistaId);

        if (usuario is not Turista turista)
            throw new EntidadNoEncontradaException("El usuario no es un Turista o no existe.");

        var companeros = turista.Grupo?.Turistas
            .Where(miembro => miembro.UsuarioID != turista.UsuarioID)
            .OrderBy(miembro => miembro.Nombre)
            .Select(miembro => new TuristaGrupoMiembroDto(
                miembro.UsuarioID, miembro.Nombre, miembro.UserName))
            .ToList() ?? [];

        return new TuristaPerfilDto(
            turista.UsuarioID,
            turista.Nombre,
            turista.UserName,
            turista.Edad,
            turista.GrupoID,
            turista.Grupo?.Nombre,
            companeros);
    }

    /// <inheritdoc/>
    public async Task CreateAsync(TuristaCreateDto dto)
    {
        var userNameLimpio = (dto.UserName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(userNameLimpio))
        {
            throw new ReglaDeNegocioException("El nombre de usuario es obligatorio.");
        }

        var usuariosExistentes = await _repository.GetAllAsync();
        var usernameEnUso = usuariosExistentes.Any(u =>
            string.Equals(u.UserName?.Trim(), userNameLimpio, StringComparison.OrdinalIgnoreCase));

        if (usernameEnUso)
        {
            throw new UserNameDuplicadoException(userNameLimpio);
        }

        var turista = new Turista
        {
            Nombre = dto.Nombre.Trim(),
            UserName = userNameLimpio,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Edad = dto.Edad,
            GrupoID = dto.GrupoID
        };

        try
        {
            await _repository.AddAsync(turista);
        }
        catch (Exception ex) when (UserNameDuplicadoException.EsPorDuplicado(ex))
        {
            throw new UserNameDuplicadoException(userNameLimpio);
        }
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(int id, TuristaCreateDto dto)
    {
        var usuario = await _repository.GetByIdAsync(id);
        if (usuario is not Turista turista)
            throw new EntidadNoEncontradaException("El usuario no es un Turista o no existe.");

        turista.Nombre = dto.Nombre;
        turista.UserName = dto.UserName;
        if (!string.IsNullOrWhiteSpace(dto.Password))
            turista.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        turista.Edad = dto.Edad;
        turista.GrupoID = dto.GrupoID;

        await _repository.UpdateAsync(turista);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
        var usuario = await _repository.GetByIdAsync(id);
        if (usuario is not Turista)
            throw new EntidadNoEncontradaException("El usuario no es un Turista o no existe.");

        await _repository.DeleteAsync(usuario);
    }

    /// <inheritdoc/>
    public async Task AsignarPaquetesAsync(
        int turistaId,
        List<AsignarPaqueteATuristaDto> paquetes,
        int guiaId)
    {
        if (paquetes is null || paquetes.Count == 0)
        {
            throw new ReglaDeNegocioException("Debe enviar al menos un paquete para asignar.");
        }

        var turista = await _repository.GetByIdAsync(turistaId);
        if (turista is not Turista)
        {
            throw new EntidadNoEncontradaException($"El turista con ID {turistaId} no existe.");
        }

        var paqueteIdsSolicitados = paquetes
            .Select(p => p.PaqueteID)
            .Distinct()
            .ToList();

        var paquetesAutorizadosIds = await _guiaRepository
            .ObtenerIdsAutorizadosParaGuiaAsync(guiaId, paqueteIdsSolicitados);

        var noAutorizados = paqueteIdsSolicitados
            .Except(paquetesAutorizadosIds)
            .ToList();

        if (noAutorizados.Count > 0)
        {
            throw new NoAutorizadoException(
                $"El guía no está autorizado para asignar los paquetes: {string.Join(", ", noAutorizados)}."
            );
        }

        await _repository.LimpiarPaquetesAsync(turistaId);

        var lista = paquetes.Select(p => new Turista_Paquete
        {
            TuristaID = turistaId,
            PaqueteID = p.PaqueteID
        }).ToList();

        await _repository.AsignarPaquetesAsync(lista);
    }

    /// <inheritdoc/>
    public async Task<int> ObtenerIdPorUserNameAsync(string userName)
    {
        var turista = await _repository.GetByUserNameAsync(userName.Trim())
            ?? throw new EntidadNoEncontradaException(
                $"No existe ningún turista con el usuario '{userName}'.");

        return turista.UsuarioID;
    }
}
