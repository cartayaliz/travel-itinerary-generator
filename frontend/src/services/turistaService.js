
import { apiFetch } from "./api";

/**
 * Ejecuta peticiones del área de turistas y distingue
 * los errores de autenticación de los errores de permisos.
 *
 * @param {string} ruta Endpoint relativo del backend.
 * @param {Object} opciones Opciones de la petición HTTP.
 * @returns {Promise<*>} Datos devueltos por el backend.
 * @throws {Error} Si falla la petición.
 */
async function peticion(ruta, opciones = {}) {
  try {
    return await apiFetch(ruta, opciones);
  } catch (error) {
    if (error.status === 401) {
      error.message = "Tu sesión ha expirado. Inicia sesión nuevamente.";
    }

    if (error.status === 403) {
      error.message = "No tienes permisos para realizar esta acción.";
    }

    throw error;
  }
}

/**
 * Comprueba si una visita está completada.
 * Acepta el enum numérico del backend y su representación textual.
 *
 * @param {{ estado: number|string }} visita - Visita que se desea comprobar.
 * @returns {boolean} true si su estado es Completada.
 */
export function esVisitaCompletada(visita) {
  return (
    visita.estado === 1 ||
    String(visita.estado).toLowerCase() === "completada"
  );
}

/**
 * Obtiene el listado de turistas registrado en el sistema
 * (nombre, usuario y grupo de viaje).
 * Requiere rol GuiaTuristico o JefeOperaciones.
 *
 * @returns {Promise<Array>} Lista de turistas; array vacío si no hay datos.
 */
export async function obtenerTuristas() {
  return (await peticion("/Turistas")) ?? [];
}

/**
 * Obtiene el perfil del turista autenticado con su grupo de viaje.
 *
 * @returns {Promise<Object>} Perfil: nombre, username, edad y grupo.
 */
export async function obtenerMiPerfil() {
  return peticion("/Turistas/perfil");
}

/**
 * Obtiene los itinerarios asignados al turista autenticado.
 *
 * @returns {Promise<Array>} Itinerarios del turista; array vacío si no hay datos.
 */
export async function obtenerMisItinerarios() {
  return (await peticion("/Itinerarios/mis-itinerarios")) ?? [];
}

/**
 * Obtiene las visitas del turista autenticado.
 *
 * @returns {Promise<Array>} Visitas del turista; array vacío si no hay datos.
 */
export async function obtenerMisVisitas() {
  return (await peticion("/Visitas/mis-visitas")) ?? [];
}

/**
 * Obtiene las valoraciones realizadas por el turista autenticado.
 *
 * @returns {Promise<Array>} Valoraciones del turista; array vacío si no hay datos.
 */
export async function obtenerMisValoraciones() {
  return (await peticion("/Valoraciones/mis-valoraciones")) ?? [];
}

/**
 * Crea o actualiza la valoración de una visita.
 *
 * @param {Object} datos - Información de la valoración.
 * @param {number} datos.visitaID - Identificador de la visita.
 * @param {number} datos.puntuacion - Puntuación asignada.
 * @param {string} datos.comentario - Comentario del turista.
 * @returns {Promise<*>} Respuesta del backend.
 */
export async function valorarVisita({
  visitaID,
  puntuacion,
  comentario,
}) {
  return peticion("/Valoraciones/valorar", {
    method: "POST",
    body: {
      visitaID,
      itinerarioID: null,
      puntuacion,
      comentario,
    },
  });
}

/**
 * Obtiene las solicitudes de modificación del turista autenticado.
 *
 * @returns {Promise<Array>} Solicitudes del turista; array vacío si no hay datos.
 */
export async function obtenerMisSolicitudes() {
  return (await peticion("/Modificaciones/mis-solicitudes")) ?? [];
}

/**
 * Envía una solicitud para modificar un itinerario.
 *
 * @param {Object} datos - Información de la solicitud.
 * @param {number} datos.itinerarioID - Itinerario que se desea modificar.
 * @param {string} datos.motivo - Motivo de la solicitud.
 * @returns {Promise<*>} Respuesta del backend.
 */
export async function solicitarModificacion({
  itinerarioID,
  motivo,
}) {
  return peticion("/Modificaciones/solicitar", {
    method: "POST",
    body: {
      itinerarioID,
      motivo,
      guiaID: null,
    },
  });
}