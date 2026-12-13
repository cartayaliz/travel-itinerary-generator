using NSubstitute;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Paquete;
using Turist.Services.Services;
using Xunit;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

public class PaqueteTuristicoServiceTests
{
    private static PaqueteTuristico CrearPaquete(int id = 1, string nombre = "Pack 1") =>
        new() { PaqueteID = id, Nombre = nombre, Destino = "La Habana" };

    [Fact]
    public async Task GetAllAsync_ConPaquetes_DevuelveTodosLosDtos()
    {
        // Arrange
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        repositorio.GetAllAsync().Returns(Task.FromResult<IEnumerable<PaqueteTuristico>>(
        [
            CrearPaquete(1, "Pack 1"),
            CrearPaquete(2, "Pack 2")
        ]));
        var service = new PaqueteTuristicoService(repositorio);

        // Act
        var resultado = (await service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, p => p.PaqueteID == 1 && p.Nombre == "Pack 1" && p.Destino == "La Habana");
        Assert.Contains(resultado, p => p.PaqueteID == 2);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDto()
    {
        // Arrange
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        repositorio.GetByIdAsync(3).Returns(Task.FromResult<PaqueteTuristico?>(CrearPaquete(3, "Pack 3")));
        var service = new PaqueteTuristicoService(repositorio);

        // Act
        var resultado = await service.GetByIdAsync(3);

        // Assert
        Assert.Equal(3, resultado.PaqueteID);
        Assert.Equal("Pack 3", resultado.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new PaqueteTuristicoService(Substitute.For<IPaqueteTuristicoRepository>());

        // Act
        var accion = () => service.GetByIdAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Paquete no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaElPaquete()
    {
        // Arrange
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        var service = new PaqueteTuristicoService(repositorio);

        // Act
        await service.CreateAsync(new PaqueteCreateDto("Pack Nuevo", "Trinidad"));

        // Assert
        await repositorio.Received(1).AddAsync(Arg.Is<PaqueteTuristico>(p =>
            p.Nombre == "Pack Nuevo" && p.Destino == "Trinidad"));
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaNombreYDestino()
    {
        // Arrange
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        var paquete = CrearPaquete(1, "Antiguo");
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<PaqueteTuristico?>(paquete));
        var service = new PaqueteTuristicoService(repositorio);

        // Act
        await service.UpdateAsync(1, new PaqueteCreateDto("Nuevo", "Viñales"));

        // Assert
        Assert.Equal("Nuevo", paquete.Nombre);
        Assert.Equal("Viñales", paquete.Destino);
        await repositorio.Received(1).UpdateAsync(paquete);
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new PaqueteTuristicoService(Substitute.For<IPaqueteTuristicoRepository>());

        // Act
        var accion = () => service.UpdateAsync(99, new PaqueteCreateDto("Nuevo", "Destino"));

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Paquete no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaElPaquete()
    {
        // Arrange
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        var paquete = CrearPaquete(1);
        repositorio.GetByIdAsync(1).Returns(Task.FromResult<PaqueteTuristico?>(paquete));
        var service = new PaqueteTuristicoService(repositorio);

        // Act
        await service.DeleteAsync(1);

        // Assert
        await repositorio.Received(1).DeleteAsync(paquete);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new PaqueteTuristicoService(Substitute.For<IPaqueteTuristicoRepository>());

        // Act
        var accion = () => service.DeleteAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Paquete no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarCategoriasAsync_LimpiaYVuelveAAsignarLasRelaciones()
    {
        // Arrange
        var repositorio = Substitute.For<IPaqueteTuristicoRepository>();
        var service = new PaqueteTuristicoService(repositorio);

        // Act
        await service.AsignarCategoriasAsync(5, [1, 2, 3]);

        // Assert
        await repositorio.Received(1).LimpiarCategoriasAsync(5);
        await repositorio.Received(1).AsignarCategoriasAsync(Arg.Is<List<Paquete_Categoria>>(lista =>
            lista.Count == 3 &&
            lista.All(r => r.PaqueteID == 5) &&
            lista.Select(r => r.CategoriaID).SequenceEqual(new[] { 1, 2, 3 })));
    }
}
