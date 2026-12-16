using NSubstitute;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Usuario.Turista;
using Turist.Services.Services;
using Xunit;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

public class TuristaServiceTests
{
    private static Turista CrearTurista(
        int id = 1,
        string nombre = "Turista 1",
        int edad = 30,
        int? grupoId = null) =>
        new()
        {
            UsuarioID = id,
            Nombre = nombre,
            UserName = $"turista{id}",
            PasswordHash = "hash-antiguo",
            Edad = edad,
            GrupoID = grupoId
        };

    private static (ITuristaRepository turistas, IGuiaRepository guias, TuristaService service) CrearServicio()
    {
        var turistas = Substitute.For<ITuristaRepository>();
        var guias = Substitute.For<IGuiaRepository>();
        return (turistas, guias, new TuristaService(turistas, guias));
    }

    [Fact]
    public async Task GetAllAsync_SoloDevuelveTuristas()
    {
        // Arrange
        var (turistas, _, service) = CrearServicio();
        turistas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Usuario>>(
        [
            CrearTurista(1, "Ana", 25, 2),
            new GuiaTuristico { UsuarioID = 2, Nombre = "Guía" },
            CrearTurista(3, "Luis", 40)
        ]));

        // Act
        var resultado = (await service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, t => t.UsuarioID == 1 && t.Nombre == "Ana" && t.Edad == 25 && t.GrupoID == 2);
        Assert.Contains(resultado, t => t.UsuarioID == 3 && t.Nombre == "Luis" && t.GrupoID == null);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoEsTurista_DevuelveElDto()
    {
        // Arrange
        var (turistas, _, service) = CrearServicio();
        turistas.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(CrearTurista(1, "Ana", 25, 2)));

        // Act
        var resultado = await service.GetByIdAsync(1);

