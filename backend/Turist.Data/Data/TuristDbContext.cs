using Microsoft.EntityFrameworkCore;
using Turist.Domain.Models;

namespace Turist.Data;

/// <summary>
/// Contexto de Entity Framework Core que expone las tablas del dominio turístico.
/// </summary>
public class TuristDbContext : DbContext
{
    /// <summary>
    /// Crea el contexto con las opciones configuradas por el proveedor de base de datos.
    /// </summary>
    /// <param name="options">Opciones de configuración del contexto.</param>
    public TuristDbContext(DbContextOptions<TuristDbContext> options) : base(options) { }

    /// <summary>
    /// Usuarios del sistema en todas sus variantes.
    /// </summary>
    public DbSet<Usuario> Usuarios { get; set; }

    /// <summary>
    /// Usuarios con rol de jefe de operaciones.
    /// </summary>
    public DbSet<JefeOperaciones> JefesOperaciones { get; set; }

    /// <summary>
    /// Usuarios con rol de guía turístico.
    /// </summary>
    public DbSet<GuiaTuristico> GuiasTuristicos { get; set; }

    /// <summary>
    /// Usuarios con rol de turista.
    /// </summary>
    public DbSet<Turista> Turistas { get; set; }

    /// <summary>
    /// Paquetes turísticos ofrecidos.
    /// </summary>
    public DbSet<PaqueteTuristico> PaquetesTuristicos { get; set; }

    /// <summary>
    /// Categorías que clasifican paradas y paquetes.
    /// </summary>
    public DbSet<Categoria> Categorias { get; set; }

    /// <summary>
    /// Grupos de turistas.
    /// </summary>
    public DbSet<Grupo> Grupos { get; set; }

    /// <summary>
    /// Itinerarios generados o creados manualmente.
    /// </summary>
    public DbSet<Itinerario> Itinerarios { get; set; }

    /// <summary>
    /// Paradas de tipo actividad.
    /// </summary>
    public DbSet<Actividad> Actividades { get; set; }

    /// <summary>
    /// Paradas de tipo atracción.
    /// </summary>
    public DbSet<Atraccion> Atracciones { get; set; }

    /// <summary>
    /// Todas las paradas del catálogo.
    /// </summary>
    public DbSet<Parada> Paradas { get; set; }

    /// <summary>
    /// Validaciones de itinerarios realizadas por jefes de operaciones.
    /// </summary>
    public DbSet<Validacion> Validaciones { get; set; }

    /// <summary>
    /// Solicitudes de modificación de itinerarios.
    /// </summary>
    public DbSet<Modificacion> Modificaciones { get; set; }

    /// <summary>
    /// Valoraciones emitidas por los turistas.
    /// </summary>
    public DbSet<Valoracion> Valoraciones { get; set; }

    /// <summary>
    /// Visitas de turistas a las paradas.
    /// </summary>
    public DbSet<Visita> Visitas { get; set; }

    /// <summary>
    /// Relaciones entre guías y paquetes autorizados.
    /// </summary>
    public DbSet<Guia_Paquete> Guia_Paquetes { get; set; }

    /// <summary>
    /// Relaciones entre paquetes y sus categorías.
    /// </summary>
    public DbSet<Paquete_Categoria> Paquete_Categorias { get; set; }

    /// <summary>
    /// Relaciones entre turistas y paquetes contratados.
    /// </summary>
    public DbSet<Turista_Paquete> Turista_Paquetes { get; set; }

    /// <summary>
    /// Relaciones entre itinerarios y turistas asignados.
    /// </summary>
    public DbSet<Itinerario_Turista> Itinerario_Turistas { get; set; }

    /// <summary>
    /// Relaciones entre itinerarios y paquetes.
    /// </summary>
    public DbSet<Itinerario_Paquete> Itinerario_Paquetes { get; set; }

    /// <summary>
    /// Relaciones entre itinerarios y paradas, con su orden.
    /// </summary>
    public DbSet<Itinerario_Parada> Itinerario_Paradas { get; set; }

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Claves primarias
        modelBuilder.Entity<Usuario>().HasKey(u => u.UsuarioID);
        modelBuilder.Entity<PaqueteTuristico>().HasKey(p => p.PaqueteID);
        modelBuilder.Entity<Categoria>().HasKey(c => c.CategoriaID);
        modelBuilder.Entity<Grupo>().HasKey(g => g.GrupoID);
        modelBuilder.Entity<Itinerario>().HasKey(i => i.ItinerarioID);
        modelBuilder.Entity<Validacion>().HasKey(v => v.ValidacionID);
        modelBuilder.Entity<Modificacion>().HasKey(m => m.ModificacionID);
        modelBuilder.Entity<Valoracion>().HasKey(v => v.ValoracionID);
        modelBuilder.Entity<Visita>().HasKey(v => v.VisitaID);
        modelBuilder.Entity<Parada>().HasKey(p => p.ParadaID);

        // Claves primarias compuestas (Tablas intermedias)
        modelBuilder.Entity<Guia_Paquete>().HasKey(gp => new { gp.GuiaID, gp.PaqueteID });
        modelBuilder.Entity<Paquete_Categoria>().HasKey(pc => new { pc.PaqueteID, pc.CategoriaID });
        modelBuilder.Entity<Turista_Paquete>().HasKey(tp => new { tp.TuristaID, tp.PaqueteID });
        modelBuilder.Entity<Itinerario_Turista>().HasKey(it => new { it.ItinerarioID, it.TuristaID });
        modelBuilder.Entity<Itinerario_Paquete>().HasKey(ip => new { ip.ItinerarioID, ip.PaqueteID });
        modelBuilder.Entity<Itinerario_Parada>().HasKey(ip => new { ip.ItinerarioID, ip.ParadaID });


        // Convertir Enums a String en la Base de Datos
        modelBuilder.Entity<Actividad>().Property(a => a.Tipo).HasConversion<string>();
        modelBuilder.Entity<Actividad>().Property(a => a.NivelEsfuerzo).HasConversion<string>();
        modelBuilder.Entity<Itinerario>().Property(i => i.Origen).HasConversion<string>();
        modelBuilder.Entity<Visita>().Property(v => v.Estado).HasConversion<string>();
        modelBuilder.Entity<Validacion>().Property(v => v.Estado).HasConversion<string>();
        modelBuilder.Entity<Modificacion>().Property(m => m.Estado).HasConversion<string>();

        // ==========================================
        // RESTRICCIONES DE UNICIDAD (Evitar duplicados)
        // ==========================================

        // 1. El nombre del Grupo no puede repetirse (ej. no puede haber dos "Familia García")
        modelBuilder.Entity<Grupo>()
            .HasIndex(g => g.Nombre)
            .IsUnique();

        // 2. El nombre de la Categoría no puede repetirse (ej. no puede haber dos "Cultural")
        modelBuilder.Entity<Categoria>()
            .HasIndex(c => c.Nombre)
            .IsUnique();

        // 3. El nombre de la Parada (Atracción/Actividad) no puede repetirse
        modelBuilder.Entity<Parada>()
            .HasIndex(p => p.Nombre)
            .IsUnique();

        // 4. El nombre del Paquete Turístico no puede repetirse
        modelBuilder.Entity<PaqueteTuristico>()
            .HasIndex(p => p.Nombre)
            .IsUnique();

        // 5. El nombre del Itinerario no puede repetirse
        modelBuilder.Entity<Itinerario>()
            .HasIndex(i => i.Nombre)
            .IsUnique();
        // 6. El UserName del Usuario no puede repetirse y es obligatorio
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.UserName)
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.UserName)
            .IsRequired();
    }
}
