# Travel Itinerary Generator

Sistema web para la **gestión y generación automática de itinerarios turísticos**: los guías construyen recorridos parametrizados, los turistas los consultan y valoran, y el jefe de operaciones los valida y analiza mediante reportes.

## Funcionalidades por rol

| Rol | Qué puede hacer |
|---|---|
| **Turista** (registro en `/register`) | Consultar su itinerario asignado, valorar visitas y solicitar modificaciones. |
| **Guía Turístico** | Crear actividades y atracciones, generar itinerarios (automáticos o manuales), asignar paquetes, turistas y paradas, responder solicitudes de modificación y exportar listados a PDF. |
| **Jefe de Operaciones** | Crear itinerarios y paquetes, autorizar guías por paquete, validar/aprobar/rechazar itinerarios, reemplazar paradas canceladas por alternativas cercanas y consultar los reportes RF-01…RF-06. |
| **Administrador** | Provisionar cuentas de jefes y guías (credenciales en `.env`). |

Flujos cubiertos: definición y asignación de datos, modificación turista → guía, re-enrutamiento de paradas con grafo geodésico (Haversine + Dijkstra), validación con observaciones, registro de visitas y valoraciones, y **exportación de reportes a PDF** en local.

## Stack tecnológico

- **Backend:** .NET 10, Entity Framework Core 10, PostgreSQL 17, Redis 7 (caché de reportes), autenticación JWT y BCrypt.
- **Frontend:** React 19 + Vite, React Router 7, Recharts (gráficas), jsPDF + html2canvas (exportación a PDF).
- **Infraestructura:** Docker Compose (PostgreSQL + Redis).

## Estructura del repositorio

```
backend/
  Turist.Domain/     modelos, enums, interfaces, grafo y definiciones de reportes
  Turist.Data/       EF Core, repositorios y migraciones
  Turist.Services/   lógica de negocio, DTOs y estrategias de generación
  Turist.Api/        controladores REST, autenticación y middleware de errores
  Turist.Tests/      suite de pruebas automatizadas (xUnit)
frontend/            SPA React con paneles por rol (turista, guía, jefe, admin)
docs/                informes y documentación del proyecto
HttpTests/           colecciones de peticiones .http para probar la API
```

La solución está organizada **por capas** con dependencias invertidas detrás de interfaces; se aplican los patrones **Fachada, Template Method, Strategy y Composite** (detallados en `docs/`).

## Puesta en marcha

Requisitos: .NET 10 SDK, Node.js 20+ y Docker.

```bash
# 0. Configuración (solo primera vez): crear el .env en la RAÍZ del repo
cp .env.example .env    # y rellenar los valores vacíos

# 1. Infraestructura (PostgreSQL + Redis)
docker compose up -d

# 2. Migraciones (solo primera vez o cuando haya migraciones nuevas)
cd backend/Turist.Data && dotnet ef database update && cd ../..

# 3. API -> http://localhost:5064
#    (importante: lanzar desde Turist.Api, carga el .env con ruta relativa ../../.env)
cd backend/Turist.Api && dotnet run

# 4. Frontend -> http://localhost:5173
cd frontend && npm install && npm run dev
```

La cuenta de administrador se configura en `.env` (`ADMIN_USERNAME`, `ADMIN_PASSWORD`, `ADMIN_ROLE`). Las cuentas de jefes y guías se crean desde el panel de administrador y las de turistas desde `/register`.

## Pruebas

```bash
cd backend
dotnet build --no-incremental
dotnet test --no-build
```

## Documentación

- `docs/` — informes del proyecto (arquitectura, base de datos, pruebas).
- `HttpTests/` — flujos de la API listos para ejecutar con el extensión REST Client de VS Code.
