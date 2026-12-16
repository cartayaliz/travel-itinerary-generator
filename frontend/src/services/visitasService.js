import { apiFetch } from "./api";

/**
 * Obtiene las visitas registradas en itinerarios del guía autenticado.
 *
 * @returns {Promise<Array<Object>>} Visitas agrupadas por itinerario/parada/turista.
 */
export async function obtenerVisitasGuia() {
    return (await apiFetch("/Visitas/mis-itinerarios-guia")) ?? [];
}

/**
 * Registra una parada como visitada para un turista asignado al itinerario.
 * Un guía puede registrarla en nombre del turista.
 *
 * @param {Object} datos
 * @param {number} datos.itinerarioID
 * @param {string} datos.userName - Nombre de usuario del turista (único).
 * @param {number} datos.paradaID
 * @returns {Promise<Object>} Respuesta del servidor.
 */
export async function registrarVisita({ itinerarioID, userName, paradaID }) {
    return apiFetch("/Visitas/registrar", {
        method: "POST",
        body: {
            itinerarioID,
            userName,
            paradaID,
            estado: 1, // EstadoVisita.Completada
        },
    });
}
