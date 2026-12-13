using Turist.Domain.Graph;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.Services;
using Xunit;

namespace Turist.Tests.Services;

public class TransportServiceTests
{
    private class FakeItinerarioRepository : IItinerarioParadasRepository
    {
        private readonly IEnumerable<Itinerario> _itinerarios;

        public FakeItinerarioRepository(IEnumerable<Itinerario> itinerarios)
        {
            _itinerarios = itinerarios;
        }

        public Task AddAsync(Itinerario itinerario) => throw new NotImplementedException();

        public Task AsignarPaquetesAsync(List<Itinerario_Paquete> paquetes) => throw new NotImplementedException();

        public Task AsignarParadasAsync(List<Itinerario_Parada> paradas) => throw new NotImplementedException();

        public Task AsignarTuristasAsync(List<Itinerario_Turista> turistas) => throw new NotImplementedException();

        public Task DeleteAsync(Itinerario itinerario) => throw new NotImplementedException();

        public Task<IEnumerable<Itinerario>> GetAllAsync() => throw new NotImplementedException();

        public Task<IEnumerable<Itinerario>> GetAllWithParadasOrderedAsync()
        {
            foreach (var itinerario in _itinerarios)
            {
                itinerario.ItinerarioParadas = itinerario.ItinerarioParadas
                    .OrderBy(p => p.Orden)
                    .ToList();
            }

            return Task.FromResult(_itinerarios);
        }

        public Task<Itinerario?> GetByIdAsync(int id) => throw new NotImplementedException();

        public Task LimpiarPaquetesAsync(int itinerarioId) => throw new NotImplementedException();

        public Task LimpiarParadasAsync(int itinerarioId) => throw new NotImplementedException();

        public Task LimpiarTuristasAsync(int itinerarioId) => throw new NotImplementedException();

        public Task UpdateAsync(Itinerario itinerario) => throw new NotImplementedException();

        public Task<bool> IsTuristaAssignedAsync(int itinerarioId, int turistaId)
        {
            return Task.FromResult(
                _itinerarios.Any(i =>
                    i.ItinerarioID == itinerarioId &&
                    i.ItinerarioTuristas != null &&
                    i.ItinerarioTuristas.Any(t => t.TuristaID == turistaId)
                )
            );
        }

        public Task<Itinerario?> GetByIdWithValidacionesAsync(int id) => throw new NotImplementedException();

        // Nuevo: itinerarios de un turista con sus paradas ordenadas
        public Task<IEnumerable<Itinerario>> GetByTuristaIdWithParadasOrderedAsync(int turistaId)
        {
            var itinerarios = _itinerarios
                .Where(i => i.ItinerarioTuristas != null &&
                            i.ItinerarioTuristas.Any(t => t.TuristaID == turistaId))
                .ToList();

            foreach (var itinerario in itinerarios)
            {
                itinerario.ItinerarioParadas = itinerario.ItinerarioParadas
                    .OrderBy(p => p.Orden)
                    .ToList();
            }

            return Task.FromResult<IEnumerable<Itinerario>>(itinerarios);
        }

        public Task<Itinerario?> GetByIdWithParadasAsync(int id)
            => Task.FromResult(_itinerarios.FirstOrDefault(i => i.ItinerarioID == id));

        public Task ReemplazarParadaAsync(
            Itinerario itinerario,
            Itinerario_Parada itemAnterior,
            Itinerario_Parada itemNuevo)
            => throw new NotImplementedException();

        public Task<IEnumerable<Itinerario>> GetByGuiaIdAsync(int guiaId)
            => Task.FromResult(_itinerarios.Where(i => i.GuiaID == guiaId));

        public Task<IEnumerable<Itinerario>> GetAllWithUltimaValidacionAsync()
            => throw new NotImplementedException();
    }

    private class FakeParadaRepository : IParadaRepository
    {
        private readonly IEnumerable<Parada> _paradas;

        public FakeParadaRepository(IEnumerable<Parada> paradas)
        {
            _paradas = paradas;
        }

        public Task<IEnumerable<Parada>> GetAllAsync() => Task.FromResult(_paradas);

        public Task<Parada?> GetByIdAsync(int id)
            => Task.FromResult(_paradas.FirstOrDefault(p => p.ParadaID == id));

        public Task AddAsync(Parada parada) => Task.CompletedTask;

        public Task UpdateAsync(Parada parada) => Task.CompletedTask;

        public Task DeleteAsync(Parada parada) => Task.CompletedTask;

        public Task<IEnumerable<Parada>> GetByCategoryAsync(int categoriaId)
            => Task.FromResult(_paradas.Where(p => p.CategoriaID == categoriaId));
    }

