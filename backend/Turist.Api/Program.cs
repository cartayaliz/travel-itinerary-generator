using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using Turist.Data;
using Turist.Data.Repositories;
using Turist.Domain.Interfaces.Repositories;
using Turist.Api.Middlewares;
using Turist.Services.Interfaces;
using Turist.Services.Interfaces.Grupos;
using Turist.Services.Interfaces.Itinerarios;
using Turist.Services.Security;
using Turist.Services.Services;
using Turist.Services.Services.Grupos;
using Turist.Services.Services.Itinerarios;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

// Carga las variables del archivo .env antes de configurar la aplicación.
DotNetEnv.Env.Load("../../.env");

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de caché
// Las variables de entorno (cargadas desde .env) tienen prioridad sobre appsettings.
var cacheEnabledTexto =
    Environment.GetEnvironmentVariable("CACHE_ENABLED")
    ?? builder.Configuration[$"{ReporteCacheOptions.SectionName}:Enabled"];
var cacheHabilitada = bool.TryParse(cacheEnabledTexto, out var habilitada)
    ? habilitada
    : true;

builder.Services.Configure<ReporteCacheOptions>(opciones =>
{
    builder.Configuration.GetSection(ReporteCacheOptions.SectionName).Bind(opciones);
    opciones.Enabled = cacheHabilitada;
});

var redisConnection = Environment.GetEnvironmentVariable("REDIS_CONNECTION");
var redisConfigurado = !string.IsNullOrWhiteSpace(redisConnection);

// Redis es opcional: si la caché está deshabilitada o no hay conexión configurada,
// se usa una caché en memoria para que la API pueda arrancar igual.
if (cacheHabilitada && redisConfigurado)
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = redisConnection;
        options.InstanceName = "turist:";
    });
}
else
{
    builder.Services.AddDistributedMemoryCache();
}

// 2. Configuración de la base de datos
var connectionString =
    Environment.GetEnvironmentVariable("POSTGRES_CONNECTION")
    ?? $"Host={Environment.GetEnvironmentVariable("DB_HOST")};" +
       $"Port={Environment.GetEnvironmentVariable("DB_PORT")};" +
       $"Database={Environment.GetEnvironmentVariable("DB_NAME")};" +
       $"Username={Environment.GetEnvironmentVariable("DB_USER")};" +
       $"Password={Environment.GetEnvironmentVariable("DB_PASSWORD")}";

builder.Services.AddDbContext<TuristDbContext>(options =>
    options.UseNpgsql(connectionString));

// 3. Configuración JWT
var jwtKey =
    builder.Configuration["Jwt:Key"]
    ?? Environment.GetEnvironmentVariable("JWT_KEY");

var jwtIssuer =
    builder.Configuration["Jwt:Issuer"]
    ?? Environment.GetEnvironmentVariable("JWT_ISSUER");

var jwtAudience =
    builder.Configuration["Jwt:Audience"]
    ?? Environment.GetEnvironmentVariable("JWT_AUDIENCE");

// La aplicación no debe arrancar con una configuración JWT incompleta.
if (string.IsNullOrWhiteSpace(jwtKey)
    || string.IsNullOrWhiteSpace(jwtIssuer)
    || string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "La configuración JWT está incompleta. " +
        "Verifica Jwt:Key, Jwt:Issuer y Jwt:Audience."
    );
}

// HS256 requiere una clave de al menos 256 bits.
if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "La clave JWT debe contener al menos 32 bytes."
    );
}

var signingKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(jwtKey)
);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,

            RoleClaimType = System.Security.Claims.ClaimTypes.Role
        };
    });

