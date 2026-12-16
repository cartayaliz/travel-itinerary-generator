using NSubstitute;
using Turist.Services.DTOs.Grupo;
using Turist.Services.Interfaces.Grupos;
using Turist.Services.Services.Grupos;
using Xunit;

namespace Turist.Tests.Services;

public class GrupoServiceTests
{
    [Fact]
    public async Task OperacionesCrud_SeDeleganAlServicioCorrespondiente()
    {
        var crud = Substitute.For<IGrupoCrudService>();
        var membresia = Substitute.For<IGrupoMembresiaService>();
        var service = new GrupoService(crud, membresia);
        var grupos = new[] { new GrupoResponseDto(1, "Familia") };
        var dto = new GrupoCreateDto("Amigos");

        crud.GetAllAsync().Returns(Task.FromResult<IEnumerable<GrupoResponseDto>>(grupos));
        crud.GetByIdAsync(1).Returns(Task.FromResult(grupos[0]));

        Assert.Same(grupos, await service.GetAllAsync());
        Assert.Same(grupos[0], await service.GetByIdAsync(1));

        await service.CreateAsync(dto);
        await service.UpdateAsync(1, dto);

        await crud.Received(1).CreateAsync(dto);
        await crud.Received(1).UpdateAsync(1, dto);
        await crud.Received(1).GetAllAsync();
        await crud.Received(1).GetByIdAsync(1);
    }

    [Fact]
    public async Task DeleteAsync_SeDelegaALaEliminacionSeguraDeMembresia()
    {
        var crud = Substitute.For<IGrupoCrudService>();
        var membresia = Substitute.For<IGrupoMembresiaService>();
        var service = new GrupoService(crud, membresia);

        await service.DeleteAsync(7);

        await membresia.Received(1).EliminarGrupoAsync(7);
    }

    [Fact]
    public async Task ReemplazarMiembrosAsync_SeDelegaAlServicioDeMembresia()
    {
        var crud = Substitute.For<IGrupoCrudService>();
        var membresia = Substitute.For<IGrupoMembresiaService>();
        var service = new GrupoService(crud, membresia);

        await service.ReemplazarMiembrosAsync(3, [4, 5]);

        await membresia.Received(1).ReemplazarMiembrosAsync(3, Arg.Is<List<int>>(ids =>
            ids.SequenceEqual(new List<int> { 4, 5 })));
    }
}