    private static Atraccion CreateAtraccion(int id, string nombre, double lat, double lon)
    {
        return new Atraccion
        {
            ParadaID = id,
            Nombre = nombre,
            Latitud = lat,
            Longitud = lon,
            CategoriaID = 1,
            GuiaID = 1
        };
    }

    private static Itinerario CreateItinerario(int id, params Parada[] paradas)
    {
        return new Itinerario
        {
            ItinerarioID = id,
            Nombre = $"Ruta {id}",
            GuiaID = 1,
            FechaCreacion = DateTime.UtcNow,
            ItinerarioParadas = paradas
                .Select((parada, index) => new Itinerario_Parada
                {
                    ItinerarioID = id,
                    ParadaID = parada.ParadaID,
                    Orden = index + 1,
                    Parada = parada
                })
                .ToList()
        };
    }

    [Fact]
    public async Task LoadAsync_CargaItinerariosYParadasEnDiccionario()
    {
        // Arrange
        var parada1 = CreateAtraccion(1, "Plaza", 23.135, -82.358);
        var parada2 = CreateAtraccion(2, "Catedral", 23.136, -82.359);

        var service = new TransportWebService(
            new FakeItinerarioRepository(new List<Itinerario> { CreateItinerario(1, parada1, parada2) }),
            new FakeParadaRepository(new List<Parada> { parada1, parada2 }),
            closeRadiusKm: 10.0
        );

        // Act
        await service.LoadAsync();

        // Assert
        Assert.True(service.TryGetParada(1, out var cargada1));
        Assert.Same(parada1, cargada1);
        Assert.True(service.TryGetParada(2, out var cargada2));
        Assert.Same(parada2, cargada2);
        Assert.Equal(new[] { 1, 2 }, service.GetGraphNodeIds().OrderBy(id => id));
    }

    [Fact]
    public async Task LoadGraph_CreaAristasParaParesConsecutivosDentroDeRadio()
    {
        // Arrange
        var parada1 = CreateAtraccion(1, "Plaza", 23.135, -82.358);
        var parada2 = CreateAtraccion(2, "Catedral", 23.136, -82.359);

        var service = new TransportWebService(
            new FakeItinerarioRepository(new List<Itinerario> { CreateItinerario(1, parada1, parada2) }),
            new FakeParadaRepository(new List<Parada> { parada1, parada2 }),
            closeRadiusKm: 10.0
        );

        // Act
        await service.LoadAsync();

        // Assert - el grafo es no dirigido: la arista existe en ambos sentidos
        Assert.True(service.TryGetShortestWeight(1, 2, out var ida));
        Assert.True(service.TryGetShortestWeight(2, 1, out var vuelta));
        Assert.True(ida.Cost > 0);
        Assert.Equal(ida, vuelta);
    }

    [Fact]
    public async Task LoadGraph_NoCreaAristaSiFueraDeRadio()
    {
        // Arrange - paradas muy lejos
        var parada1 = CreateAtraccion(1, "Madrid", 40.4168, -3.7038);
        var parada2 = CreateAtraccion(2, "NYC", 40.7128, -74.0060);

        var service = new TransportWebService(
            new FakeItinerarioRepository(new List<Itinerario> { CreateItinerario(1, parada1, parada2) }),
            new FakeParadaRepository(new List<Parada> { parada1, parada2 }),
            closeRadiusKm: 1.0 // radio muy pequeño
        );

        // Act
        await service.LoadAsync();

        // Assert - sin arista no hay camino entre las paradas
        Assert.False(service.TryGetShortestWeight(1, 2, out _));
        Assert.Empty(service.ProposeAlternatives(1, 1, 2, new Weight(100), _ => true));
    }

    [Fact]
    public async Task ProposeAlternatives_RetornaAlternativasOrdenadasPorPeso()
    {
        // Arrange - la alternativa 2 está sobre la ruta y la 3 se desvía al norte,
        // por lo que su peso total es mayor.
        var origen = CreateAtraccion(1, "Origen", 23.135, -82.358);
        var altCercana = CreateAtraccion(2, "AltCercana", 23.135, -82.348);
        var altLejana = CreateAtraccion(3, "AltLejana", 23.155, -82.348);
        var destino = CreateAtraccion(4, "Destino", 23.135, -82.338);

        var itinerario1 = CreateItinerario(1, origen, altCercana, destino);
        var itinerario2 = CreateItinerario(2, origen, altLejana, destino);

        var service = new TransportWebService(
            new FakeItinerarioRepository(new List<Itinerario> { itinerario1, itinerario2 }),
            new FakeParadaRepository(new List<Parada> { origen, altCercana, altLejana, destino }),
            closeRadiusKm: 10.0
        );

        // Act
        await service.LoadAsync();
        var alternatives = service.ProposeAlternatives(2, 1, 4, new Weight(100), _ => true);

        // Assert
        Assert.Equal(2, alternatives.Count);
        Assert.DoesNotContain(1, alternatives);
        Assert.DoesNotContain(4, alternatives);
        Assert.Equal(new[] { 3, 2 }, alternatives);
        // La última alternativa (la que eligen los llamadores) es la más cercana
        Assert.Equal(2, alternatives.Last());
    }

