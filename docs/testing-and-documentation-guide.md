# Testing & XML Documentation Guide

This guide is the working plan for raising test coverage and documenting the
backend public API. It is based on the current state of the repository.

---

## 1. Where we are today

| Project | Source files | Public methods (approx.) | Existing tests | Line coverage |
| --- | ---: | ---: | ---: | ---: |
| `Turist.Domain` | 52 | 12 | Domain + graph tests | **70.3 %** |
| `Turist.Data` | 15 | 102 | none | **1.2 %** |
| `Turist.Services` | 90 | 158 | Reportes + Transport | **8.7 %** |
| `Turist.Api` | 16 | 74 | none | not measured |
| `Turist.Tests` | 5 files | — | **72 tests, all green** | **3.4 % overall** |

XML documentation exists in only **4 files**:

- `Turist.Domain/Graph/WeightedGraph.cs`
- `Turist.Data/Repositories/ReporteRepository.cs`
- `Turist.Services/Services/Itinerarios/ItinerarioService.cs` (fachada) y sus
  servicios enfocados en la misma carpeta
- `Turist.Api/Controllers/ItinerariosController.cs`

The goal is not 100 % coverage. The goal is:

1. every behavior that can break the product has a test;
2. every public contract is documented;
3. the build stays green and warning-free.

---

## 2. Definition of done

### Tests

- Every public **service** method has at least:
  - one happy-path test;
  - one test per meaningful branch (`null`, not found, wrong owner/role,
    invalid state, empty collection).
- Every **complex repository query** (joins, grouping, aggregates, ordering)
  has a data-driven integration test.
- Every piece of **pure domain logic** keeps its current coverage or better.
- Tests are:
  - isolated (no shared mutable state, unique in-memory database per test);
  - deterministic (no `Thread.Sleep`, no dependency on the clock/locale);
  - named after the behavior they protect.
- Test project remains fast: target < 30 s for the full suite.

### Documentation

- Every public `class`, `record`, `interface`, `enum` and public member in
  `Turist.Domain`, `Turist.Data`, `Turist.Services` and `Turist.Api` has an XML
  doc comment.
- `GenerateDocumentationFile` is enabled and the build has **0 warnings**.
- Docs explain **contracts**, not implementation details: parameters, return
  values, thrown exceptions, units (km, minutes), nullability and side effects.
- Tests do not need XML docs.

---

## 3. Tooling

Already available:

- **xUnit** + `Microsoft.NET.Test.Sdk`
- **EF Core InMemory** (good for repositories and services)
- **coverlet.collector** (coverage)

Recommended addition:

```bash
dotnet add backend/Turist.Tests/Turist.Tests.csproj package Moq
```

`Moq` keeps service tests short when an interface has many members
(`IItinerarioRepository` has 19). Manual fakes are still fine for small
interfaces and are already used in `TransportServiceTests`.

Limitations to remember:

- EF InMemory does **not** enforce relational behavior (unique indexes, SQL
  translation, `Include` semantics in edge cases). For PostgreSQL-specific
  queries, move those few tests to SQLite in-memory or Testcontainers later.
- Never assert on EF-generated IDs in InMemory; assert on the data you seeded.

### Commands

```bash
# Full suite
dotnet test backend/TravelItinerary.slnx

# One class
dotnet test backend/Turist.Tests/Turist.Tests.csproj \
  --filter "FullyQualifiedName~TransportServiceTests"

# Coverage
dotnet test backend/Turist.Tests/Turist.Tests.csproj \
  --collect:"XPlat Code Coverage" \
  --results-directory /tmp/opencode/coverage

# Build (must stay at 0 warnings)
dotnet build backend/TravelItinerary.slnx
```

---

## 4. Conventions

### Test layout

Mirror the source tree:

```text
Turist.Tests/
  Common/                 # shared helpers and builders
  Domain/
  Data/Repositories/
  Services/
  Api/Controllers/
```

### Naming

```csharp
public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
public async Task CreateAsync_ConDatosValidos_GuardaLaEntidad()
public void HaversineKm_SamePoint_ReturnsZero()
```

- `Método_Escenario_ResultadoEsperado`.
- Use Spanish for domain scenarios if that reads better; keep it consistent per
  file.
- Use `[Theory]` for input matrices instead of copy-pasted `[Fact]`s.
- One logical assertion per test. Multiple `Assert` calls are fine when they
  verify the same behavior.

### Structure

```csharp
[Fact]
public async Task GetByIdAsync_CuandoNoExiste_LanzaExcepcion()
{
    // Arrange
    var repository = new Mock<ICategoriaRepository>();
    repository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Categoria?)null);
    var service = new CategoriaService(repository.Object);

    // Act
    var action = () => service.GetByIdAsync(99);

    // Assert
    await Assert.ThrowsAsync<Exception>(action);
    repository.Verify(r => r.GetByIdAsync(99), Times.Once);
}
```

