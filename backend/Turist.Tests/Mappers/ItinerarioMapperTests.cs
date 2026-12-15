using Turist.Domain.Enums;
using Turist.Domain.Models;
using Turist.Services.Mappers;
using Xunit;

namespace Turist.Tests.Mappers;

public class ItinerarioMapperTests
{
    private static Actividad CrearActividad(
        int id,
        TipoActividad tipo,
        int categoriaId,
        int orden = 1)
    {
        return new Actividad
        {
            ParadaID = id,
            Nombre = $"Actividad {id}",
            CategoriaID = categoriaId,
            Tipo = tipo,
            NivelEsfuerzo = NivelEsfuerzo.Medio
        };
    }

    private static Itinerario CrearItinerario(
        bool conEstadisticas = false,
        bool conValidacion = true)
    {
        var guia = new GuiaTuristico
        {
            UsuarioID = 1,
            Nombre = "Guía 1"
        };
        var visita = CrearActividad(1, TipoActividad.Visita, 1);
        var excursion = CrearActividad(2, TipoActividad.Excursion, 2);
        var atraccion = new Atraccion
        {
            ParadaID = 3,
            Nombre = "Atracción",
            CategoriaID = 1
        };

        var itinerario = new Itinerario
        {
            ItinerarioID = 5,
            Nombre = "Ruta 5",
            FechaCreacion = new DateTime(2026, 1, 1),
            GuiaID = 1,
            Guia = guia,
            Origen = OrigenItinerario.Manual,
            CantidadActividades = conEstadisticas ? 9 : null,
            ProporcionVisitas = conEstadisticas ? 3 : null,
            ProporcionExcursiones = conEstadisticas ? 4 : null,
            ProporcionTalleres = conEstadisticas ? 2 : null,
            CoberturaCategorias = conEstadisticas ? 1 : null,
            ItinerarioParadas =
            [
                new Itinerario_Parada { ItinerarioID = 5, ParadaID = 1, Orden = 1, Parada = visita },
                new Itinerario_Parada { ItinerarioID = 5, ParadaID = 2, Orden = 2, Parada = excursion },
                new Itinerario_Parada { ItinerarioID = 5, ParadaID = 3, Orden = 3, Parada = atraccion }
            ]
        };

        if (conValidacion)
        {
            itinerario.Validaciones =
            [
                new Validacion
                {
                    ValidacionID = 1,
                    Estado = EstadoValidacion.Rechazado,
                    FechaValidacion = new DateTime(2026, 1, 5),
                    Observaciones = "Antigua"
                },
                new Validacion
                {
                    ValidacionID = 2,
                    Estado = EstadoValidacion.Aprobado,
                    FechaValidacion = new DateTime(2026, 1, 10),
                    Observaciones = "Revisado"
                }
            ];
        }

        return itinerario;
    }

