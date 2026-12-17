using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using DotNetEnv;

namespace Turist.Data;

/// <summary>
/// Fábrica de contexto usada por las herramientas de Entity Framework en tiempo de diseño.
/// </summary>
public class TuristDbContextFactory : IDesignTimeDbContextFactory<TuristDbContext>
{
    /// <summary>
    /// Construye un contexto a partir de la cadena de conexión definida en el archivo <c>.env</c>.
    /// </summary>
    /// <param name="args">Argumentos de línea de comandos; no se utilizan.</param>
    /// <returns>Contexto configurado para el proveedor PostgreSQL.</returns>
    public TuristDbContext CreateDbContext(string[] args)
    {
        // 1. Cargar el archivo .env (Ajusta la ruta si es necesario)
        // Como estamos en Turist.Data, el .env está en la carpeta de la API
        Env.Load("../../.env");

        // 2. Construir la cadena de conexión
        var connectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION")
                               ?? $"Host={Environment.GetEnvironmentVariable("DB_HOST")};Port={Environment.GetEnvironmentVariable("DB_PORT")};Database={Environment.GetEnvironmentVariable("DB_NAME")};Username={Environment.GetEnvironmentVariable("DB_USER")};Password={Environment.GetEnvironmentVariable("DB_PASSWORD")}";

        var optionsBuilder = new DbContextOptionsBuilder<TuristDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new TuristDbContext(optionsBuilder.Options);
    }
}
