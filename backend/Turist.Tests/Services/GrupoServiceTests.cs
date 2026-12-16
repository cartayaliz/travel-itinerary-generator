using NSubstitute;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Grupo;
using Turist.Services.Services;
using Xunit;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

public class GrupoServiceTests
{
    private static Grupo CrearGrupo(int id = 1, string nombre = "Familia García") =>
        new() { GrupoID = id, Nombre = nombre };

    private static Turista CrearTurista(int id, int? grupoId) =>
        new() { UsuarioID = id, Nombre = $"Turista {id}", UserName = $"turista{id}", GrupoID = grupoId };

    private static (IGrupoRepository Grupos, ITuristaRepository Turistas, GrupoService Service) CrearServicio()
    {
        var grupos = Substitute.For<IGrupoRepository>();
        var turistas = Substitute.For<ITuristaRepository>();
        var unidad = Substitute.For<IUnitOfWork>();
        unidad.ExecuteInTransactionAsync(Arg.Any<Func<Task>>())
            .Returns(call => ((Func<Task>)call[0])());
        return (grupos, turistas, new GrupoService(grupos, turistas, unidad));
    }

    /// <summary>Deja el repositorio de turistas devolviendo la lista indicada.</summary>
    private static void DevolverTuristas(ITuristaRepository turistas, params Turista[] lista) =>
        turistas.GetAllAsync().Returns(
            Task.FromResult<IEnumerable<Usuario>>(lista));

    [Fact]
    public async Task GetAllAsync_ConGrupos_DevuelveTodosLosDtos()
    {
        // Arrange
        var s = CrearServicio();
        s.Grupos.GetAllAsync().Returns(Task.FromResult<IEnumerable<Grupo>>(
        [
            CrearGrupo(1, "Familia García"),
            CrearGrupo(2, "Amigos")
        ]));

        // Act
        var resultado = (await s.Service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, g => g.GrupoID == 1 && g.Nombre == "Familia García");
        Assert.Contains(resultado, g => g.GrupoID == 2 && g.Nombre == "Amigos");
    }

