using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Parada;
using Turist.Services.Services;
using Xunit;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

public class ParadaServiceTests
{
    private static Atraccion CrearAtraccion(int id = 1, string nombre = "Estatua") =>
        new()
        {
            ParadaID = id,
            Nombre = nombre,
            Latitud = 23.1,
            Longitud = -82.4,
            CategoriaID = 1,
            GuiaID = 2,
            HorarioApertura = new TimeOnly(9, 0),
            HorarioCierre = new TimeOnly(17, 0)
        };

    private static Actividad CrearActividad(int id = 2, string nombre = "Tour Catedral") =>
        new()
        {
            ParadaID = id,
            Nombre = nombre,
            Latitud = 23.2,
            Longitud = -82.3,
            CategoriaID = 1,
            GuiaID = 2,
            Tipo = TipoActividad.Visita,
            NivelEsfuerzo = NivelEsfuerzo.Medio,
            HoraInicio = new TimeOnly(10, 0),
            DuracionMinutos = 60
        };

    private static ParadaCreateDto DtoAtraccion(string nombre = "Estatua") =>
        new(nombre, 23.1, -82.4, 1, 2, TipoParada.Atraccion,
            new TimeOnly(9, 0), new TimeOnly(17, 0),
            null, null, null, null);

    private static ParadaCreateDto DtoActividad(string nombre = "Tour") =>
        new(nombre, 23.2, -82.3, 1, 2, TipoParada.Actividad,
            null, null,
            "Excursion", "Alto", new TimeOnly(10, 30), 90);

    [Fact]
    public async Task GetAllAsync_MapeaAtraccionesYActividades()
    {
        // Arrange
        var repositorio = Substitute.For<IParadaRepository>();
        repositorio.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
        [
            CrearAtraccion(1, "Estatua"),
            CrearActividad(2, "Tour Catedral")
        ]));
        var service = new ParadaService(repositorio);

        // Act
        var resultado = (await service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);

        var atraccion = Assert.Single(resultado, p => p.ParadaID == 1);
        Assert.Equal(TipoParada.Atraccion, atraccion.TipoParada);
        Assert.Equal(new TimeOnly(9, 0), atraccion.HorarioApertura);
        Assert.Null(atraccion.TipoActividad);

        var actividad = Assert.Single(resultado, p => p.ParadaID == 2);
        Assert.Equal(TipoParada.Actividad, actividad.TipoParada);
        Assert.Equal("Visita", actividad.TipoActividad);
        Assert.Equal("Medio", actividad.NivelEsfuerzo);
        Assert.Equal(60, actividad.DuracionMinutos);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDto()
    {
        // Arrange
        var repositorio = Substitute.For<IParadaRepository>();
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<Parada?>(CrearAtraccion(1, "Estatua")));
        var service = new ParadaService(repositorio);

        // Act
        var resultado = await service.GetByIdAsync(1);

        // Assert
        Assert.Equal(1, resultado.ParadaID);
        Assert.Equal("Estatua", resultado.Nombre);
        Assert.Equal(TipoParada.Atraccion, resultado.TipoParada);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new ParadaService(Substitute.For<IParadaRepository>());

        // Act
        var accion = () => service.GetByIdAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Parada no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConNombreDuplicado_LanzaExcepcion()
    {
        // Arrange
        var repositorio = Substitute.For<IParadaRepository>();
        repositorio.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
        [
            CrearAtraccion(1, "Estatua")
        ]));
        var service = new ParadaService(repositorio);

        // Act
        var accion = () => service.CreateAsync(DtoAtraccion("ESTATUA"));

        // Assert
        await Assert.ThrowsAsync<ReglaDeNegocioException>(accion);
        await repositorio.DidNotReceive().AddAsync(Arg.Any<Parada>());
    }

    [Fact]
    public async Task CreateAsync_ConAtraccion_AgregaLaEntidadMapeada()
    {
        // Arrange
        var repositorio = Substitute.For<IParadaRepository>();
        repositorio.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>([]));
        var service = new ParadaService(repositorio);

        // Act
        await service.CreateAsync(DtoAtraccion("Estatua"));

        // Assert
        await repositorio.Received(1).AddAsync(Arg.Is<Parada>(p =>
            p is Atraccion &&
            p.Nombre == "Estatua" &&
            p.Latitud == 23.1 &&
            p.Longitud == -82.4 &&
            p.CategoriaID == 1 &&
            p.GuiaID == 2 &&
            ((Atraccion)p).HorarioApertura == new TimeOnly(9, 0)));
    }

    [Fact]
    public async Task CreateAsync_ConActividad_AgregaLaEntidadConTipoYEsfuerzo()
    {
        // Arrange
        var repositorio = Substitute.For<IParadaRepository>();
        repositorio.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>([]));
        var service = new ParadaService(repositorio);

        // Act
        await service.CreateAsync(DtoActividad("Tour"));

        // Assert
        await repositorio.Received(1).AddAsync(Arg.Is<Parada>(p =>
            p is Actividad &&
            ((Actividad)p).Tipo == TipoActividad.Excursion &&
            ((Actividad)p).NivelEsfuerzo == NivelEsfuerzo.Alto &&
            ((Actividad)p).HoraInicio == new TimeOnly(10, 30) &&
            ((Actividad)p).DuracionMinutos == 90));
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaLaEntidad()
    {
        // Arrange
        var repositorio = Substitute.For<IParadaRepository>();
        var actividad = CrearActividad(2, "Antigua");
        repositorio.GetByIdAsync(2).Returns(Task.FromResult<Parada?>(actividad));
        var service = new ParadaService(repositorio);

        // Act
        await service.UpdateAsync(2, DtoActividad("Nueva"));

        // Assert
        Assert.Equal("Nueva", actividad.Nombre);
        Assert.Equal(TipoActividad.Excursion, actividad.Tipo);
        Assert.Equal(NivelEsfuerzo.Alto, actividad.NivelEsfuerzo);
        await repositorio.Received(1).UpdateAsync(actividad);
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new ParadaService(Substitute.For<IParadaRepository>());

        // Act
        var accion = () => service.UpdateAsync(99, DtoAtraccion());

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Parada no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaLaParada()
    {
        // Arrange
        var repositorio = Substitute.For<IParadaRepository>();
        var parada = CrearAtraccion(1);
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<Parada?>(parada));
        var service = new ParadaService(repositorio);

        // Act
        await service.DeleteAsync(1);

        // Assert
        await repositorio.Received(1).DeleteAsync(parada);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new ParadaService(Substitute.For<IParadaRepository>());

        // Act
        var accion = () => service.DeleteAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Parada no encontrada.", excepcion.Message);
    }
}
