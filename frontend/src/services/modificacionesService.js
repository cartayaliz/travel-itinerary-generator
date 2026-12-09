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
