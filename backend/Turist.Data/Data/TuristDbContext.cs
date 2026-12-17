using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Turist.Domain.Enums;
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

    /// <summary>Conjunto de usuarios.</summary>
    public DbSet<Usuario> Usuarios { get; set; }
    /// <summary>Conjunto de jefes de operaciones.</summary>
    public DbSet<JefeOperaciones> JefesOperaciones { get; set; }
    /// <summary>Conjunto de guías turísticos.</summary>
    public DbSet<GuiaTuristico> GuiasTuristicos { get; set; }
    /// <summary>Conjunto de turistas.</summary>
    public DbSet<Turista> Turistas { get; set; }
    /// <summary>Conjunto de paquetes turísticos.</summary>
    public DbSet<PaqueteTuristico> PaquetesTuristicos { get; set; }
    /// <summary>Conjunto de categorías.</summary>
    public DbSet<Categoria> Categorias { get; set; }
    /// <summary>Conjunto de grupos.</summary>
    public DbSet<Grupo> Grupos { get; set; }
    /// <summary>Conjunto de itinerarios.</summary>
    public DbSet<Itinerario> Itinerarios { get; set; }
    /// <summary>Conjunto de actividades.</summary>
    public DbSet<Actividad> Actividades { get; set; }
    /// <summary>Conjunto de atracciones.</summary>
    public DbSet<Atraccion> Atracciones { get; set; }
    /// <summary>Conjunto de paradas.</summary>
    public DbSet<Parada> Paradas { get; set; }
    /// <summary>Conjunto de validaciones.</summary>
    public DbSet<Validacion> Validaciones { get; set; }
    /// <summary>Conjunto de modificaciones.</summary>
    public DbSet<Modificacion> Modificaciones { get; set; }
    /// <summary>Conjunto de valoraciones.</summary>
    public DbSet<Valoracion> Valoraciones { get; set; }
    /// <summary>Conjunto de visitas.</summary>
    public DbSet<Visita> Visitas { get; set; }
    /// <summary>Relación guía-paquete.</summary>
    public DbSet<Guia_Paquete> Guia_Paquetes { get; set; }
    /// <summary>Relación paquete-categoría.</summary>
    public DbSet<Paquete_Categoria> Paquete_Categorias { get; set; }
    /// <summary>Relación turista-paquete.</summary>
    public DbSet<Turista_Paquete> Turista_Paquetes { get; set; }
    /// <summary>Relación itinerario-turista.</summary>
    public DbSet<Itinerario_Turista> Itinerario_Turistas { get; set; }
    /// <summary>Relación itinerario-paquete.</summary>
    public DbSet<Itinerario_Paquete> Itinerario_Paquetes { get; set; }
    /// <summary>Relación itinerario-parada.</summary>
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
        modelBuilder.Entity<Itinerario>().Property(i => i.NivelEsfuerzoMaximo).HasConversion<string>();
        modelBuilder.Entity<Visita>().Property(v => v.Estado).HasConversion<string>();
        modelBuilder.Entity<Validacion>().Property(v => v.Estado).HasConversion<string>();
        modelBuilder.Entity<Modificacion>().Property(m => m.Estado).HasConversion<string>();

        // Parámetros originales de generación automática.
        modelBuilder.Entity<Itinerario>()
            .Property(i => i.TiposActividadPermitidos)
            .HasConversion(
                tipos => JsonSerializer.Serialize(tipos, (JsonSerializerOptions?)null),
                json => JsonSerializer.Deserialize<List<TipoActividad>>(
                    json,
                    (JsonSerializerOptions?)null
                ) ?? new List<TipoActividad>()
            );

        // ==========================================
        // RESTRICCIONES DE UNICIDAD (Evitar duplicados)
        // ==========================================

        modelBuilder.Entity<Grupo>()
            .HasIndex(g => g.Nombre)
            .IsUnique();

        modelBuilder.Entity<Categoria>()
            .HasIndex(c => c.Nombre)
            .IsUnique();

        modelBuilder.Entity<Parada>()
            .HasIndex(p => p.Nombre)
            .IsUnique();

        modelBuilder.Entity<PaqueteTuristico>()
            .HasIndex(p => p.Nombre)
            .IsUnique();

        modelBuilder.Entity<Itinerario>()
            .HasIndex(i => i.Nombre)
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.UserName)
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.UserName)
            .IsRequired();
    }
}
