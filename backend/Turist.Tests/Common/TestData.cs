using Turist.Data;
using Turist.Domain.Enums;
using Turist.Domain.Models;

namespace Turist.Tests.Common;

/// <summary>
/// Datos de prueba compartidos por los tests de repositorios.
/// </summary>
public static class TestData
{
    /// <summary>
    /// Crea un contexto InMemory con un conjunto de datos completo:
    /// paquetes, itinerarios automáticos y manuales, actividades, atracciones,
    /// guías, jefes, turistas, visitas, valoraciones, validaciones y modificaciones.
    /// </summary>
    public static async Task<TuristDbContext> CreateSeededContextAsync()
    {
        var context = TestDbContextFactory.Create();

        var catCultural = new Categoria { CategoriaID = 1, Nombre = "Cultural" };
        var catAventura = new Categoria { CategoriaID = 2, Nombre = "Aventura" };
        context.Categorias.AddRange(catCultural, catAventura);

        var grupo = new Grupo { GrupoID = 1, Nombre = "Familia" };
        context.Grupos.Add(grupo);

        var guia = new GuiaTuristico
        {
            UsuarioID = 1,
            Nombre = "Guía 1",
            UserName = "guia1",
            Especialidad = "General"
        };
        var jefe = new JefeOperaciones
        {
            UsuarioID = 2,
            Nombre = "Jefe 1",
            UserName = "jefe1"
        };
        var turista1 = new Turista
        {
            UsuarioID = 10,
            Nombre = "Ana",
            UserName = "ana",
            Edad = 30,
            GrupoID = 1,
            Grupo = grupo
        };
        var turista2 = new Turista
        {
            UsuarioID = 11,
            Nombre = "Luis",
            UserName = "luis",
            Edad = 28,
            GrupoID = 1,
            Grupo = grupo
        };
        context.Usuarios.AddRange(guia, jefe, turista1, turista2);

        var act1 = new Actividad
        {
            ParadaID = 1,
            Nombre = "Tour Catedral",
            CategoriaID = 1,
            GuiaID = 1,
            NivelEsfuerzo = NivelEsfuerzo.Medio,
            Categoria = catCultural,
            Guia = guia
        };
        var act2 = new Actividad
        {
            ParadaID = 2,
            Nombre = "Escalada",
            CategoriaID = 2,
            GuiaID = 1,
            NivelEsfuerzo = NivelEsfuerzo.Alto,
            Categoria = catAventura,
            Guia = guia
        };
        var atraccion = new Atraccion
        {
            ParadaID = 3,
            Nombre = "Estatua",
            CategoriaID = 1,
            GuiaID = 1,
            Categoria = catCultural,
            Guia = guia
        };
        context.Paradas.AddRange(act1, act2, atraccion);

        var paquete1 = new PaqueteTuristico { PaqueteID = 1, Nombre = "Pack 1", Destino = "La Habana" };
        var paquete2 = new PaqueteTuristico { PaqueteID = 2, Nombre = "Pack 2", Destino = "Viñales" };
        context.PaquetesTuristicos.AddRange(paquete1, paquete2);

        var itin1 = new Itinerario
        {
            ItinerarioID = 1,
            Nombre = "Ruta Automática 1",
            GuiaID = 1,
            Guia = guia,
            Origen = OrigenItinerario.Automatico,
            CantidadActividades = 2,
            ProporcionVisitas = 50,
            ProporcionExcursiones = 50,
            ProporcionTalleres = 0,
            CoberturaCategorias = 100
        };
        var itin2 = new Itinerario
        {
            ItinerarioID = 2,
            Nombre = "Ruta Manual 2",
            GuiaID = 1,
            Guia = guia,
            Origen = OrigenItinerario.Manual
        };
        var itin3 = new Itinerario
        {
            ItinerarioID = 3,
            Nombre = "Ruta Automática 3",
            GuiaID = 1,
            Guia = guia,
            Origen = OrigenItinerario.Automatico
        };
        context.Itinerarios.AddRange(itin1, itin2, itin3);

        context.Itinerario_Paquetes.AddRange(
            new Itinerario_Paquete { ItinerarioID = 1, PaqueteID = 1, Itinerario = itin1, Paquete = paquete1 },
            new Itinerario_Paquete { ItinerarioID = 2, PaqueteID = 1, Itinerario = itin2, Paquete = paquete1 },
            new Itinerario_Paquete { ItinerarioID = 3, PaqueteID = 2, Itinerario = itin3, Paquete = paquete2 });

        var ip11 = new Itinerario_Parada { ItinerarioID = 1, ParadaID = 1, Orden = 1, Itinerario = itin1, Parada = act1 };
        var ip12 = new Itinerario_Parada { ItinerarioID = 1, ParadaID = 2, Orden = 2, Itinerario = itin1, Parada = act2 };
        var ip21 = new Itinerario_Parada { ItinerarioID = 2, ParadaID = 1, Orden = 1, Itinerario = itin2, Parada = act1 };
        var ip23 = new Itinerario_Parada { ItinerarioID = 2, ParadaID = 3, Orden = 2, Itinerario = itin2, Parada = atraccion };
        var ip31 = new Itinerario_Parada { ItinerarioID = 3, ParadaID = 1, Orden = 1, Itinerario = itin3, Parada = act1 };
        context.Itinerario_Paradas.AddRange(ip11, ip12, ip21, ip23, ip31);

        context.Validaciones.AddRange(
            new Validacion
            {
                ValidacionID = 1,
                ItinerarioID = 1,
                JefeID = 2,
                Estado = EstadoValidacion.Aprobado,
                FechaValidacion = new DateTime(2026, 1, 10),
                Observaciones = "Todo correcto",
                Itinerario = itin1,
                Jefe = jefe
            },
            new Validacion
            {
                ValidacionID = 2,
                ItinerarioID = 2,
                JefeID = 2,
                Estado = EstadoValidacion.Rechazado,
                FechaValidacion = new DateTime(2026, 1, 11),
                Observaciones = "Falta información",
                Itinerario = itin2,
                Jefe = jefe
            });

        var visita1 = new Visita
        {
            VisitaID = 1,
            ItinerarioID = 1,
            TuristaID = 10,
            ParadaID = 1,
            Estado = EstadoVisita.Completada,
            Fecha = new DateTime(2026, 1, 12, 9, 0, 0, DateTimeKind.Utc),
            Itinerario = itin1,
            Turista = turista1,
            Parada = act1
        };
        var visita2 = new Visita
        {
            VisitaID = 2,
            ItinerarioID = 1,
            TuristaID = 10,
            ParadaID = 2,
            Estado = EstadoVisita.Abandonada,
            Fecha = new DateTime(2026, 1, 12, 11, 0, 0, DateTimeKind.Utc),
            Itinerario = itin1,
            Turista = turista1,
            Parada = act2
        };
        var visita3 = new Visita
        {
            VisitaID = 3,
            ItinerarioID = 1,
            TuristaID = 11,
            ParadaID = 1,
            Estado = EstadoVisita.Completada,
            Fecha = new DateTime(2026, 1, 12, 10, 0, 0, DateTimeKind.Utc),
            Itinerario = itin1,
            Turista = turista2,
            Parada = act1
        };
        context.Visitas.AddRange(visita1, visita2, visita3);

        context.Valoraciones.AddRange(
            new Valoracion
            {
                ValoracionID = 1,
                Puntuacion = 5,
                TuristaID = 10,
                ItinerarioID = 1,
                VisitaID = 1,
                Fecha = new DateTime(2026, 1, 12, 12, 0, 0, DateTimeKind.Utc),
                Visita = visita1,
                Turista = turista1,
                Itinerario = itin1
            },
            new Valoracion
            {
                ValoracionID = 2,
                Puntuacion = 3,
                TuristaID = 10,
                ItinerarioID = 1,
                VisitaID = 2,
                Fecha = new DateTime(2026, 1, 12, 12, 5, 0, DateTimeKind.Utc),
                Visita = visita2,
                Turista = turista1,
                Itinerario = itin1
            },
            new Valoracion
            {
                ValoracionID = 3,
                Puntuacion = 4,
                TuristaID = 11,
                ItinerarioID = 1,
                VisitaID = 3,
                Fecha = new DateTime(2026, 1, 12, 12, 10, 0, DateTimeKind.Utc),
                Visita = visita3,
                Turista = turista2,
                Itinerario = itin1
            });

        context.Modificaciones.Add(new Modificacion
        {
            ModificacionID = 1,
            ItinerarioID = 1,
            TuristaID = 10,
            Estado = EstadoModificacion.Pendiente,
            FechaSolicitud = new DateTime(2026, 1, 13),
            Itinerario = itin1,
            Turista = turista1
        });

        context.Itinerario_Turistas.AddRange(
            new Itinerario_Turista
            {
                ItinerarioID = 1,
                TuristaID = 10,
                FechaAsignacion = new DateTime(2026, 1, 5),
                Itinerario = itin1,
                Turista = turista1
            },
            new Itinerario_Turista
            {
                ItinerarioID = 1,
                TuristaID = 11,
                FechaAsignacion = new DateTime(2026, 1, 5),
                Itinerario = itin1,
                Turista = turista2
            });

        await context.SaveChangesAsync();
        return context;
    }
}