    [Fact]
    public async Task GetAllAsync_SinGrupos_DevuelveColeccionVacia()
    {
        // Arrange
        var s = CrearServicio();
        s.Grupos.GetAllAsync().Returns(Task.FromResult<IEnumerable<Grupo>>([]));

        // Act
        var resultado = await s.Service.GetAllAsync();

        // Assert
        Assert.Empty(resultado);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDto()
    {
        // Arrange
        var s = CrearServicio();
        s.Grupos.GetByIdAsync(7).Returns(Task.FromResult<Grupo?>(CrearGrupo(7, "Compañeros")));

        // Act
        var resultado = await s.Service.GetByIdAsync(7);

        // Assert
        Assert.Equal(7, resultado.GrupoID);
        Assert.Equal("Compañeros", resultado.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.GetByIdAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Grupo no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaElGrupo()
    {
        // Arrange
        var s = CrearServicio();
        s.Grupos.GetAllAsync().Returns(Task.FromResult<IEnumerable<Grupo>>([]));

        // Act
        await s.Service.CreateAsync(new GrupoCreateDto("Familia Pérez"));

        // Assert
        await s.Grupos.Received(1).AddAsync(Arg.Is<Grupo>(g => g.Nombre == "Familia Pérez"));
    }

    [Fact]
    public async Task CreateAsync_ConNombreDuplicado_LanzaReglaDeNegocio()
    {
        // Arrange
        var s = CrearServicio();
        s.Grupos.GetAllAsync().Returns(Task.FromResult<IEnumerable<Grupo>>(
            [CrearGrupo(1, "Familia García")]));

        // Act
        var accion = () => s.Service.CreateAsync(new GrupoCreateDto("familia garcía"));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("Ya existe un grupo llamado \"familia garcía\".", excepcion.Message);
        await s.Grupos.DidNotReceive().AddAsync(Arg.Any<Grupo>());
    }

    [Fact]
    public async Task CreateAsync_ConNombreVacio_LanzaReglaDeNegocio()
    {
        // Arrange
        var s = CrearServicio();
        s.Grupos.GetAllAsync().Returns(Task.FromResult<IEnumerable<Grupo>>([]));

        // Act
        var accion = () => s.Service.CreateAsync(new GrupoCreateDto("   "));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("El nombre del grupo no puede quedar vacío.", excepcion.Message);
        await s.Grupos.DidNotReceive().AddAsync(Arg.Any<Grupo>());
    }

    [Fact]
    public async Task UpdateAsync_ANombreDeOtroGrupo_LanzaReglaDeNegocio()
    {
        // Arrange
        var s = CrearServicio();
        s.Grupos.GetAllAsync().Returns(Task.FromResult<IEnumerable<Grupo>>(
        [
            CrearGrupo(1, "Familia García"),
            CrearGrupo(2, "Amigos")
        ]));
        var grupo = CrearGrupo(2, "Amigos");
        s.Grupos.GetByIdAsync(2).Returns(Task.FromResult<Grupo?>(grupo));

        // Act
        var accion = () => s.Service.UpdateAsync(2, new GrupoCreateDto("Familia García"));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        Assert.Equal("Ya existe un grupo llamado \"Familia García\".", excepcion.Message);
        Assert.Equal("Amigos", grupo.Nombre);
        await s.Grupos.DidNotReceive().UpdateAsync(Arg.Any<Grupo>());
    }

    [Fact]
    public async Task UpdateAsync_SinCambiarElNombre_NoSeLoMismoDuplicado()
    {
        // Arrange: renombrar un grupo a su propio nombre no debe fallar.
        var s = CrearServicio();
        s.Grupos.GetAllAsync().Returns(Task.FromResult<IEnumerable<Grupo>>(
            [CrearGrupo(2, "Amigos")]));
        var grupo = CrearGrupo(2, "Amigos");
        s.Grupos.GetByIdAsync(2).Returns(Task.FromResult<Grupo?>(grupo));

        // Act
        await s.Service.UpdateAsync(2, new GrupoCreateDto("Amigos"));

        // Assert
        await s.Grupos.Received(1).UpdateAsync(grupo);
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaElNombre()
    {
        // Arrange
        var s = CrearServicio();
        var grupo = CrearGrupo(1, "Antiguo");
        s.Grupos.GetByIdAsync(1).Returns(Task.FromResult<Grupo?>(grupo));
        s.Grupos.GetAllAsync().Returns(Task.FromResult<IEnumerable<Grupo>>([grupo]));

        // Act
        await s.Service.UpdateAsync(1, new GrupoCreateDto("Nuevo"));

        // Assert
        Assert.Equal("Nuevo", grupo.Nombre);
        await s.Grupos.Received(1).UpdateAsync(grupo);
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.UpdateAsync(99, new GrupoCreateDto("Nuevo"));

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Grupo no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoTieneMiembros_EliminaElGrupo()
    {
        // Arrange
        var s = CrearServicio();
        var grupo = CrearGrupo(1);
        s.Grupos.GetByIdAsync(1).Returns(Task.FromResult<Grupo?>(grupo));
        DevolverTuristas(s.Turistas);

        // Act
        await s.Service.DeleteAsync(1);

        // Assert
        await s.Grupos.Received(1).DeleteAsync(grupo);
    }

    [Fact]
    public async Task DeleteAsync_CuandoTieneMiembros_LiberaYElimina()
    {
        // Arrange
        var s = CrearServicio();
        var grupo = CrearGrupo(1);
        s.Grupos.GetByIdAsync(1).Returns(Task.FromResult<Grupo?>(grupo));
        DevolverTuristas(s.Turistas, CrearTurista(4, 1), CrearTurista(5, 1), CrearTurista(6, 2));

        // Act
        await s.Service.DeleteAsync(1);

        // Assert: los miembros quedan sin grupo y el grupo se borra.
        await s.Turistas.Received(1).UpdateAsync(
            Arg.Is<Usuario>(u => u is Turista && ((Turista)u).UsuarioID == 4
                && ((Turista)u).GrupoID == null));
        await s.Turistas.Received(1).UpdateAsync(
            Arg.Is<Usuario>(u => u is Turista && ((Turista)u).UsuarioID == 5
                && ((Turista)u).GrupoID == null));
        await s.Turistas.DidNotReceive().UpdateAsync(
            Arg.Is<Usuario>(u => u is Turista && ((Turista)u).UsuarioID == 6));
        await s.Grupos.Received(1).DeleteAsync(grupo);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.DeleteAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Grupo no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task ReemplazarMiembrosAsync_ConMiembrosValidos_MueveYLibera()
    {
        // Arrange
        var s = CrearServicio();
        s.Grupos.GetByIdAsync(1).Returns(Task.FromResult<Grupo?>(CrearGrupo(1)));

        // 4: ya está y sigue → sin cambios; 5: sale del grupo → sin grupo;
        // 6: llega de otro grupo → entra; 7: no pertenecía → sin cambios.
        DevolverTuristas(s.Turistas,
            CrearTurista(4, 1), CrearTurista(5, 1), CrearTurista(6, 2), CrearTurista(7, null));
        s.Turistas.GetByIdAsync(4).Returns(Task.FromResult<Usuario?>(CrearTurista(4, 1)));
        s.Turistas.GetByIdAsync(6).Returns(Task.FromResult<Usuario?>(CrearTurista(6, 2)));

        // Act
        await s.Service.ReemplazarMiembrosAsync(1, [4, 6]);

        // Assert
        await s.Turistas.Received(1).UpdateAsync(
            Arg.Is<Usuario>(u => u is Turista && ((Turista)u).UsuarioID == 5
                && ((Turista)u).GrupoID == null));
        await s.Turistas.Received(1).UpdateAsync(
            Arg.Is<Usuario>(u => u is Turista && ((Turista)u).UsuarioID == 6
                && ((Turista)u).GrupoID == 1));
        await s.Turistas.DidNotReceive().UpdateAsync(
            Arg.Is<Usuario>(u => u is Turista && ((Turista)u).UsuarioID == 4));
        await s.Turistas.DidNotReceive().UpdateAsync(
            Arg.Is<Usuario>(u => u is Turista && ((Turista)u).UsuarioID == 7));
        await s.Unidad.Received(1).ExecuteInTransactionAsync(Arg.Any<Func<Task>>());
    }

    [Fact]
    public async Task ReemplazarMiembrosAsync_ConListaVacia_DejaElGrupoVacio()
    {
        // Arrange
        var s = CrearServicio();
        s.Grupos.GetByIdAsync(1).Returns(Task.FromResult<Grupo?>(CrearGrupo(1)));
        DevolverTuristas(s.Turistas, CrearTurista(4, 1));

        // Act
        await s.Service.ReemplazarMiembrosAsync(1, []);

        // Assert
        await s.Turistas.Received(1).UpdateAsync(
            Arg.Is<Usuario>(u => u is Turista && ((Turista)u).UsuarioID == 4
                && ((Turista)u).GrupoID == null));
        await s.Unidad.Received(1).ExecuteInTransactionAsync(Arg.Any<Func<Task>>());
    }

    [Fact]
    public async Task ReemplazarMiembrosAsync_CuandoElGrupoNoExiste_LanzaErrorSinCambios()
    {
        // Arrange
        var s = CrearServicio();
        s.Grupos.GetByIdAsync(99).Returns(Task.FromResult<Grupo?>(null));
        DevolverTuristas(s.Turistas, CrearTurista(4, null));
        s.Turistas.GetByIdAsync(4).Returns(Task.FromResult<Usuario?>(CrearTurista(4, null)));

        // Act
        var accion = () => s.Service.ReemplazarMiembrosAsync(99, [4]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Grupo no encontrado.", excepcion.Message);
        await s.Turistas.DidNotReceive().UpdateAsync(Arg.Any<Usuario>());
    }

    [Fact]
    public async Task ReemplazarMiembrosAsync_CuandoUnTuristaNoExiste_LanzaErrorSinCambios()
    {
        // Arrange
        var s = CrearServicio();
        s.Grupos.GetByIdAsync(1).Returns(Task.FromResult<Grupo?>(CrearGrupo(1)));
        DevolverTuristas(s.Turistas, CrearTurista(4, null));
        s.Turistas.GetByIdAsync(4).Returns(Task.FromResult<Usuario?>(CrearTurista(4, null)));
        s.Turistas.GetByIdAsync(99).Returns(Task.FromResult<Usuario?>(null));

        // Act
        var accion = () => s.Service.ReemplazarMiembrosAsync(1, [4, 99]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("No se encontró el turista con ID 99.", excepcion.Message);
        await s.Turistas.DidNotReceive().UpdateAsync(Arg.Any<Usuario>());
    }
}
