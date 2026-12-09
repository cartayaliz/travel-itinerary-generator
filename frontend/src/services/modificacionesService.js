import { apiFetch } from "./api";

/**
 * Obtiene las solicitudes de modificación hechas por turistas
 * sobre los itinerarios del guía autenticado.
 *
 * Requiere un endpoint backend que filtre las modificaciones por
 * Itinerario.GuiaID y lo restrinja al rol GuiaTuristico.
 *
 * @returns {Promise<Array<Object>>} Solicitudes de modificación.
 */
export async function obtenerSolicitudesModificacionGuia() {
    return (await apiFetch("/Modificaciones/mis-solicitudes-guia")) ?? [];
}

/**
 * Marca una solicitud como aprobada o rechazada por el guía.
 *
 * @param {number} modificacionID Identificador de la solicitud.
 * @param {number} estado 2 = Aprobada, 3 = Rechazada.
 * @returns {Promise<null|Object>} Respuesta del servidor.
 */
export async function responderSolicitudModificacion(modificacionID, estado) {
    const id = Number(modificacionID);

    if (!Number.isInteger(id) || id <= 0) {
        throw new Error("El identificador de la solicitud no es válido.");
    }

    if (estado !== 2 && estado !== 3) {
        throw new Error("El estado debe ser Aprobada o Rechazada.");
    }

    return apiFetch(`/Modificaciones/${id}/responder`, {
        method: "PUT",
        body: { estado },
    });
}
