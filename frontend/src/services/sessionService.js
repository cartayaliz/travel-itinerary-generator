
const SESSION_KEYS = ["token", "usuarioID", "nombre", "userName"];
const SESSION_EVENT = "auth:changed";

/**
 * Notifica a los componentes suscritos que la sesión ha cambiado.
 */
function notificarCambioSesion() {
    window.dispatchEvent(new Event(SESSION_EVENT));
}

/**
 * Obtiene el token almacenado.
 * Devuelve un valor primitivo estable para useSyncExternalStore.
 */
export function obtenerTokenActual() {
    if (typeof window === "undefined") return null;

    return window.sessionStorage.getItem("token");
}

/**
 * Suscribe un componente a los cambios de sesión.
 *
 * También detecta cambios entre pestañas y restauraciones del historial.
 *
 * @param {Function} callback Función que React ejecuta al detectar cambios.
 * @returns {Function} Función para cancelar la suscripción.
 */
export function suscribirseASesion(callback) {
    if (typeof window === "undefined") {
        return () => {};
    }

    function handleStorage(event) {
        if (event.key === null || SESSION_KEYS.includes(event.key)) {
            callback();
        }
    }

    const events = [SESSION_EVENT, "pageshow", "popstate"];

    events.forEach((event) => {
        window.addEventListener(event, callback);
    });

    window.addEventListener("storage", handleStorage);

    return () => {
        events.forEach((event) => {
            window.removeEventListener(event, callback);
        });

        window.removeEventListener("storage", handleStorage);
    };
}

/**
 * Guarda las credenciales y los datos básicos del usuario.
 *
 * @param {Object} data Respuesta recibida del login.
 */
export function guardarSesion(data) {
    if (!data?.token) {
        throw new Error("No se recibió un token de autenticación.");
    }

    const values = {
        token: data.token,
        usuarioID: data.usuarioID,
        nombre: data.nombre,
        userName: data.userName,
    };

    Object.entries(values).forEach(([key, value]) => {
        if (value !== undefined && value !== null && value !== "") {
            sessionStorage.setItem(key, String(value));
        } else {
            sessionStorage.removeItem(key);
        }
    });

    notificarCambioSesion();
}

/**
 * Elimina los datos de sesión y notifica a los componentes suscritos.
 */
export function cerrarSesion() {
    const hasSession = SESSION_KEYS.some(
        (key) => sessionStorage.getItem(key) !== null
    );

    SESSION_KEYS.forEach((key) => {
        sessionStorage.removeItem(key);
    });

    if (hasSession) {
        notificarCambioSesion();
    }
}
