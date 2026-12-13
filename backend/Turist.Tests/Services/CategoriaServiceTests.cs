using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Categoria;
using Turist.Services.Services;
using Xunit;

using Turist.Services.Exceptions;

namespace Turist.Tests.Services;

public class CategoriaServiceTests
{
    private static Categoria CrearCategoria(int id = 1, string nombre = "Cultural") =>
        new() { CategoriaID = id, Nombre = nombre };

    [Fact]
    public async Task GetAllAsync_ConCategorias_DevuelveTodosLosDtos()
    {
        // Arrange
        var repositorio = new FakeCategoriaRepository();
        repositorio.Categorias.AddRange(
        [
            CrearCategoria(1, "Cultural"),
            CrearCategoria(2, "Aventura")
        ]);
        var service = new CategoriaService(repositorio);

        // Act
        var resultado = (await service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, c => c.CategoriaID == 1 && c.Nombre == "Cultural");
        Assert.Contains(resultado, c => c.CategoriaID == 2 && c.Nombre == "Aventura");
    }

    [Fact]
    public async Task GetAllAsync_SinCategorias_DevuelveColeccionVacia()
    {
        // Arrange
        var service = new CategoriaService(new FakeCategoriaRepository());

        // Act
        var resultado = await service.GetAllAsync();

        // Assert
        Assert.Empty(resultado);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_DevuelveElDtoMapeado()
    {
        // Arrange
        var repositorio = new FakeCategoriaRepository();
        repositorio.Categorias.Add(CrearCategoria(7, "Gastronomía"));
        var service = new CategoriaService(repositorio);

        // Act
        var resultado = await service.GetByIdAsync(7);

        // Assert
        Assert.Equal(7, resultado.CategoriaID);
        Assert.Equal("Gastronomía", resultado.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new CategoriaService(new FakeCategoriaRepository());

        // Act
        var accion = () => service.GetByIdAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Categoría no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaLaCategoria()
    {
        // Arrange
        var repositorio = new FakeCategoriaRepository();
        var service = new CategoriaService(repositorio);

        // Act
        await service.CreateAsync(new CategoriaCreateDto("Gastronomía"));

        // Assert
        var creada = Assert.Single(repositorio.Categorias);
        Assert.Equal("Gastronomía", creada.Nombre);
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaElNombre()
    {
        // Arrange
        var repositorio = new FakeCategoriaRepository();
        var categoria = CrearCategoria(1, "Cultural");
        repositorio.Categorias.Add(categoria);
        var service = new CategoriaService(repositorio);

        // Act
        await service.UpdateAsync(1, new CategoriaCreateDto("Histórico"));

        // Assert
        Assert.Equal("Histórico", categoria.Nombre);
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new CategoriaService(new FakeCategoriaRepository());

        // Act
        var accion = () => service.UpdateAsync(99, new CategoriaCreateDto("Histórico"));

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Categoría no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaLaCategoria()
    {
        // Arrange
        var repositorio = new FakeCategoriaRepository();
        repositorio.Categorias.Add(CrearCategoria(1, "Cultural"));
        var service = new CategoriaService(repositorio);

        // Act
        await service.DeleteAsync(1);

        // Assert
        Assert.Empty(repositorio.Categorias);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var service = new CategoriaService(new FakeCategoriaRepository());

        // Act
        var accion = () => service.DeleteAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(accion);
        Assert.Equal("Categoría no encontrada.", excepcion.Message);
    }

    private sealed class FakeCategoriaRepository : ICategoriaRepository
    {
        public List<Categoria> Categorias { get; } = [];

        public Task<IEnumerable<Categoria>> GetAllAsync() =>
            Task.FromResult<IEnumerable<Categoria>>(Categorias);

        public Task<Categoria?> GetByIdAsync(int id) =>
            Task.FromResult(Categorias.FirstOrDefault(c => c.CategoriaID == id));

        public Task AddAsync(Categoria categoria)
        {
            Categorias.Add(categoria);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Categoria categoria) => Task.CompletedTask;

        public Task DeleteAsync(Categoria categoria)
        {
            Categorias.Remove(categoria);
            return Task.CompletedTask;
        }
    }
}