### Shared infrastructure (create once)

```text
Turist.Tests/Common/
  TuristDbContextFactory.cs   # unique InMemory DB + SaveChanges helper
  TestData.cs                 # builders for Actividad, Atraccion, Itinerario, Visita...
  FakeDistributedCache.cs     # or use MemoryDistributedCache
```

Builders should create valid objects with sensible defaults so each test only
sets what it cares about:

```csharp
var actividad = TestData.Actividad(nombre: "Tour Catedral", esfuerzo: NivelEsfuerzo.Alto);
```

---

## 5. Test plan by layer

### Phase 0 — Infrastructure (do first)

- [ ] Add `Moq` to `Turist.Tests`.
- [ ] Add `Common/TuristDbContextFactory.cs` with a unique DB name per test.
- [ ] Add `Common/TestData.cs` builders.
- [ ] Add `Common/MemoryCacheFactory.cs` for `ReporteService`.
- [ ] Verify `dotnet test` still passes and stays fast.

### Phase 1 — Domain (small gaps; already 70 %)

- [x] `GeodesicCalculator`
- [x] `Weight`
- [x] `WeightedGraph`
- [ ] Add edge cases only if a real risk exists (e.g. `WeightedGraph.GetWeight`
      with missing nodes is already documented as throwing).
- [ ] Do **not** write tests for enums/DTOs/entities with no behavior.

### Phase 2 — Services (highest ROI; currently 8.7 %)

Order by business risk, not by file name:

| Priority | Service | Why | Minimum cases |
| --- | --- | --- | --- |
| 1 | `ItinerarioService` (fachada) + `ItinerarioCrud/Consulta/Asignacion/Generacion/ReemplazoService` | 14 operations split by responsibility (generation + cancellation + assignments + CRUD) | happy path per method, not found, unauthorized guide, invalid stop, cancellation fallback |
| 2 | `ModificacionService` | approval/rejection workflow and state transitions | request, response, invalid state, wrong owner |
| 3 | `ValidacionService` | jefe workflow and itinerary status | create/update, invalid state, not found |
| 4 | `VisitaService` | assignment and duplicate-visit rules | register OK, not assigned, duplicate |
| 5 | `ValoracionService` | score validation and averages | valid score, out-of-range, duplicate |
| 6 | `CriteriosItineraryGenerationStrategy` | filtering + graph ordering | empty catalog, no match, effort/type filter, fallback ordering |
| 7 | `ReporteService` | cache + mapping | each report maps correctly; cache hit/miss |
| 8 | `TransportWebService` | graph + alternatives | **done**; add only regression cases |
| 9 | `GuiaService`, `JefeService`, `TuristaService`, `UsuarioService`, `PaqueteTuristicoService`, `ParadaService`, `GrupoService`, `CategoriaService` | CRUD + simple rules | happy path, not found, duplicate/authorization rules |
| 10 | `TokenService`, `PasswordHelper`, mappers | security and mapping | token claims/expiry, hash/verify, mapping fields |

For every service, map the interface first:

```text
Interface method -> scenarios -> test names -> tests
```

This prevents "test the implementation" and keeps the suite tied to the contract.

### Phase 3 — Data repositories (currently 1.2 %)

Start with the queries that contain real logic:

| Priority | Repository | Focus |
| --- | --- | --- |
| 1 | `ReporteRepository` (313 lines, 8 queries) | grouping, joins, averages, zero-division, empty results |
| 2 | `ItinerarioRepository` (19 methods) | ordered stops, assignments, replacements, turista/guia filters |
| 3 | `ValoracionRepository` | averages and per-itinerary lookups |
| 4 | `VisitaRepository` | duplicate detection, per-turista queries |
| 5 | `PaqueteTuristicoRepository` | guide authorization, category cleanup |
| 6 | Simple CRUD repositories | one shared test class per repo is enough |

Repository test recipe:

```csharp
var context = TuristDbContextFactory.Create();
context.Categorias.Add(new Categoria { CategoriaID = 1, Nombre = "Cultural" });
await context.SaveChangesAsync();

var repository = new CategoriaRepository(context);
var result = await repository.GetAllAsync();

Assert.Single(result);
```

### Phase 4 — API controllers (optional but useful)

Controllers are thin, so either:

- **unit test** them with a mocked service (status codes, role attributes are
  easier to verify with integration tests), or
- **integration test** with `WebApplicationFactory<Program>` and an InMemory
  database override. This is the better long-term option if time allows.

Minimum per controller: success response, not-found response, validation error,
and auth/role behavior.

### Phase 5 — Hardening