        // Assert
        Assert.Equal(1, resultado.UsuarioID);
        Assert.Equal("Ana", resultado.Nombre);
        Assert.Equal("turista1", resultado.UserName);
        Assert.Equal(25, resultado.Edad);
        Assert.Equal(2, resultado.GrupoID);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoEsTurista_LanzaExcepcion()
    {
        // Arrange
        var (turistas, _, service) = CrearServicio();
        turistas.GetByIdAsync(2).Returns(Task.FromResult<Usuario?>(
            new GuiaTuristico { UsuarioID = 2, Nombre = "Guía" }));

        // Act
        var accion = () => service.GetByIdAsync(2);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("El usuario no es un Turista o no existe.", excepcion.Message);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var (_, _, service) = CrearServicio();

        // Act
        var accion = () => service.GetByIdAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("El usuario no es un Turista o no existe.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_HasheaLaContrasenaYAgregaElTurista()
    {
        // Arrange
        var (turistas, _, service) = CrearServicio();

        // Act
        await service.CreateAsync(new TuristaCreateDto("Ana", "ana", "Secreta123", 25, 2));

        // Assert
        await turistas.Received(1).AddAsync(Arg.Is<Usuario>(u =>
            u is Turista &&
            u.Nombre == "Ana" &&
            u.UserName == "ana" &&
            u.PasswordHash != "Secreta123" &&
            BCrypt.Net.BCrypt.Verify("Secreta123", u.PasswordHash) &&
            ((Turista)u).Edad == 25 &&
            ((Turista)u).GrupoID == 2));
    }

    [Fact]
    public async Task UpdateAsync_SinContrasena_ConservaElHashExistente()
    {
        // Arrange
        var (turistas, _, service) = CrearServicio();
        var turista = CrearTurista(1, "Antiguo", 20);
        turistas.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(turista));

        // Act
        await service.UpdateAsync(1, new TuristaCreateDto("Nuevo", "nuevo", "", 35, 4));

        // Assert
        Assert.Equal("Nuevo", turista.Nombre);
        Assert.Equal("nuevo", turista.UserName);
        Assert.Equal(35, turista.Edad);
        Assert.Equal(4, turista.GrupoID);
        Assert.Equal("hash-antiguo", turista.PasswordHash);
        await turistas.Received(1).UpdateAsync(turista);
    }

    [Fact]
    public async Task UpdateAsync_ConContrasena_ReemplazaElHash()
    {
        // Arrange
        var (turistas, _, service) = CrearServicio();
        var turista = CrearTurista(1);
        turistas.GetByIdWithGroupMembersAsync(1).Returns(Task.FromResult<Usuario?>(turista));

        // Act
        await service.UpdateAsync(1, new TuristaCreateDto("Turista", "turista1", "NuevaClave", 30, null));

        // Assert
        Assert.NotEqual("hash-antiguo", turista.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("NuevaClave", turista.PasswordHash));
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoEsTurista_LanzaExcepcion()
    {
        // Arrange
        var (turistas, _, service) = CrearServicio();
        turistas.GetByIdAsync(2).Returns(Task.FromResult<Usuario?>(
            new JefeOperaciones { UsuarioID = 2, Nombre = "Jefe" }));

        // Act
        var accion = () => service.UpdateAsync(2, new TuristaCreateDto("X", "x", "y", 20, null));

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("El usuario no es un Turista o no existe.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoEsTurista_EliminaElUsuario()
    {
        // Arrange
        var (turistas, _, service) = CrearServicio();
        var turista = CrearTurista(1);
        turistas.GetByIdWithGroupMembersAsync(1).Returns(Task.FromResult<Usuario?>(turista));

        // Act
        await service.DeleteAsync(1);

        // Assert
        await turistas.Received(1).DeleteAsync(turista);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoEsTurista_LanzaExcepcion()
    {
        // Arrange
        var (turistas, _, service) = CrearServicio();
        turistas.GetByIdAsync(2).Returns(Task.FromResult<Usuario?>(
            new GuiaTuristico { UsuarioID = 2, Nombre = "Guía" }));

        // Act
        var accion = () => service.DeleteAsync(2);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("El usuario no es un Turista o no existe.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarPaquetesAsync_ConListaVacia_LanzaExcepcion()
    {
        // Arrange
        var (_, _, service) = CrearServicio();

        // Act
        var accion = () => service.AsignarPaquetesAsync(1, [], 3);

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("Debe enviar al menos un paquete para asignar.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarPaquetesAsync_ConPaqueteNoAutorizado_LanzaExcepcionSinGuardar()
    {
        // Arrange
        var (turistas, guias, service) = CrearServicio();
        turistas.GetByIdAsync(10).Returns(Task.FromResult<Usuario?>(CrearTurista(10)));
        guias.ObtenerIdsAutorizadosParaGuiaAsync(3, Arg.Any<List<int>>())
            .Returns(Task.FromResult(new List<int> { 1 }));

        // Act
        var accion = () => service.AsignarPaquetesAsync(10, [new(1), new(2)], 3);

        // Assert
        var excepcion = await Assert.ThrowsAsync<NoAutorizadoException>(accion);
        Assert.Equal(
            "El guía no está autorizado para asignar los paquetes: 2.",
            excepcion.Message);
        await turistas.DidNotReceive().LimpiarPaquetesAsync(Arg.Any<int>());
        await turistas.DidNotReceive().AsignarPaquetesAsync(Arg.Any<List<Turista_Paquete>>());
    }

    [Fact]
    public async Task AsignarPaquetesAsync_ConDatosValidos_LimpiaYAsigna()
    {
        // Arrange
        var (turistas, guias, service) = CrearServicio();
        turistas.GetByIdAsync(10).Returns(Task.FromResult<Usuario?>(CrearTurista(10)));
        guias.ObtenerIdsAutorizadosParaGuiaAsync(3, Arg.Any<List<int>>())
            .Returns(Task.FromResult(new List<int> { 1, 2 }));

        // Act
        await service.AsignarPaquetesAsync(10, [new(1), new(2)], 3);

        // Assert
        await turistas.Received(1).LimpiarPaquetesAsync(10);
        await turistas.Received(1).AsignarPaquetesAsync(Arg.Is<List<Turista_Paquete>>(lista =>
            lista.Count == 2 &&
            lista.All(t => t.TuristaID == 10) &&
            lista.Select(t => t.PaqueteID).SequenceEqual(new[] { 1, 2 })));
    }

    [Fact]
    public async Task GetPerfilAsync_ConGrupo_DevuelveElNombreDelGrupo()
    {
        // Arrange
        var (turistas, _, service) = CrearServicio();
        var turista = CrearTurista(1, "Ana", 25, 2);
        var luis = CrearTurista(2, "Luis", 28, 2);
        var maria = CrearTurista(3, "María", 31, 2);
        turista.Grupo = new Grupo
        {
            GrupoID = 2,
            Nombre = "Familia García",
            Turistas = [turista, luis, maria]
        };
        turistas.GetByIdWithGroupMembersAsync(1).Returns(Task.FromResult<Usuario?>(turista));

        // Act
        var perfil = await service.GetPerfilAsync(1);

        // Assert
        Assert.Equal(1, perfil.UsuarioID);
        Assert.Equal("Ana", perfil.Nombre);
        Assert.Equal("turista1", perfil.UserName);
        Assert.Equal(25, perfil.Edad);
        Assert.Equal(2, perfil.GrupoID);
        Assert.Equal("Familia García", perfil.GrupoNombre);
        Assert.Equal(2, perfil.CompanerosDeGrupo.Count);
        Assert.Contains(perfil.CompanerosDeGrupo, miembro => miembro.UsuarioID == 2 && miembro.Nombre == "Luis");
        Assert.Contains(perfil.CompanerosDeGrupo, miembro => miembro.UsuarioID == 3 && miembro.Nombre == "María");
    }

    [Fact]
    public async Task GetPerfilAsync_SinGrupo_DevuelveElGrupoNulo()
    {
        // Arrange
        var (turistas, _, service) = CrearServicio();
        turistas.GetByIdWithGroupMembersAsync(1).Returns(
            Task.FromResult<Usuario?>(CrearTurista(1, "Ana", 25)));

        // Act
        var perfil = await service.GetPerfilAsync(1);

        // Assert
        Assert.Null(perfil.GrupoID);
        Assert.Null(perfil.GrupoNombre);
        Assert.Empty(perfil.CompanerosDeGrupo);
    }

    [Fact]
    public async Task GetPerfilAsync_CuandoNoEsTurista_LanzaEntidadNoEncontrada()
    {
        // Arrange
        var (turistas, _, service) = CrearServicio();
        turistas.GetByIdWithGroupMembersAsync(1).Returns(Task.FromResult<Usuario?>(
            new GuiaTuristico { UsuarioID = 1, Nombre = "Guía" }));

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => service.GetPerfilAsync(1));
        Assert.Equal("El usuario no es un Turista o no existe.", excepcion.Message);
    }
}