// 4. Política de autorización predeterminada.
// Toda ruta requiere un usuario autenticado,
// salvo que el endpoint declare [AllowAnonymous].
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// 5. Registro de repositorios
builder.Services.AddScoped<IParadaRepository, ParadaRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IPaqueteTuristicoRepository, PaqueteTuristicoRepository>();
builder.Services.AddScoped<IItinerarioRepository, ItinerarioRepository>();
builder.Services.AddScoped<IItinerarioAsignacionRepository, ItinerarioRepository>();
builder.Services.AddScoped<IItinerarioParadasRepository, ItinerarioRepository>();
builder.Services.AddScoped<IItinerarioValidacionRepository, ItinerarioRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IGrupoRepository, GrupoRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IVisitaRepository, VisitaRepository>();
builder.Services.AddScoped<IModificacionRepository, ModificacionRepository>();
builder.Services.AddScoped<IValidacionRepository, ValidacionRepository>();
builder.Services.AddScoped<IValoracionRepository, ValoracionRepository>();
builder.Services.AddScoped<ITuristaRepository, TuristaRepository>();
builder.Services.AddScoped<IGuiaRepository, GuiaRepository>();
builder.Services.AddScoped<IReporteRepository>(sp => new ReporteRepository(
    sp.GetRequiredService<IReporteActividadRepository>(),
    sp.GetRequiredService<IReporteItinerarioRepository>(),
    sp.GetRequiredService<IReporteValoracionRepository>(),
    sp.GetRequiredService<IReporteComparacionRepository>()));
builder.Services.AddScoped<IReporteActividadRepository, ReporteActividadRepository>();
builder.Services.AddScoped<IReporteItinerarioRepository, ReporteItinerarioRepository>();
builder.Services.AddScoped<IReporteValoracionRepository, ReporteValoracionRepository>();
builder.Services.AddScoped<IReporteComparacionRepository, ReporteComparacionRepository>();

// 6. Registro de servicios
builder.Services.AddScoped<IParadaService, ParadaService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IGrupoCrudService, GrupoCrudService>();
builder.Services.AddScoped<IGrupoMembresiaService, GrupoMembresiaService>();
builder.Services.AddScoped<IGrupoService, GrupoService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ITuristaService, TuristaService>();
builder.Services.AddScoped<IGuiaService, GuiaService>();
builder.Services.AddScoped<IJefeService, JefeService>();
builder.Services.AddScoped<IPaqueteTuristicoService, PaqueteTuristicoService>();
builder.Services.AddScoped<IItinerarioCrudService, ItinerarioCrudService>();
builder.Services.AddScoped<IItinerarioConsultaService, ItinerarioConsultaService>();
builder.Services.AddScoped<IItinerarioAsignacionService, ItinerarioAsignacionService>();
builder.Services.AddScoped<IItinerarioGeneracionService, ItinerarioGeneracionService>();
builder.Services.AddScoped<IItinerarioReemplazoService, ItinerarioReemplazoService>();
builder.Services.AddScoped<IItinerarioService, ItinerarioService>();
builder.Services.AddScoped<IVisitaService, VisitaService>();
builder.Services.AddScoped<IModificacionService, ModificacionService>();
builder.Services.AddScoped<IValidacionService, ValidacionService>();
builder.Services.AddScoped<IValoracionService, ValoracionService>();
builder.Services.AddScoped<IItineraryGenerationStrategy, CriteriosItineraryGenerationStrategy>();
builder.Services.AddScoped<IReporteService, ReporteService>();
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddScoped<ITransportWebService>(sp =>
{
    var itinerarioRepo = sp.GetRequiredService<IItinerarioParadasRepository>();
    var paradaRepo = sp.GetRequiredService<IParadaRepository>();
    var configuration = sp.GetRequiredService<IConfiguration>();

    double closeRadiusKm =
        configuration.GetValue<double?>("TransportGraph:CloseRadiusKm")
        ?? 5.0;

    return new TransportWebService(
        itinerarioRepo,
        paradaRepo,
        closeRadiusKm
    );
});

// 7. CORS para el frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// 8. Controladores y OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddRateLimiter(o =>
 {
     o.RejectionStatusCode = 429;
     o.AddFixedWindowLimiter("login", l => { l.PermitLimit = 5; l.Window = TimeSpan.FromMinutes(1); });
 });
var app = builder.Build();

// 9. Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    // La documentación puede consultarse sin iniciar sesión en desarrollo.
    app.MapOpenApi().AllowAnonymous();
}

app.UseCors("AllowFrontend");
app.UseRateLimiter();
// Los errores de negocio se traducen a HTTP una sola vez aquí (patrón de mapeo
// de excepciones); los controladores no necesitan bloques try/catch.
app.UseMiddleware<ExceptionMiddleware>();

// La autenticación debe ejecutarse antes de la autorización.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
