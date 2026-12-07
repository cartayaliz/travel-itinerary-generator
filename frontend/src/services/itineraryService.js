
import { apiFetch } from "./api";

/**
 * Obtiene la lista de itinerarios disponibles desde el backend.
 *
 * @returns {Promise<Array<Object>>} Lista de itinerarios.
 * @throws {Error} Si falla la petición HTTP.
 */
export async function obtenerMisItinerarios() {
  return apiFetch("/Itinerarios/mis-itinerarios-guia");
}

/**
 * Crea un nuevo itinerario en el backend.
 *
 * @param {Object} data - Datos del itinerario según el DTO del backend.
 * @returns {Promise<Object>} Respuesta del servidor.
 * @throws {Error} Si falla la petición HTTP.
 */
export async function crearItinerario(data) {
  return apiFetch("/Itinerarios", {
    method: "POST",
    body: data,
  });
}

/**
 * Obtiene los detalles de un itinerario específico mediante su identificador.
 *
 * @param {number} id - Identificador del itinerario.
 * @returns {Promise<Object>} Datos del itinerario solicitado.
 * @throws {Error} Si el itinerario no existe o falla la petición HTTP.
 */
export async function obtenerItinerarioPorId(id) {
  return apiFetch(`/Itinerarios/${id}`);
}

/**
 * Obtiene todos los itinerarios visibles para el usuario autenticado.
 *
 * @returns {Promise<Array<Object>>} Lista de itinerarios.
 */
export async function obtenerTodosLosItinerarios() {
  return apiFetch("/Itinerarios");
}
/**
 * Obtiene las paradas de un itinerario, respetando su orden.
 *
 * @param {number} id - Identificador del itinerario.
 * @returns {Promise<Array<Object>>} Lista de paradas.
 */
export async function obtenerParadasDeItinerario(id) {
  return apiFetch(`/Itinerarios/${id}/paradas`);
}