    [Fact]
    public async Task ProposeAlternatives_ConLimite_ConservaLasAlternativasMasCercanas()
    {
        // Arrange
        var origen = CreateAtraccion(1, "Origen", 23.135, -82.358);
        var altCercana = CreateAtraccion(2, "AltCercana", 23.135, -82.348);
        var altLejana = CreateAtraccion(3, "AltLejana", 23.155, -82.348);
        var destino = CreateAtraccion(4, "Destino", 23.135, -82.338);

        var service = new TransportWebService(
            new FakeItinerarioRepository(new List<Itinerario>
            {
                CreateItinerario(1, origen, altCercana, destino),
                CreateItinerario(2, origen, altLejana, destino)
            }),
            new FakeParadaRepository(new List<Parada> { origen, altCercana, altLejana, destino }),
            closeRadiusKm: 10.0
        );

        await service.LoadAsync();

        // Act - solo se admite una alternativa
        var alternatives = service.ProposeAlternatives(1, 1, 4, new Weight(100), _ => true);

        // Assert - debe quedarse con la de menor peso total, no con la más lejana
        Assert.Equal(new[] { 2 }, alternatives);
    }

    [Fact]
    public async Task ProposeAlternatives_FiltraPorFiltro()
    {
        // Arrange
        var origen = CreateAtraccion(1, "Origen", 23.135, -82.358);
        var alt1 = CreateAtraccion(2, "Alt1", 23.136, -82.359);
        var destino = CreateAtraccion(4, "Destino", 23.138, -82.361);

        var service = new TransportWebService(
            new FakeItinerarioRepository(
                new List<Itinerario> { CreateItinerario(1, origen, alt1, destino) }),
            new FakeParadaRepository(new List<Parada> { origen, alt1, destino }),
            closeRadiusKm: 10.0
        );

        await service.LoadAsync();

        // Act - filtrar para que solo acepte paradas con ID != 2
        var alternatives = service.ProposeAlternatives(5, 1, 4, new Weight(100), p => p.ParadaID != 2);

        // Assert
        Assert.DoesNotContain(2, alternatives);
    }

    [Theory]
    [InlineData(0, 1, 4)] // maxStopsCnt debe ser positivo
    [InlineData(2, 99, 4)] // origen inexistente
    [InlineData(2, 1, 99)] // destino inexistente
    public async Task ProposeAlternatives_EntradaInvalida_RetornaVacio(
        int maxStopsCnt, int originId, int destinationId)
    {
        // Arrange
        var origen = CreateAtraccion(1, "Origen", 23.135, -82.358);
        var destino = CreateAtraccion(4, "Destino", 23.138, -82.361);

        var service = new TransportWebService(
            new FakeItinerarioRepository(
                new List<Itinerario> { CreateItinerario(1, origen, destino) }),
            new FakeParadaRepository(new List<Parada> { origen, destino }),
            closeRadiusKm: 10.0
        );

        await service.LoadAsync();

        // Act
        var alternatives = service.ProposeAlternatives(
            maxStopsCnt, originId, destinationId, new Weight(100), _ => true);

        // Assert
        Assert.Empty(alternatives);
    }

    [Fact]
    public async Task ProposeAlternatives_PesoMaximoExcedido_NoIncluyeAlternativa()
    {
        // Arrange
        var origen = CreateAtraccion(1, "Origen", 23.135, -82.358);
        var alt = CreateAtraccion(2, "Alt", 23.136, -82.359);
        var destino = CreateAtraccion(4, "Destino", 23.138, -82.361);

        var service = new TransportWebService(
            new FakeItinerarioRepository(
                new List<Itinerario> { CreateItinerario(1, origen, alt, destino) }),
            new FakeParadaRepository(new List<Parada> { origen, alt, destino }),
            closeRadiusKm: 10.0
        );

        await service.LoadAsync();

        // Act - un peso máximo mínimo no alcanza para desviarse por la alternativa
        var alternatives = service.ProposeAlternatives(2, 1, 4, new Weight(0.001), _ => true);

        // Assert
        Assert.Empty(alternatives);
    }
}
