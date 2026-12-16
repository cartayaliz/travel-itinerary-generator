# Pruebas HTTP de la API

Esta carpeta contiene escenarios de integración manuales para la extensión **REST Client** de VS Code. No son pruebas de xUnit y no se ejecutan con \`dotnet test\`.

## Orden de ejecución

1. Inicia PostgreSQL y Redis.
2. Inicia la API desde \`backend/Turist.Api\` con \`dotnet run\`. Debe quedar disponible en \`http://localhost:5064\`.
3. Configura las variables indicadas abajo.
4. Ejecuta las peticiones de \`00-FlujoCompleto.http\` **en orden**, desde arriba hacia abajo.
5. Ejecuta \`01-Autorizacion.http\` en la misma sesión de VS Code.

Los response handlers guardan tokens e IDs en variables globales de REST Client. Por eso el segundo archivo depende de que el flujo integrado se haya ejecutado antes y de que no se haya cerrado la sesión de VS Code.

## Configuración del administrador

La cuenta especial se crea desde las variables \`ADMIN_USERNAME\`, \`ADMIN_PASSWORD\` y \`ADMIN_ROLE\` del \`.env\` ubicado en la raíz del repositorio. Para estas pruebas, \`ADMIN_ROLE\` debe ser exactamente \`admin\`.

El login de esa cuenta no recibe la contraseña en claro: espera su SHA-256 en hexadecimal minúsculo. Añade al \`.env\` la variable auxiliar \`ADMIN_PASSWORD_SHA256\` con ese valor. Puedes calcularlo así:

**PowerShell**
\`\`\`powershell
$bytes = [Text.Encoding]::UTF8.GetBytes($env:ADMIN_PASSWORD)
[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)).ToLowerInvariant()
\`\`\`

**Bash**
\`\`\`bash
printf '%s' "$ADMIN_PASSWORD" | sha256sum
\`\`\`

Copia el resultado hexadecimal a \`ADMIN_PASSWORD_SHA256\`. Esta variable solo la consume REST Client; el backend sigue usando \`ADMIN_PASSWORD\`.

REST Client lee las dos variables mediante \`$dotenv\` desde el \`.env\` de la raíz. No subas el archivo \`.env\` ni sus valores al repositorio.

## Datos que genera el flujo

Cada ejecución usa un GUID en los nombres de usuario y de los recursos. Crea:

- un jefe de operaciones y dos guías mediante el token de provisión del administrador;
- dos turistas mediante el registro público;
- una categoría, un paquete y su autorización para el guía;
- paradas, dos itinerarios y un grupo de viaje;
- asignaciones, visitas completadas/abandonadas, valoraciones y una solicitud de modificación.

La contraseña de las cuentas de prueba es \`password123\`. En las peticiones se envía su SHA-256 porque ese es el formato que envía el frontend antes de llegar al backend. No se reutilizan IDs fijos: los IDs de los usuarios salen de la respuesta de login y los de los recursos se recuperan de los endpoints de listado.

Los registros generados **permanecen en la base de datos**. Cada ejecución crea datos nuevos con el prefijo \`HTTP Test\`; no se eliminan automáticamente para evitar borrar información ajena a las pruebas.

## Qué comprueba cada archivo

### \`00-FlujoCompleto.http\`

Recorre el proceso de punta a punta y guarda automáticamente tokens e identificadores. También comprueba reglas de negocio: un turista ve su grupo y sus itinerarios; puede valorar una visita completada, no una abandonada; su segunda valoración actualiza la anterior; y un guía puede responder una solicitud que le fue dirigida.

### \`01-Autorizacion.http\`

Comprueba el comportamiento de autenticación/autorización:

- \`401\` cuando falta el token.
- \`403\` cuando un rol autenticado intenta acceder a una operación reservada a otro rol.
- El rol \`admin\` de provisión no equivale a \`JefeOperaciones\`.
- Un guía no puede modificar itinerarios ni paradas que pertenecen a otro guía.

## Por qué se cambió el formato

La API obtiene la identidad del usuario desde las claims del JWT. Por tanto, las operaciones personales ya no deben recibir \`turistaID\`, \`guiaID\` o \`jefeID\` como si fueran una identidad confiable del cliente. Los cuerpos mantienen únicamente los datos propios del recurso. El login usa \`userName\` y \`password\`, y las peticiones protegidas llevan \`Authorization: Bearer <token>\`.

Los endpoints públicos de registro son \`POST /api/turistas\`; la creación de guías y jefes requiere el rol de provisión \`admin\`. Las operaciones de gestión, validación y reportes usan los roles de negocio definidos en los controladores.