- [ ] Add a coverage threshold to CI (start at current values, raise monthly).
- [ ] Add `dotnet test` + `dotnet build` to CI.
- [ ] Keep a small set of smoke tests fast enough for every commit.

---

## 6. XML documentation plan

### Enable documentation generation

Add to `Turist.Domain.csproj`, `Turist.Data.csproj`, `Turist.Services.csproj`
and `Turist.Api.csproj`:

```xml
<PropertyGroup>
  <GenerateDocumentationFile>true</GenerateDocumentationFile>
  <!-- Temporary: remove when the public API is documented -->
  <NoWarn>$(NoWarn);CS1591</NoWarn>
</PropertyGroup>
```

Workflow:

1. Enable the flag with `CS1591` suppressed.
2. Document one project at a time.
3. Remove `CS1591` from `NoWarn` for that project and fix all remaining warnings.
4. Finish with `dotnet build` at 0 warnings.

### What to document first

1. `Turist.Domain/Interfaces/Repositories/*` — the data contracts.
2. `Turist.Services/Interfaces/*` — the application contracts.
3. Public service classes and their public methods.
4. DTOs (`record`/`class`) — summary + `<param>`.
5. Controllers and actions — summary + `<response>` codes.
6. Repositories.
7. Enums and entities only where meaning is not obvious.

### Templates

**Interface**

```csharp
/// <summary>
/// Operaciones de persistencia para las categorías de paradas.
/// </summary>
public interface ICategoriaRepository
{
    /// <summary>
    /// Obtiene todas las categorías registradas.
    /// </summary>
    /// <returns>Colección de categorías; vacía si no hay ninguna.</returns>
    Task<IEnumerable<Categoria>> GetAllAsync();

    /// <summary>
    /// Obtiene una categoría por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la categoría.</param>
    /// <returns>La categoría encontrada o <c>null</c> si no existe.</returns>
    Task<Categoria?> GetByIdAsync(int id);
}
```

**Service method with exceptions**

```csharp
/// <summary>
/// Reemplaza una parada cancelada por la alternativa más cercana del grafo.
/// </summary>
/// <param name="dto">Itinerario, parada cancelada y límites de búsqueda.</param>
/// <returns>El itinerario actualizado y la parada de reemplazo.</returns>
/// <exception cref="KeyNotFoundException">Si el itinerario no existe.</exception>
/// <exception cref="InvalidOperationException">
/// Si la parada no pertenece al itinerario o no hay alternativa disponible.
/// </exception>
public async Task<CancelarParadaRespuestaDto> ReemplazarParadaCanceladaAsync(
    CancelarParadaItinerarioDto dto)
```

**DTO / record**

```csharp
/// <summary>
/// Datos necesarios para crear una categoría.
/// </summary>
/// <param name="Nombre">Nombre visible de la categoría.</param>
public record CategoriaCreateDto(string Nombre);
```

**Controller action**

```csharp
/// <summary>
/// Lista todas las categorías.
/// </summary>
/// <returns>200 con la colección de categorías; 500 si falla el servicio.</returns>
[HttpGet]
public async Task<ActionResult<IEnumerable<CategoriaResponseDto>>> GetAll()
```

### Documentation rules

- Start summaries with a verb: "Obtiene", "Crea", "Valida".
- Document **units** (`km`, `minutes`) and **ranges** (`1..5`).
- Document **side effects** (persists, sends notification, invalidates cache).
- Document **exceptions** actually thrown by the method.
- Document nullable behavior explicitly.
- Do not comment self-explanatory private helpers.
- Do not let docs drift: update the comment in the same commit as the signature.

---

## 7. Workflow for each file

1. Read the interface and the implementation.
2. List the public behaviors and branches on paper.
3. Write the tests (red is fine if you are fixing a bug).
4. Write the XML docs while the contract is fresh.
5. Run the filtered tests, then the full suite, then the build.
6. Commit tests and docs separately when practical:

```text
test(services): cover ItinerarioService cancellation flow
docs(services): document ItinerarioService public API
```

---

## 8. Suggested first sprint

A realistic first slice that gives visibility without boiling the ocean:

1. **Infrastructure**: Moq + `TuristDbContextFactory` + `TestData` builders.
2. **`CategoriaService`**: all 5 methods (template for the other CRUD services).
3. **`VisitaService`**: register/duplicate/not-assigned rules.
4. **`ReporteRepository`**: the 8 report queries with seeded data.
5. **Docs**: `Turist.Services/Interfaces/*` (the public contracts).
6. Re-run coverage and update the baseline table in this guide.

After that, repeat the same pattern for `ItinerarioService` and
`ModificacionService`, which are the two largest sources of business risk.

---

## 9. Progress log (documentation first)

- [x] Document all 13 repository interfaces in `Turist.Domain/Interfaces/Repositories`.
- [x] Document all 17 service interfaces in `Turist.Services/Interfaces`.
- [x] Enable `GenerateDocumentationFile` in `Turist.Domain` and `Turist.Services`
      (with `CS1591` temporarily suppressed).
