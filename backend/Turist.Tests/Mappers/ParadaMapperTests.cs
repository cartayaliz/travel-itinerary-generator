using Turist.Domain.Enums;
using Turist.Domain.Models;
using Turist.Services.DTOs.Parada;
using Turist.Services.Mappers;
using Xunit;

namespace Turist.Tests.Mappers;

public class ParadaMapperTests
{
    private sealed class ParadaDesconocida : Parada
    {
    }

    private static ParadaCreateDto CrearDto(
        TipoParada tipo,
        string? tipoActividad = null,
        string? nivelEsfuerzo = null)
    {
        return tipo == TipoParada.Atraccion
            ? new ParadaCreateDto(
                "Estatua", 23.1, -82.4, 1, 1, tipo,
                new TimeOnly(8, 0), new TimeOnly(18, 0),
                null, null, null, null)
            : new ParadaCreateDto(
                "Tour", 23.1, -82.4, 1, 1, tipo,
                null, null,
                tipoActividad, nivelEsfuerzo, new TimeOnly(9, 0), 90);
    }

    [Fact]
    public void ToDto_ConAtraccion_MapeaSusCampos()
    {
        // Arrange
        var atraccion = new Atraccion
        {
            ParadaID = 1,
            Nombre = "Estatua",
            Latitud = 23.1,
            Longitud = -82.4,
            CategoriaID = 2,
            GuiaID = 3,
            HorarioApertura = new TimeOnly(8, 0),
            HorarioCierre = new TimeOnly(18, 0)
        };

        // Act
        var dto = atraccion.ToDto();

        // Assert
        Assert.Equal(1, dto.ParadaID);
        Assert.Equal(TipoParada.Atraccion, dto.TipoParada);
        Assert.Equal(new TimeOnly(8, 0), dto.HorarioApertura);
        Assert.Equal(new TimeOnly(18, 0), dto.HorarioCierre);
        Assert.Null(dto.TipoActividad);
        Assert.Null(dto.NivelEsfuerzo);
        Assert.Null(dto.HoraInicio);
        Assert.Null(dto.DuracionMinutos);
    }

    [Fact]
    public void ToDto_ConActividad_MapeaSusCamposEspecificos()
    {
        // Arrange
        var actividad = new Actividad
        {
            ParadaID = 2,
            Nombre = "Excursión",
            Latitud = 23.1,
            Longitud = -82.4,
            CategoriaID = 2,
            GuiaID = 3,
            Tipo = TipoActividad.Excursion,
            NivelEsfuerzo = NivelEsfuerzo.Alto,
            HoraInicio = new TimeOnly(10, 30),
            DuracionMinutos = 120
        };

        // Act
        var dto = actividad.ToDto();

        // Assert
        Assert.Equal(TipoParada.Actividad, dto.TipoParada);
        Assert.Equal("Excursion", dto.TipoActividad);
        Assert.Equal("Alto", dto.NivelEsfuerzo);
        Assert.Equal(new TimeOnly(10, 30), dto.HoraInicio);
        Assert.Equal(120, dto.DuracionMinutos);
        Assert.Null(dto.HorarioApertura);
        Assert.Null(dto.HorarioCierre);
    }

    [Fact]
    public void ToDto_ConTipoDesconocido_LanzaArgumentException()
    {
        // Arrange
        var parada = new ParadaDesconocida { Nombre = "Desconocida" };

        // Act
        var accion = () => parada.ToDto();

        // Assert
        var excepcion = Assert.Throws<ArgumentException>(accion);
        Assert.Contains("Tipo de parada no reconocido", excepcion.Message);
    }

    [Fact]
    public void ToEntity_ConAtraccion_CreaUnaAtraccion()
    {
        // Arrange
        var dto = CrearDto(TipoParada.Atraccion);

        // Act
        var entidad = dto.ToEntity();

        // Assert
        var atraccion = Assert.IsType<Atraccion>(entidad);
        Assert.Equal("Estatua", atraccion.Nombre);
        Assert.Equal(new TimeOnly(8, 0), atraccion.HorarioApertura);
        Assert.Equal(new TimeOnly(18, 0), atraccion.HorarioCierre);
    }

