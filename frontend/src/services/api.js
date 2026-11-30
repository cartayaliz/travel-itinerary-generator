// src/services/api.js

/**
 * URL base del backend. Cambiar aquí afecta a todos los services.
 * @constant {string}
 */
const BASE = "http://localhost:5064/api";

/**
 * Realiza una petición HTTP al backend.
 * Añade Content-Type JSON, serializa el body, maneja 204 y errores con status.
 *
 * @param {string} path - Ruta relativa del endpoint, empezando por `/`. Ej: `/Itinerarios/1`
 * @param {Object} [opciones] - Opciones de la petición.
 * @param {"GET"|"POST"|"PUT"|"DELETE"} [opciones.method="GET"] - Método HTTP.
 * @param {Object} [opciones.body] - Datos a enviar. Se serializan a JSON automáticamente.
 *
 * @returns {Promise<any>} El JSON de la respuesta, o `null` si fue 204.
 * @throws {Error} Con `error.status` (404, 400, 500...) si la respuesta no es 2xx.
 *
 * @example
 * const itinerarios = await apiFetch("/Itinerarios");
 * const creado = await apiFetch("/Itinerarios", { method: "POST", body: dto });
 */
export async function apiFetch(path, { method = "GET", body } = {}) {
    const res = await fetch(`${BASE}${path}`, {
        method,
        headers: { "Content-Type": "application/json" },
        body: body ? JSON.stringify(body) : undefined,
    });

    if (res.status === 204) return null;

    if (!res.ok) {
        let mensaje;
        try {
            const data = await res.json();
            mensaje = data.message || data.mensaje || "";
        } catch {
            mensaje = await res.text().catch(() => "");
        }
        const error = new Error(mensaje || `Error HTTP ${res.status}`);
        error.status = res.status;
        throw error;
    }

    return await res.json();
}