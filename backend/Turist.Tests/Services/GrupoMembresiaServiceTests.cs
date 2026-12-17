using NSubstitute;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.Exceptions;
using Turist.Services.Services.Grupos;
using Xunit;

namespace Turist.Tests.Services;

public class GrupoMembresiaServiceTests
{
    private sealed record Servicio(
        IGrupoRepository Grupos,
        ITuristaRepository Turistas,
        IUnitOfWork Unidad,
        GrupoMembresiaService Service);

    private static Grupo CrearGrupo(int id = 1) =>
        new() { GrupoID = id, Nombre = "Familia" };

    private static Turista CrearTurista(int id, int? grupoId) =>
        new()
        {
            UsuarioID = id,
            Nombre = $"Turista {id}",
            UserName = $"turista{id}",
            GrupoID = grupoId
        };

    private static Servicio CrearServicio(params Turista[] catalogo)
    {
        var grupos = Substitute.For<IGrupoRepository>();
        var turistas = Substitute.For<ITuristaRepository>();
        var unidad = Substitute.For<IUnitOfWork>();

        turistas.GetByIdsAsync(Arg.Any<IEnumerable<int>>()).Returns(call =>
        {
            var ids = ((IEnumerable<int>)call[0]).ToHashSet();
            return Task.FromResult<IEnumerable<Turista>>(
                catalogo.Where(turista => ids.Contains(turista.UsuarioID)).ToList());
        });

        turistas.GetByGroupIdAsync(Arg.Any<int>()).Returns(call =>
        {
            var grupoId = (int)call[0];
            return Task.FromResult<IEnumerable<Turista>>(
                catalogo.Where(turista => turista.GrupoID == grupoId).ToList());
        });

        unidad.ExecuteInTransactionAsync(Arg.Any<Func<Task>>())
            .Returns(call => ((Func<Task>)call[0])());

        return new Servicio(
            grupos,
            turistas,
            unidad,
            new GrupoMembresiaService(grupos, turistas, unidad));
    }

    [Fact]
    public async Task EliminarGrupoAsync_LiberaMiembrosYEliminaEnUnaTransaccion()
    {
        var primero = CrearTurista(4, 1);
        var segundo = CrearTurista(5, 1);
        var otroGrupo = CrearTurista(6, 2);
        var s = CrearServicio(primero, segundo, otroGrupo);
        var grupo = CrearGrupo();
        s.Grupos.GetByIdAsync(1).Returns(Task.FromResult<Grupo?>(grupo));

        await s.Service.EliminarGrupoAsync(1);

        Assert.Null(primero.GrupoID);
        Assert.Null(segundo.GrupoID);
        Assert.Equal(2, otroGrupo.GrupoID);
        await s.Turistas.Received(1).UpdateRangeAsync(Arg.Is<IEnumerable<Turista>>(items =>
            items.Count() == 2 && items.All(turista => turista.GrupoID == null)));
        await s.Grupos.Received(1).DeleteAsync(grupo);
        await s.Unidad.Received(1).ExecuteInTransactionAsync(Arg.Any<Func<Task>>());
    }

    [Fact]
    public async Task EliminarGrupoAsync_CuandoNoExiste_LanzaExcepcionSinCambios()
    {
        var s = CrearServicio();
        s.Grupos.GetByIdAsync(99).Returns(Task.FromResult<Grupo?>(null));

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => s.Service.EliminarGrupoAsync(99));

        Assert.Equal("Grupo no encontrado.", excepcion.Message);
        await s.Turistas.DidNotReceive().GetByGroupIdAsync(Arg.Any<int>());
        await s.Grupos.DidNotReceive().DeleteAsync(Arg.Any<Grupo>());
    }

    [Fact]
    public async Task ReemplazarMiembrosAsync_MueveLosSeleccionadosYLiberaLosOmitidos()
    {
        var permanece = CrearTurista(4, 1);
        var sale = CrearTurista(5, 1);
        var llega = CrearTurista(6, 2);
        var externo = CrearTurista(7, null);
        var s = CrearServicio(permanece, sale, llega, externo);
        s.Grupos.GetByIdAsync(1).Returns(Task.FromResult<Grupo?>(CrearGrupo()));

        await s.Service.ReemplazarMiembrosAsync(1, [4, 6]);

        Assert.Equal(1, permanece.GrupoID);
        Assert.Null(sale.GrupoID);
        Assert.Equal(1, llega.GrupoID);
        Assert.Null(externo.GrupoID);
        await s.Turistas.Received(1).UpdateRangeAsync(Arg.Is<IEnumerable<Turista>>(items =>
            items.Count() == 2 &&
            items.Select(turista => turista.UsuarioID).OrderBy(id => id).SequenceEqual(new[] { 5, 6 })));
        await s.Unidad.Received(1).ExecuteInTransactionAsync(Arg.Any<Func<Task>>());
        await s.Turistas.DidNotReceive().GetAllAsync();
    }

    [Fact]
    public async Task ReemplazarMiembrosAsync_ConListaVacia_LiberaLosMiembrosActuales()
    {
        var miembro = CrearTurista(4, 1);
        var s = CrearServicio(miembro);
        s.Grupos.GetByIdAsync(1).Returns(Task.FromResult<Grupo?>(CrearGrupo()));

        await s.Service.ReemplazarMiembrosAsync(1, []);

        Assert.Null(miembro.GrupoID);
        await s.Turistas.Received(1).UpdateRangeAsync(Arg.Is<IEnumerable<Turista>>(items =>
            items.Single().UsuarioID == 4 && items.Single().GrupoID == null));
    }

    [Fact]
    public async Task ReemplazarMiembrosAsync_CuandoGrupoNoExiste_LanzaExcepcion()
    {
        var s = CrearServicio(CrearTurista(4, null));
        s.Grupos.GetByIdAsync(99).Returns(Task.FromResult<Grupo?>(null));

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => s.Service.ReemplazarMiembrosAsync(99, [4]));

        Assert.Equal("Grupo no encontrado.", excepcion.Message);
        await s.Turistas.DidNotReceive().GetByIdsAsync(Arg.Any<IEnumerable<int>>());
    }

    [Fact]
    public async Task ReemplazarMiembrosAsync_CuandoUnTuristaNoExiste_LanzaExcepcionSinActualizar()
    {
        var s = CrearServicio(CrearTurista(4, null));
        s.Grupos.GetByIdAsync(1).Returns(Task.FromResult<Grupo?>(CrearGrupo()));

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => s.Service.ReemplazarMiembrosAsync(1, [4, 99]));

        Assert.Equal("No se encontró el turista con ID 99.", excepcion.Message);
        await s.Turistas.DidNotReceive().UpdateRangeAsync(Arg.Any<IEnumerable<Turista>>());
        await s.Unidad.DidNotReceive().ExecuteInTransactionAsync(Arg.Any<Func<Task>>());
    }
}