    [Fact]
    public void ToEntity_ConActividad_CreaUnaActividadConLosValoresIndicados()
    {
        // Arrange
        var dto = CrearDto(TipoParada.Actividad, "Taller", "Medio");

        // Act
        var entidad = dto.ToEntity();

        // Assert
        var actividad = Assert.IsType<Actividad>(entidad);
        Assert.Equal(TipoActividad.Taller, actividad.Tipo);
        Assert.Equal(NivelEsfuerzo.Medio, actividad.NivelEsfuerzo);
        Assert.Equal(new TimeOnly(9, 0), actividad.HoraInicio);
        Assert.Equal(90, actividad.DuracionMinutos);
    }

    [Fact]
    public void ToEntity_ConActividadSinOpcionales_UsaLosValoresPorDefecto()
    {
        // Arrange
        var dto = new ParadaCreateDto(
            "Actividad", 23.1, -82.4, 1, 1, TipoParada.Actividad,
            null, null, null, null, null, null);

        // Act
        var entidad = dto.ToEntity();

        // Assert
        var actividad = Assert.IsType<Actividad>(entidad);
        Assert.Equal(TipoActividad.Visita, actividad.Tipo);
        Assert.Equal(NivelEsfuerzo.Bajo, actividad.NivelEsfuerzo);
        Assert.Equal(TimeOnly.MinValue, actividad.HoraInicio);
        Assert.Equal(60, actividad.DuracionMinutos);
    }

    [Fact]
    public void ToEntity_ConTipoNoSoportado_LanzaArgumentException()
    {
        // Arrange
        var dto = CrearDto((TipoParada)99);

        // Act
        var accion = () => dto.ToEntity();

        // Assert
        Assert.Throws<ArgumentException>(accion);
    }

    [Fact]
    public void UpdateEntity_ConAtraccion_ActualizaSusCampos()
    {
        // Arrange
        var atraccion = new Atraccion
        {
            Nombre = "Vieja",
            HorarioApertura = new TimeOnly(8, 0),
            HorarioCierre = new TimeOnly(18, 0)
        };
        var dto = CrearDto(TipoParada.Atraccion);

        // Act
        dto.UpdateEntity(atraccion);

        // Assert
        Assert.Equal("Estatua", atraccion.Nombre);
        Assert.Equal(23.1, atraccion.Latitud);
        Assert.Equal(-82.4, atraccion.Longitud);
        Assert.Equal(1, atraccion.CategoriaID);
        Assert.Equal(1, atraccion.GuiaID);
        Assert.Equal(new TimeOnly(8, 0), atraccion.HorarioApertura);
        Assert.Equal(new TimeOnly(18, 0), atraccion.HorarioCierre);
    }

    [Fact]
    public void UpdateEntity_ConActividad_ActualizaSusCamposEspecificos()
    {
        // Arrange
        var actividad = new Actividad
        {
            Nombre = "Vieja",
            Tipo = TipoActividad.Visita,
            NivelEsfuerzo = NivelEsfuerzo.Bajo,
            HoraInicio = new TimeOnly(8, 0),
            DuracionMinutos = 30
        };
        var dto = CrearDto(TipoParada.Actividad, "Excursion", "Alto");

        // Act
        dto.UpdateEntity(actividad);

        // Assert
        Assert.Equal("Tour", actividad.Nombre);
        Assert.Equal(TipoActividad.Excursion, actividad.Tipo);
        Assert.Equal(NivelEsfuerzo.Alto, actividad.NivelEsfuerzo);
        Assert.Equal(new TimeOnly(9, 0), actividad.HoraInicio);
        Assert.Equal(90, actividad.DuracionMinutos);
    }
}