- [x] Fix `CS1573` in `ItinerarioService.RecalcularMetricasItinerarioAsync`
      (missing `<param>` tags).
- [x] Verify build is warning-free and the 72 tests still pass.
- [x] Document all 16 service implementations in `Turist.Services/Services` using
      `<inheritdoc/>`, class summaries and constructor summaries. `CacheHelper`
      (no interface) has full XML docs. Verified with `-p:NoWarn=`: 0 CS1591
      warnings remain in `Turist.Services/Services`.
- [ ] Document DTOs and request/response records.
- [x] Split `ItinerarioService` (466 lines, 14 methods, 5 responsibilities) into
      five focused services behind a Facade dispatcher in
      `Services/Itinerarios/`, extract DTO mapping into `ItinerarioMapper` and
      `ReporteMapper`, and replace `throw new Exception` with typed exceptions
      (`KeyNotFoundException`, `InvalidOperationException`,
      `UnauthorizedAccessException`) in the touched services; controller catch
      blocks aligned to the new contracts.
- [x] Centralize error handling (Proposal A): add `EntidadNoEncontradaException`
      (404), `ReglaDeNegocioException` (400) and `NoAutorizadoException` (403) in
      `Turist.Services/Exceptions`, replace every `throw new Exception` in the
      services with these typed exceptions, remove all try/catch blocks from the
      14 controllers, and add a global `ExceptionMiddleware`
      (`Turist.Api/Middlewares`) that maps typed exceptions to status codes and
      returns a generic 500 for unexpected failures. Tests updated to assert
      exception propagation (`_PropagaTipo` convention); 5 middleware tests added.
- [x] Extract the duplicated CRUD skeleton into
      `Turist.Services/Services/CrudServiceBase<TEntity, TCreateDto, TResponseDto>`
      (Template Method over the existing `ICrudService<TResponse, TCreate>`):
      the not-found check, the create/update/delete flow and the mapping calls
      live once in the base, while each service only overrides
      `MapearARespuesta`, `CrearEntidad`, `AplicarActualizacion` and optionally
      `MensajeNoEncontrado` / `ValidarCreacionAsync` /
      `ValidarActualizacionAsync`. Added `ICrudRepository<TEntity>` in
      `Turist.Domain/Interfaces/Repositories` (the 10 entity repositories now
      inherit it instead of re-declaring the same five methods). Converted
      services: Categoría, Grupo, Parada, Paquete, Visita, Validación,
      Valoración and Modificación; Guía/Turista/Jefe (their repository returns
      `Usuario` and the services filter by runtime type) and Itinerario
      (enriched queries and side effects) keep their explicit implementations.
- [x] Third SOLID/patterns pass: add `ReporteServiceBase` (Template Method for
      the cache→query→map→store flow, so a new report is declared in one line
      instead of copying the caching boilerplate), extract
      `IItinerarioAsignacionRepository` (ISP: the six N:M collection operations
      leave the 19-method `IItinerarioRepository`, and
      `ItinerarioAsignacionService` now depends only on the two narrow
      interfaces it uses), and de-duplicate `ValoracionService`'s business
      rules into a single `ValidarReglas` helper shared by create, update and
      `ValorarAsync` (unified error message).
- [x] Fourth SOLID pass (Proposal D): split `ReporteRepository` (321 lines, 8
      queries) into four family repositories — `IReporteActividadRepository`,
      `IReporteItinerarioRepository`, `IReporteValoracionRepository` and
      `IReporteComparacionRepository` (2 methods each) — with
      `IReporteRepository` kept as a Composite aggregate that delegates to the
      families, so adding a new report only touches its own family;
      extract the itinerary query clusters into `IItinerarioParadasRepository`
      (4 methods) and `IItinerarioValidacionRepository` (2 methods), trimming
      `IItinerarioRepository` to 7 methods while `ItinerarioRepository`
      implements all four interfaces, so `ItinerarioConsultaService`,
      `ItinerarioReemplazoService`, `ItinerarioCrudService`,
      `ValidacionService` and `TransportWebService` each depend only on the
      narrow interface they actually use; and move
      `ObtenerIdsAutorizadosParaGuiaAsync` from `IPaqueteTuristicoRepository`
      to `IGuiaRepository` (it is a guía authorization query), which lets
      `TuristaService` depend on `IGuiaRepository` instead of the paquete
      repository. Repository tests moved accordingly (4 tests from
      `PaqueteTuristicoRepositoryTests` to `GuiaRepositoryTests`).
- [ ] Document domain models, enums and report records.
- [ ] Document `Turist.Data` and `Turist.Api`, then remove the `CS1591` suppression.
