using NSubstitute;
using Turist.Domain.Interfaces.Repositories;
using Turist.Services.Exceptions;
using Turist.Services.Services;
using Xunit;

namespace Turist.Tests.Services;

/// <summary>
/// Tests de <see cref="CrudServiceBase{TEntity, TCreateDto, TResponseDto}"/>:
/// comprueban el esqueleto compartido (mapeo, no encontrado, hooks) usando un
/// servicio de prueba mínimo.
/// </summary>
public class CrudServiceBaseTests
{
    // NSubstitute debe poder generar el proxy de ICrudRepository<EntidadPrueba>,
    // por lo que los tipos del contrato han de ser públicos (aunque estén anidados).
    public sealed class EntidadPrueba
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;
    }

    public sealed record DtoPrueba(string Nombre);

    public sealed record RespuestaPrueba(int Id, string Nombre);

    private sealed class ServicioPrueba
        : CrudServiceBase<EntidadPrueba, DtoPrueba, RespuestaPrueba>
    {
        public ServicioPrueba(ICrudRepository<EntidadPrueba> repository)
            : base(repository)
        {
        }

        public bool ValidacionCreacionLlamada { get; private set; }

        protected override RespuestaPrueba MapearARespuesta(EntidadPrueba entity) =>
            new(entity.Id, entity.Nombre);

        protected override EntidadPrueba CrearEntidad(DtoPrueba dto) =>
            new() { Nombre = dto.Nombre };

        protected override void AplicarActualizacion(EntidadPrueba entity, DtoPrueba dto) =>
            entity.Nombre = dto.Nombre;

        protected override string MensajeNoEncontrado => "Entidad de prueba no encontrada.";

        protected override Task ValidarCreacionAsync(DtoPrueba dto)
        {
            ValidacionCreacionLlamada = true;
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaEntidadNoEncontradaConElMensajePropio()
    {
        // Arrange
        var repository = Substitute.For<ICrudRepository<EntidadPrueba>>();
        repository.GetByIdAsync(99).Returns((EntidadPrueba?)null);
        var servicio = new ServicioPrueba(repository);

        // Act & Assert
        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => servicio.GetByIdAsync(99));
        Assert.Equal("Entidad de prueba no encontrada.", excepcion.Message);
    }

    [Fact]
    public async Task GetAllAsync_CuandoHayEntidades_LasMapeaATipoRespuesta()
    {
        // Arrange
        var repository = Substitute.For<ICrudRepository<EntidadPrueba>>();
        repository.GetAllAsync().Returns(new[]
        {
            new EntidadPrueba { Id = 1, Nombre = "Primera" },
            new EntidadPrueba { Id = 2, Nombre = "Segunda" }
        });
        var servicio = new ServicioPrueba(repository);

        // Act
        var resultado = await servicio.GetAllAsync();

        // Assert
        Assert.Equal(
            new[] { new RespuestaPrueba(1, "Primera"), new RespuestaPrueba(2, "Segunda") },
            resultado);
    }

    [Fact]
    public async Task CreateAsync_CuandoEsValido_EjecutaLaValidacionYAgregaLaEntidad()
    {
        // Arrange
        var repository = Substitute.For<ICrudRepository<EntidadPrueba>>();
        var servicio = new ServicioPrueba(repository);

        // Act
        await servicio.CreateAsync(new DtoPrueba("Nueva"));

        // Assert
        Assert.True(servicio.ValidacionCreacionLlamada);
        await repository.Received(1).AddAsync(
            Arg.Is<EntidadPrueba>(e => e.Nombre == "Nueva"));
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_AplicaLosCamposYActualiza()
    {
        // Arrange
        var repository = Substitute.For<ICrudRepository<EntidadPrueba>>();
        var existente = new EntidadPrueba { Id = 7, Nombre = "Antigua" };
        repository.GetByIdAsync(7).Returns(existente);
        var servicio = new ServicioPrueba(repository);

        // Act
        await servicio.UpdateAsync(7, new DtoPrueba("Actualizada"));

        // Assert
        Assert.Equal("Actualizada", existente.Nombre);
        await repository.Received(1).UpdateAsync(existente);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaEntidadNoEncontrada()
    {
        // Arrange
        var repository = Substitute.For<ICrudRepository<EntidadPrueba>>();
        repository.GetByIdAsync(404).Returns((EntidadPrueba?)null);
        var servicio = new ServicioPrueba(repository);

        // Act & Assert
        await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => servicio.DeleteAsync(404));
        await repository.DidNotReceive().DeleteAsync(Arg.Any<EntidadPrueba>());
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaLaEntidad()
    {
        // Arrange
        var repository = Substitute.For<ICrudRepository<EntidadPrueba>>();
        var existente = new EntidadPrueba { Id = 3, Nombre = "Borrable" };
        repository.GetByIdAsync(3).Returns(existente);
        var servicio = new ServicioPrueba(repository);

        // Act
        await servicio.DeleteAsync(3);

        // Assert
        await repository.Received(1).DeleteAsync(existente);
    }
}