    [Fact]
    public void ToResponseDto_ConNull_DevuelveNull()
    {
        // Act
        var resultado = ItinerarioMapper.ToResponseDto(null!);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public void ToResponseDto_ConEstadisticas_UsaLosValoresGuardados()
    {
        // Arrange
        var itinerario = CrearItinerario(conEstadisticas: true);

        // Act
        var dto = ItinerarioMapper.ToResponseDto(itinerario);

        // Assert
        Assert.Equal(5, dto.ItinerarioID);
        Assert.Equal("Ruta 5", dto.Nombre);
        Assert.Equal("Guía 1", dto.NombreGuia);
        Assert.Equal(9, dto.CantidadActividades);
        Assert.Equal(3, dto.ProporcionVisitas);
        Assert.Equal(4, dto.ProporcionExcursiones);
        Assert.Equal(2, dto.ProporcionTalleres);
        Assert.Equal(1, dto.CoberturaCategorias);
    }

    [Fact]
    public void ToResponseDto_SinEstadisticas_CalculaLasDesdeLasActividades()
    {
        // Arrange
        var itinerario = CrearItinerario(conEstadisticas: false);

        // Act
        var dto = ItinerarioMapper.ToResponseDto(itinerario);

        // Assert
        Assert.Equal(2, dto.CantidadActividades);
        Assert.Equal(1, dto.ProporcionVisitas);
        Assert.Equal(1, dto.ProporcionExcursiones);
        Assert.Equal(0, dto.ProporcionTalleres);
        Assert.Equal(2, dto.CoberturaCategorias);
    }

    [Fact]
    public void ToResponseDto_ConValidaciones_UsaLaMasReciente()
    {
        // Arrange
        var itinerario = CrearItinerario(conValidacion: true);

        // Act
        var dto = ItinerarioMapper.ToResponseDto(itinerario);

        // Assert
        Assert.Equal("Aprobado", dto.Estado);
        Assert.Equal("Revisado", dto.Observaciones);
    }

    [Fact]
    public void ToResponseDto_SinValidaciones_DevuelveEnRevision()
    {
        // Arrange
        var itinerario = CrearItinerario(conValidacion: false);

        // Act
        var dto = ItinerarioMapper.ToResponseDto(itinerario);

        // Assert
        Assert.Equal("EnRevision", dto.Estado);
        Assert.Equal("", dto.Observaciones);
    }

    [Fact]
    public void ToResponseDto_ConNombreDeGuiaExplicito_TienePrioridad()
    {
        // Arrange
        var itinerario = CrearItinerario();

        // Act
        var dto = ItinerarioMapper.ToResponseDto(itinerario, "Guía Externo");

        // Assert
        Assert.Equal("Guía Externo", dto.NombreGuia);
    }

    [Fact]
    public void ToResponseDto_SinGuiaNiNombreExplicito_DejaNombreGuiaNull()
    {
        // Arrange
        var itinerario = CrearItinerario();
        itinerario.Guia = null!;

        // Act
        var dto = ItinerarioMapper.ToResponseDto(itinerario);

        // Assert
        Assert.Null(dto.NombreGuia);
    }

    [Fact]
    public void ToMiItinerarioDto_OrdenaLasParadasPorOrden()
    {
        // Arrange
        var primera = CrearActividad(1, TipoActividad.Visita, 1);
        var segunda = CrearActividad(2, TipoActividad.Excursion, 2);
        var itinerario = new Itinerario
        {
            ItinerarioID = 5,
            Nombre = "Ruta 5",
            FechaCreacion = new DateTime(2026, 1, 1),
            GuiaID = 1,
            ItinerarioParadas =
            [
                new Itinerario_Parada { Parada = segunda, Orden = 2 },
                new Itinerario_Parada { Parada = primera, Orden = 1 }
            ]
        };

        // Act
        var dto = ItinerarioMapper.ToMiItinerarioDto(itinerario);

        // Assert
        Assert.Equal([1, 2], dto.Paradas.Select(p => p.Orden));
        Assert.Equal([1, 2], dto.Paradas.Select(p => p.Parada.ParadaID));
    }

    [Fact]
    public void ToMiItinerarioDto_FiltraLasParadasNulas()
    {
        // Arrange
        var valida = CrearActividad(1, TipoActividad.Visita, 1);
        var itinerario = new Itinerario
        {
            ItinerarioID = 5,
            Nombre = "Ruta 5",
            ItinerarioParadas =
            [
                new Itinerario_Parada { Parada = null!, Orden = 1 },
                new Itinerario_Parada { Parada = valida, Orden = 2 }
            ]
        };

        // Act
        var dto = ItinerarioMapper.ToMiItinerarioDto(itinerario);

        // Assert
        var unica = Assert.Single(dto.Paradas);
        Assert.Equal(1, unica.Parada.ParadaID);
        Assert.Equal(2, unica.Orden);
    }

    [Fact]
    public void ToMiItinerarioDto_SinParadas_DevuelveListaVacia()
    {
        // Arrange
        var itinerario = new Itinerario
        {
            ItinerarioID = 5,
            Nombre = "Ruta 5",
            ItinerarioParadas = null!
        };

        // Act
        var dto = ItinerarioMapper.ToMiItinerarioDto(itinerario);

        // Assert
        Assert.Empty(dto.Paradas);
    }
}
