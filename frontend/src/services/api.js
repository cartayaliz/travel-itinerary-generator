
/**
 * URL base del backend.
 *
 * @constant {string}
 */
const BASE = "http://localhost:5064/api";

/**
 * Realiza una petición HTTP al backend y centraliza la gestión de respuestas.
 *
 * Serializa automáticamente los cuerpos JSON, devuelve null para respuestas
 * sin contenido y conserva los mensajes de error enviados por el backend.
 *
 * @param {string} path - Ruta relativa del endpoint.
 * @param {Object} [opciones] - Opciones de la petición.
 * @param {"GET"|"POST"|"PUT"|"DELETE"} [opciones.method="GET"]
 * @param {Object|Array|null} [opciones.body] - Datos que se enviarán como JSON.
 * @returns {Promise<any>} Respuesta JSON, texto plano o null.
 * @throws {Error} Error HTTP con la propiedad status.
 */
export async function apiFetch(path, { method = "GET", body } = {}) {
    const headers = {};

    if (body !== undefined) {
        headers["Content-Type"] = "application/json";
    }

    const response = await fetch(`${BASE}${path}`, {
        method,
        headers,
        body: body === undefined ? undefined : JSON.stringify(body),
    });

    if (response.status === 204) {
        return null;
    }

    // Leer el cuerpo una sola vez para admitir tanto JSON como texto plano.
    const texto = await response.text();

    let data = null;

    if (texto) {
        try {
            data = JSON.parse(texto);
        } catch {
            data = texto;
        }
    }

    if (!response.ok) {
        const mensaje = typeof data === "string"
            ? data
            : data?.message || data?.mensaje || data?.title || "";

        const error = new Error(mensaje || `Error HTTP ${response.status}`);
        error.status = response.status;

        throw error;
    }

    return data;
}
