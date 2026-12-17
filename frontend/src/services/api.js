import {
    cerrarSesion,
    obtenerTokenActual,
} from "./sessionService";

/**
 * URL base del backend.
 * Puede configurarse mediante VITE_API_URL.
 */
const BASE = (
    import.meta.env.VITE_API_URL || "http://localhost:5064/api"
).replace(/\/+$/, "");

/**
 * Realiza peticiones HTTP y centraliza la autenticación.
 *
 * @param {string} path Ruta del endpoint.
 * @param {Object} opciones Opciones de la petición.
 * @param {string} [opciones.method="GET"] Método HTTP.
 * @param {Object|Array|null} [opciones.body] Datos enviados al backend.
 * @param {boolean} [opciones.auth=true] Indica si debe enviar el JWT.
 * @returns {Promise<any>} Respuesta del backend.
 * @throws {Error} Error HTTP con su código de estado.
 */
export async function apiFetch(
    path,
    { method = "GET", body, auth = true } = {}
) {
    const headers = {
        Accept: "application/json",
    };

    if (body !== undefined) {
        headers["Content-Type"] = "application/json";
    }

    if (auth) {
        const token = obtenerTokenActual();

        if (token) {
            headers.Authorization = `Bearer ${token}`;
        }
    }

    const endpoint = path.startsWith("/") ? path : `/${path}`;

    const response = await fetch(`${BASE}${endpoint}`, {
        method,
        headers,
        body: body === undefined ? undefined : JSON.stringify(body),
    });

    // 401 significa que la autenticación no es válida.
    // 403 significa que el usuario no tiene permisos.
    if (response.status === 401 && auth) {
        cerrarSesion();
    }

    if (response.status === 204) {
        return null;
    }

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
            : data?.message
            || data?.mensaje
            || data?.detail
            || data?.title
            || "";

        const error = new Error(
            mensaje || `Error HTTP ${response.status}`
        );

        error.status = response.status;

        throw error;
    }

    return data;
}