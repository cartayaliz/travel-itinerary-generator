using NSubstitute;
using Turist.Domain.Enums;
using Turist.Domain.Graph;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;
using Turist.Services.Interfaces;
using Turist.Services.Services;
using Xunit;

namespace Turist.Tests.Services;

public class ItinerarioServiceTests
{
    private static GuiaTuristico CrearGuia(int id = 1, string nombre = "Guía 1") =>
        new() { UsuarioID = id, Nombre = nombre, UserName = $"guia{id}" };

    private static Actividad CrearActividad(
        int id,
        string nombre,
        TipoActividad tipo = TipoActividad.Visita,
        int categoriaId = 1,
        double latitud = 0,
        double longitud = 0) =>
        new()
        {
            ParadaID = id,
            Nombre = nombre,
            Tipo = tipo,
            CategoriaID = categoriaId,
            GuiaID = 1,
            Latitud = latitud,
            Longitud = longitud,
            NivelEsfuerzo = NivelEsfuerzo.Medio
        };

    private static Itinerario CrearItinerario(
        int id = 1,
        string nombre = "Ruta 1",
        int guiaId = 1) =>
        new()
        {
            ItinerarioID = id,
            Nombre = nombre,
            GuiaID = guiaId,
            FechaCreacion = new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc),
            Origen = OrigenItinerario.Manual
        };

    private static Itinerario_Parada CrearParadaEnItinerario(
        Itinerario itinerario,
        Parada parada,
        int orden) =>
        new()
        {
            ItinerarioID = itinerario.ItinerarioID,
            Itinerario = itinerario,
            ParadaID = parada.ParadaID,
            Parada = parada,
            Orden = orden
        };

    private static ItinerarioCreateDto Dto(string nombre = "Ruta 1", int guiaId = 1) =>
        new(nombre, OrigenItinerario.Automatico, guiaId, 5, 2, 2, 1, 3);

    private static ItineraryGenerationParametersDto Parametros(int cantidadTotal = 3, int guiaId = 1) =>
        new(cantidadTotal, null, [], 1, guiaId, null, null);

    private sealed record Servicio(
        IItinerarioRepository Itinerarios,
        IGuiaRepository Guias,
        IItineraryGenerationStrategy Estrategia,
        IParadaRepository Paradas,
        ITransportWebService Transporte,
        IValidacionRepository Validacion,
        ItinerarioService Service);

    private static Servicio CrearServicio()
    {
        var itinerarios = Substitute.For<IItinerarioRepository>();
        var guias = Substitute.For<IGuiaRepository>();
        var estrategia = Substitute.For<IItineraryGenerationStrategy>();
        var paradas = Substitute.For<IParadaRepository>();
        var transporte = Substitute.For<ITransportWebService>();
        var validacion = Substitute.For<IValidacionRepository>();

        return new Servicio(
            itinerarios,
            guias,
            estrategia,
            paradas,
            transporte,
            validacion,
            new ItinerarioService(itinerarios, guias, estrategia, paradas, transporte, validacion));
    }

    // ==========================================
    // CRUD y consultas
    // ==========================================

    [Fact]
    public async Task GetAllAsync_MapeaElNombreDelGuiaYEstadoPorDefecto()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetAllAsync().Returns(Task.FromResult<IEnumerable<Itinerario>>(
        [
            CrearItinerario(1, "Ruta 1", 1),
            CrearItinerario(2, "Ruta 2", 2)
        ]));
        s.Guias.GetAllAsync().Returns(Task.FromResult<IEnumerable<Usuario>>(
        [
            CrearGuia(1, "Guía 1")
        ]));

        // Act
        var resultado = (await s.Service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Equal("Guía 1", resultado[0].NombreGuia);
        Assert.All(resultado, i =>
        {
            Assert.Equal("Pendiente", i.Estado);
            Assert.Equal(string.Empty, i.Observaciones);
        });
        Assert.Null(resultado[1].NombreGuia);
    }

    [Fact]
    public async Task GetByGuiaIdAsync_MapeaElNombreDelGuia()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByGuiaIdAsync(1).Returns(Task.FromResult<IEnumerable<Itinerario>>(
        [
            CrearItinerario(1, "Ruta 1", 1)
        ]));
        s.Guias.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(CrearGuia(1, "Guía 1")));

        // Act
        var resultado = (await s.Service.GetByGuiaIdAsync(1)).ToList();

        // Assert
        var unico = Assert.Single(resultado);
        Assert.Equal(1, unico.ItinerarioID);
        Assert.Equal("Guía 1", unico.NombreGuia);
        Assert.Equal("Pendiente", unico.Estado);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoExiste_UsaLaUltimaValidacion()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta 1", 1);
        itinerario.Validaciones =
        [
            new Validacion
            {
                ValidacionID = 1,
                Estado = EstadoValidacion.Rechazado,
                FechaValidacion = new DateTime(2026, 1, 1),
                Observaciones = "Antigua"
            },
            new Validacion
            {
                ValidacionID = 2,
                Estado = EstadoValidacion.Aprobado,
                FechaValidacion = new DateTime(2026, 2, 1),
                Observaciones = "Reciente"
            }
        ];
        s.Itinerarios.GetByIdWithValidacionesAsync(1)
            .Returns(Task.FromResult<Itinerario?>(itinerario));
        s.Guias.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(CrearGuia(1, "Guía 1")));

        // Act
        var resultado = await s.Service.GetByIdAsync(1);

        // Assert
        Assert.Equal("Aprobado", resultado.Estado);
        Assert.Equal("Reciente", resultado.Observaciones);
        Assert.Equal("Guía 1", resultado.NombreGuia);
    }

    [Fact]
    public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.GetByIdAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<Exception>(accion);
        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task CreateAsync_ConDatosValidos_AgregaElItinerario()
    {
        // Arrange
        var s = CrearServicio();
        var antes = DateTime.UtcNow;

        // Act
        await s.Service.CreateAsync(Dto("Nueva Ruta", 4));

        // Assert
        await s.Itinerarios.Received(1).AddAsync(Arg.Is<Itinerario>(i =>
            i.Nombre == "Nueva Ruta" &&
            i.Origen == OrigenItinerario.Automatico &&
            i.GuiaID == 4 &&
            i.CantidadActividades == 5 &&
            i.ProporcionVisitas == 2 &&
            i.ProporcionExcursiones == 2 &&
            i.ProporcionTalleres == 1 &&
            i.CoberturaCategorias == 3 &&
            i.FechaCreacion >= antes && i.FechaCreacion <= DateTime.UtcNow));
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_ActualizaTodosLosCampos()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Antigua", 1);
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(itinerario));

        // Act
        await s.Service.UpdateAsync(1, Dto("Nueva", 7));

        // Assert
        Assert.Equal("Nueva", itinerario.Nombre);
        Assert.Equal(OrigenItinerario.Automatico, itinerario.Origen);
        Assert.Equal(7, itinerario.GuiaID);
        Assert.Equal(5, itinerario.CantidadActividades);
        Assert.Equal(3, itinerario.CoberturaCategorias);
        await s.Itinerarios.Received(1).UpdateAsync(itinerario);
    }

    [Fact]
    public async Task UpdateAsync_CuandoExiste_MarcaElItinerarioComoEditadoYBorraLasValidaciones()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Antigua", 1);
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(itinerario));

        // Act
        await s.Service.UpdateAsync(1, Dto("Nueva", 7));

        // Assert
        Assert.True(itinerario.FueEditadoPorGuia);
        await s.Validacion.Received(1).EliminarValidacionesPorItinerarioIdAsync(1);
        await s.Itinerarios.Received(1).UpdateAsync(itinerario);
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.UpdateAsync(99, Dto());

        // Assert
        var excepcion = await Assert.ThrowsAsync<Exception>(accion);
        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task DeleteAsync_CuandoExiste_EliminaElItinerario()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1);
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(itinerario));

        // Act
        await s.Service.DeleteAsync(1);

        // Assert
        await s.Itinerarios.Received(1).DeleteAsync(itinerario);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.DeleteAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<Exception>(accion);
        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }

    // ==========================================
    // Asignaciones N:M
    // ==========================================

    [Fact]
    public async Task AsignarParadasAsync_CuandoNoExisteElItinerario_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.AsignarParadasAsync(99, [new(1, 1)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<KeyNotFoundException>(accion);
        Assert.Equal("No se encontró el itinerario con ID 99.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarParadasAsync_ConOrdenDuplicado_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        var accion = () => s.Service.AsignarParadasAsync(1, [new(1, 1), new(2, 1)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<InvalidOperationException>(accion);
        Assert.Equal("No se puede asignar el mismo número de orden a dos paradas.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarParadasAsync_ConParadaDuplicada_LanzaExcepcionConLosIds()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        var accion = () => s.Service.AsignarParadasAsync(1, [new(5, 1), new(5, 2)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<InvalidOperationException>(accion);
        Assert.Contains("ParadaID(s) duplicado(s): 5", excepcion.Message);
    }

    [Fact]
    public async Task AsignarParadasAsync_ConDatosValidos_LimpiaYAsignaEnOrden()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        await s.Service.AsignarParadasAsync(1, [new(7, 1), new(8, 2)]);

        // Assert
        await s.Itinerarios.Received(1).LimpiarParadasAsync(1);
        await s.Itinerarios.Received(1).AsignarParadasAsync(Arg.Is<List<Itinerario_Parada>>(lista =>
            lista.Count == 2 &&
            lista[0].ItinerarioID == 1 && lista[0].ParadaID == 7 && lista[0].Orden == 1 &&
            lista[1].ParadaID == 8 && lista[1].Orden == 2));
    }

    [Fact]
    public async Task AsignarPaquetesAsync_CuandoNoExisteElItinerario_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.AsignarPaquetesAsync(99, [new(1)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<Exception>(accion);
        Assert.Equal("Itinerario no encontrado.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarPaquetesAsync_CuandoElGuiaNoEstaAutorizado_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1, guiaId: 3)));
        s.Guias.IsAuthorizedForPackageAsync(3, 8).Returns(false);

        // Act
        var accion = () => s.Service.AsignarPaquetesAsync(1, [new(8)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<Exception>(accion);
        Assert.Equal("El guía con ID 3 no está autorizado para el paquete 8.", excepcion.Message);
        await s.Itinerarios.DidNotReceive().LimpiarPaquetesAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task AsignarPaquetesAsync_ConDatosValidos_LimpiaYAsigna()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1, guiaId: 3)));
        s.Guias.IsAuthorizedForPackageAsync(3, Arg.Any<int>()).Returns(true);

        // Act
        await s.Service.AsignarPaquetesAsync(1, [new(8), new(9)]);

        // Assert
        await s.Itinerarios.Received(1).LimpiarPaquetesAsync(1);
        await s.Itinerarios.Received(1).AsignarPaquetesAsync(Arg.Is<List<Itinerario_Paquete>>(lista =>
            lista.Count == 2 &&
            lista.All(p => p.ItinerarioID == 1) &&
            lista.Select(p => p.PaqueteID).SequenceEqual(new[] { 8, 9 })));
    }

    [Fact]
    public async Task AsignarTuristasAsync_CuandoNoExisteElItinerario_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.AsignarTuristasAsync(99, [new(1, DateTime.UtcNow)]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<KeyNotFoundException>(accion);
        Assert.Equal("No se encontró el itinerario con ID 99.", excepcion.Message);
    }

    [Fact]
    public async Task AsignarTuristasAsync_ConTuristaDuplicado_LanzaExcepcionConLosIds()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));

        // Act
        var accion = () => s.Service.AsignarTuristasAsync(1,
        [
            new(4, DateTime.UtcNow),
            new(4, DateTime.UtcNow)
        ]);

        // Assert
        var excepcion = await Assert.ThrowsAsync<InvalidOperationException>(accion);
        Assert.Contains("TuristaID(s) duplicado(s): 4", excepcion.Message);
    }

    [Fact]
    public async Task AsignarTuristasAsync_ConDatosValidos_LimpiaYAsigna()
    {
        // Arrange
        var s = CrearServicio();
        s.Itinerarios.GetByIdAsync(1).Returns(Task.FromResult<Itinerario?>(CrearItinerario(1)));
        var fecha = new DateTime(2026, 1, 5);

        // Act
        await s.Service.AsignarTuristasAsync(1, [new(4, fecha), new(5, fecha)]);

        // Assert
        await s.Itinerarios.Received(1).LimpiarTuristasAsync(1);
        await s.Itinerarios.Received(1).AsignarTuristasAsync(Arg.Is<List<Itinerario_Turista>>(lista =>
            lista.Count == 2 &&
            lista.All(t => t.ItinerarioID == 1 && t.FechaAsignacion == fecha) &&
            lista.Select(t => t.TuristaID).SequenceEqual(new[] { 4, 5 })));
    }

    // ==========================================
    // Generación automática
    // ==========================================

    [Fact]
    public async Task GenerarItinerarioAutomaticoAsync_ConCantidadInvalida_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.GenerarItinerarioAutomaticoAsync(Parametros(0));

        // Assert
        var excepcion = await Assert.ThrowsAsync<ArgumentException>(accion);
        Assert.Equal("La cantidad total debe ser mayor a cero.", excepcion.Message);
    }

    [Fact]
    public async Task GenerarItinerarioAutomaticoAsync_SinActividades_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();
        s.Estrategia.GenerateAsync(Arg.Any<ItineraryGenerationParametersDto>())
            .Returns(Task.FromResult<IEnumerable<Parada>>([]));

        // Act
        var accion = () => s.Service.GenerarItinerarioAutomaticoAsync(Parametros());

        // Assert
        var excepcion = await Assert.ThrowsAsync<InvalidOperationException>(accion);
        Assert.Equal("No hay actividades que cumplan con los criterios.", excepcion.Message);
    }

    [Fact]
    public async Task GenerarItinerarioAutomaticoAsync_CalculaMetricasYOrdenaLasParadas()
    {
        // Arrange
        var s = CrearServicio();
        var dto = Parametros(3, 2);
        Parada[] seleccion =
        [
            CrearActividad(1, "Visita", TipoActividad.Visita, categoriaId: 1),
            CrearActividad(2, "Excursión", TipoActividad.Excursion, categoriaId: 2),
            CrearActividad(3, "Taller", TipoActividad.Taller, categoriaId: 1)
        ];
        s.Estrategia.GenerateAsync(dto).Returns(Task.FromResult<IEnumerable<Parada>>(seleccion));
        var antes = DateTime.UtcNow;

        // Act
        var resultado = await s.Service.GenerarItinerarioAutomaticoAsync(dto);

        // Assert
        Assert.StartsWith("Itinerario Automático -", resultado.Nombre);
        Assert.Equal(OrigenItinerario.Automatico, resultado.Origen);
        Assert.Equal(2, resultado.GuiaID);
        Assert.Equal(3, resultado.CantidadActividades);
        Assert.Equal(1, resultado.ProporcionVisitas);
        Assert.Equal(1, resultado.ProporcionExcursiones);
        Assert.Equal(1, resultado.ProporcionTalleres);
        Assert.Equal(2, resultado.CoberturaCategorias);
        Assert.Equal([1, 2, 3], resultado.ItinerarioParadas.Select(p => p.Orden));
        Assert.Equal([1, 2, 3], resultado.ItinerarioParadas.Select(p => p.ParadaID));
        Assert.InRange(resultado.FechaCreacion, antes, DateTime.UtcNow);

        await s.Itinerarios.Received(1).AddAsync(Arg.Is<Itinerario>(i =>
            i.ItinerarioParadas.Count == 3 &&
            i.ItinerarioParadas.All(p => ReferenceEquals(p.Itinerario, i))));
    }

    // ==========================================
    // Consultas de itinerarios y paradas
    // ==========================================

    [Fact]
    public async Task GetByTuristaIdAsync_MapeaElItinerarioConSusParadasOrdenadas()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta 1", 1);
        var act1 = CrearActividad(1, "Primera");
        var act2 = CrearActividad(2, "Segunda");
        itinerario.ItinerarioParadas =
        [
            CrearParadaEnItinerario(itinerario, act2, 2),
            CrearParadaEnItinerario(itinerario, act1, 1)
        ];
        s.Itinerarios.GetByTuristaIdWithParadasOrderedAsync(10)
            .Returns(Task.FromResult<IEnumerable<Itinerario>>([itinerario]));

        // Act
        var resultado = (await s.Service.GetByTuristaIdAsync(10)).ToList();

        // Assert
        var unico = Assert.Single(resultado);
        Assert.Equal(1, unico.ItinerarioID);
        Assert.Equal([1, 2], unico.Paradas.Select(p => p.Orden));
        Assert.Equal(["Primera", "Segunda"], unico.Paradas.Select(p => p.Parada.Nombre));
    }

    [Fact]
    public async Task GetParadasAsync_CuandoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.GetParadasAsync(99);

        // Assert
        var excepcion = await Assert.ThrowsAsync<KeyNotFoundException>(accion);
        Assert.Equal("Itinerario con ID 99 no encontrado", excepcion.Message);
    }

    [Fact]
    public async Task GetParadasAsync_DevuelveLasParadasOrdenadasYFiltradas()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1);
        var act1 = CrearActividad(1, "Primera");
        var act2 = CrearActividad(2, "Segunda");
        itinerario.ItinerarioParadas =
        [
            CrearParadaEnItinerario(itinerario, act2, 2),
            CrearParadaEnItinerario(itinerario, act1, 1)
        ];
        s.Itinerarios.GetByIdWithParadasAsync(1).Returns(Task.FromResult<Itinerario?>(itinerario));

        // Act
        var resultado = (await s.Service.GetParadasAsync(1)).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Equal("Primera", resultado[0].Nombre);
        Assert.Equal("Segunda", resultado[1].Nombre);
    }

    // ==========================================
    // Reemplazo de parada cancelada
    // ==========================================

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_CuandoNoExisteElItinerario_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();

        // Act
        var accion = () => s.Service.ReemplazarParadaCanceladaAsync(
            new CancelarParadaItinerarioDto(99, 1));

        // Assert
        var excepcion = await Assert.ThrowsAsync<KeyNotFoundException>(accion);
        Assert.Equal("No se encontró el itinerario 99.", excepcion.Message);
    }

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_CuandoLaParadaNoPertenece_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1);
        var act1 = CrearActividad(1, "Primera");
        itinerario.ItinerarioParadas = [CrearParadaEnItinerario(itinerario, act1, 1)];
        s.Itinerarios.GetByIdWithParadasAsync(1).Returns(Task.FromResult<Itinerario?>(itinerario));

        // Act
        var accion = () => s.Service.ReemplazarParadaCanceladaAsync(
            new CancelarParadaItinerarioDto(1, 99));

        // Assert
        var excepcion = await Assert.ThrowsAsync<InvalidOperationException>(accion);
        Assert.Equal("La parada indicada no pertenece al itinerario.", excepcion.Message);
    }

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_ConAlternativas_UsaLaUltimaPropuesta()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta", 1);
        var act1 = CrearActividad(1, "Primera", categoriaId: 1);
        var cancelada = CrearActividad(2, "Cancelada", TipoActividad.Excursion, categoriaId: 2);
        var act3 = CrearActividad(3, "Tercera", TipoActividad.Taller, categoriaId: 1);
        var reemplazo = CrearActividad(21, "Reemplazo", TipoActividad.Visita, categoriaId: 3);

        var ip1 = CrearParadaEnItinerario(itinerario, act1, 1);
        var ip2 = CrearParadaEnItinerario(itinerario, cancelada, 2);
        var ip3 = CrearParadaEnItinerario(itinerario, act3, 3);
        itinerario.ItinerarioParadas = [ip1, ip2, ip3];

        s.Itinerarios.GetByIdWithParadasAsync(1).Returns(Task.FromResult<Itinerario?>(itinerario));
        s.Transporte.ProposeAlternatives(
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<Weight>(),
                Arg.Any<Func<Parada, bool>>())
            .Returns([20, 21]);
        s.Paradas.GetByIdAsync(1).Returns(Task.FromResult<Parada?>(act1));
        s.Paradas.GetByIdAsync(21).Returns(Task.FromResult<Parada?>(reemplazo));
        s.Paradas.GetByIdAsync(3).Returns(Task.FromResult<Parada?>(act3));
        s.Guias.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(CrearGuia(1, "Guía 1")));

        // Act
        var resultado = await s.Service.ReemplazarParadaCanceladaAsync(
            new CancelarParadaItinerarioDto(1, 2, MaxDistanciaKm: 10, MaxAlternativas: 2));

        // Assert
        Assert.Equal(2, resultado.ParadaCanceladaId);
        Assert.Equal(21, resultado.NuevaParadaId);
        Assert.Equal("Guía 1", resultado.Itinerario.NombreGuia);

        Assert.Equal(3, itinerario.CantidadActividades);
        Assert.Equal(2, itinerario.ProporcionVisitas);
        Assert.Equal(0, itinerario.ProporcionExcursiones);
        Assert.Equal(1, itinerario.ProporcionTalleres);
        Assert.Equal(2, itinerario.CoberturaCategorias);

        await s.Transporte.Received(1).LoadAsync();
        await s.Itinerarios.Received(1).ReemplazarParadaAsync(
            itinerario,
            ip2,
            Arg.Is<Itinerario_Parada>(p => p.ParadaID == 21 && p.Orden == 2));
    }

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_SinAlternativas_UsaLaParadaMasCercana()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta", 1);
        var act1 = CrearActividad(1, "Primera", latitud: 0, longitud: 0);
        var cancelada = CrearActividad(2, "Cancelada", latitud: 0, longitud: 0);
        var act3 = CrearActividad(3, "Tercera", latitud: 0, longitud: 0);
        var cercana = CrearActividad(30, "Cercana", latitud: 0, longitud: 0.001);
        var lejana = CrearActividad(31, "Lejana", latitud: 10, longitud: 10);

        var ip1 = CrearParadaEnItinerario(itinerario, act1, 1);
        var ip2 = CrearParadaEnItinerario(itinerario, cancelada, 2);
        var ip3 = CrearParadaEnItinerario(itinerario, act3, 3);
        itinerario.ItinerarioParadas = [ip1, ip2, ip3];

        s.Itinerarios.GetByIdWithParadasAsync(1).Returns(Task.FromResult<Itinerario?>(itinerario));
        s.Transporte.ProposeAlternatives(
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<Weight>(),
                Arg.Any<Func<Parada, bool>>())
            .Returns([]);
        s.Paradas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
            [cercana, lejana, act1, cancelada]));
        s.Paradas.GetByIdAsync(1).Returns(Task.FromResult<Parada?>(act1));
        s.Paradas.GetByIdAsync(30).Returns(Task.FromResult<Parada?>(cercana));
        s.Paradas.GetByIdAsync(3).Returns(Task.FromResult<Parada?>(act3));
        s.Guias.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(CrearGuia(1)));

        // Act
        var resultado = await s.Service.ReemplazarParadaCanceladaAsync(
            new CancelarParadaItinerarioDto(1, 2));

        // Assert
        Assert.Equal(30, resultado.NuevaParadaId);
        await s.Itinerarios.Received(1).ReemplazarParadaAsync(
            itinerario,
            ip2,
            Arg.Is<Itinerario_Parada>(p => p.ParadaID == 30 && p.Orden == 2));
    }

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_ConParadasEnTransporte_RecalculaSinConsultarElRepositorio()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1, "Ruta", 1);
        var act1 = CrearActividad(1, "Primera", categoriaId: 1);
        var cancelada = CrearActividad(2, "Cancelada", TipoActividad.Excursion, categoriaId: 2);
        var act3 = CrearActividad(3, "Tercera", TipoActividad.Taller, categoriaId: 1);

        itinerario.ItinerarioParadas =
        [
            CrearParadaEnItinerario(itinerario, act1, 1),
            CrearParadaEnItinerario(itinerario, cancelada, 2),
            CrearParadaEnItinerario(itinerario, act3, 3)
        ];

        s.Itinerarios.GetByIdWithParadasAsync(1).Returns(Task.FromResult<Itinerario?>(itinerario));
        s.Transporte.ProposeAlternatives(
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<Weight>(),
                Arg.Any<Func<Parada, bool>>())
            .Returns([21]);
        s.Transporte.TryGetParada(Arg.Any<int>(), out Arg.Any<Parada>())
            .Returns(call =>
            {
                call[1] = act1;
                return true;
            });
        s.Guias.GetByIdAsync(1).Returns(Task.FromResult<Usuario?>(CrearGuia(1, "Guía 1")));

        // Act
        var resultado = await s.Service.ReemplazarParadaCanceladaAsync(
            new CancelarParadaItinerarioDto(1, 2));

        // Assert
        Assert.Equal(21, resultado.NuevaParadaId);
        Assert.Equal(3, itinerario.CantidadActividades);
        Assert.Equal(3, itinerario.ProporcionVisitas);
        Assert.Equal(0, itinerario.ProporcionExcursiones);
        Assert.Equal(0, itinerario.ProporcionTalleres);
        Assert.Equal(1, itinerario.CoberturaCategorias);
        await s.Paradas.DidNotReceive().GetByIdAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task ReemplazarParadaCanceladaAsync_SinCandidatas_LanzaExcepcion()
    {
        // Arrange
        var s = CrearServicio();
        var itinerario = CrearItinerario(1);
        var act1 = CrearActividad(1, "Primera");
        var cancelada = CrearActividad(2, "Cancelada");
        var act3 = CrearActividad(3, "Tercera");
        itinerario.ItinerarioParadas =
        [
            CrearParadaEnItinerario(itinerario, act1, 1),
            CrearParadaEnItinerario(itinerario, cancelada, 2),
            CrearParadaEnItinerario(itinerario, act3, 3)
        ];

        s.Itinerarios.GetByIdWithParadasAsync(1).Returns(Task.FromResult<Itinerario?>(itinerario));
        s.Transporte.ProposeAlternatives(
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<Weight>(),
                Arg.Any<Func<Parada, bool>>())
            .Returns([]);
        s.Paradas.GetAllAsync().Returns(Task.FromResult<IEnumerable<Parada>>(
            [act1, cancelada, act3]));

        // Act
        var accion = () => s.Service.ReemplazarParadaCanceladaAsync(
            new CancelarParadaItinerarioDto(1, 2));

        // Assert
        var excepcion = await Assert.ThrowsAsync<InvalidOperationException>(accion);
        Assert.Equal(
            "No se encontró ninguna parada alternativa disponible para reemplazar la cancelada.",
            excepcion.Message);
    }
}
