using NSubstitute;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Grupo;
using Turist.Services.Exceptions;
using Turist.Services.Services.Grupos;
using Xunit;

namespace Turist.Tests.Services;

public class GrupoCrudServiceTests
{
    private static Grupo CrearGrupo(int id = 1, string nombre = "Familia García") =>
        new() { GrupoID = id, Nombre = nombre };

    [Fact]
    public async Task GetAllAsync_DevuelveLosGruposMapeados()
    {
        var repository = Substitute.For<IGrupoRepository>();
        repository.GetAllAsync().Returns(Task.FromResult<IEnumerable<Grupo>>(
            [CrearGrupo(1), CrearGrupo(2, "Amigos")]));
        var service = new GrupoCrudService(repository);

        var resultado = (await service.GetAllAsync()).ToList();

        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, grupo => grupo.GrupoID == 1 && grupo.Nombre == "Familia García");
        Assert.Contains(resultado, grupo => grupo.GrupoID == 2 && grupo.Nombre == "Amigos");
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        var service = new GrupoCrudService(Substitute.For<IGrupoRepository>());

        var excepcion = await Assert.ThrowsAsync<EntidadNoEncontradaException>(
            () => service.GetByIdAsync(99));

        Assert.Equal("Grupo no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConNombreValido_CreaElGrupoNormalizado()
    {
        var repository = Substitute.For<IGrupoRepository>();
        repository.ExistsByNameAsync("Familia Pérez", null).Returns(Task.FromResult(false));
        var service = new GrupoCrudService(repository);

        await service.CreateAsync(new GrupoCreateDto(" Familia Pérez "));

        await repository.Received(1).AddAsync(Arg.Is<Grupo>(grupo =>
            grupo.Nombre == "Familia Pérez"));
    }

    [Fact]
    public async Task CreateAsync_ConNombreDuplicado_LanzaReglaDeNegocio()
    {
        var repository = Substitute.For<IGrupoRepository>();
        repository.ExistsByNameAsync("familia garcía", null).Returns(Task.FromResult(true));
        var service = new GrupoCrudService(repository);

        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => service.CreateAsync(new GrupoCreateDto("familia garcía")));

        Assert.Equal("Ya existe un grupo llamado \"familia garcía\".", excepcion.Message);
        await repository.DidNotReceive().AddAsync(Arg.Any<Grupo>());
    }

    [Fact]
    public async Task CreateAsync_ConNombreVacio_LanzaReglaDeNegocio()
    {
        var repository = Substitute.For<IGrupoRepository>();
        var service = new GrupoCrudService(repository);

        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => service.CreateAsync(new GrupoCreateDto("   ")));

        Assert.Equal("El nombre del grupo no puede quedar vacío.", excepcion.Message);
        await repository.DidNotReceive().AddAsync(Arg.Any<Grupo>());
    }

    [Fact]
    public async Task UpdateAsync_ExcluyeAlMismoGrupoDeLaValidacion()
    {
        var repository = Substitute.For<IGrupoRepository>();
        var grupo = CrearGrupo(2, "Amigos");
        repository.GetByIdAsync(2).Returns(Task.FromResult<Grupo?>(grupo));
        repository.ExistsByNameAsync("Amigos", 2).Returns(Task.FromResult(false));
        var service = new GrupoCrudService(repository);

        await service.UpdateAsync(2, new GrupoCreateDto("Amigos"));

        Assert.Equal("Amigos", grupo.Nombre);
        await repository.Received(1).UpdateAsync(grupo);
    }

    [Fact]
    public async Task UpdateAsync_CuandoElNombrePerteneceAOtroGrupo_LanzaReglaDeNegocio()
    {
        var repository = Substitute.For<IGrupoRepository>();
        var grupo = CrearGrupo(2, "Amigos");
        repository.GetByIdAsync(2).Returns(Task.FromResult<Grupo?>(grupo));
        repository.ExistsByNameAsync("Familia García", 2).Returns(Task.FromResult(true));
        var service = new GrupoCrudService(repository);

        var excepcion = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => service.UpdateAsync(2, new GrupoCreateDto("Familia García")));

        Assert.Equal("Amigos", grupo.Nombre);
        Assert.Equal("Ya existe un grupo llamado \"Familia García\".", excepcion.Message);
        await repository.DidNotReceive().UpdateAsync(Arg.Any<Grupo>());
    }
}
