// src/services/itinerariosApi.js
import { apiFetch } from "./api";

// ============================================
// CRUD
// ============================================

/** @returns {Promise<Array<ItinerarioResponse>>} */
export const getItinerarios = () =>
    apiFetch("/Itinerarios");

/**
 * @param {number} id
 * @returns {Promise<ItinerarioResponse>}
 * @throws {Error} 404 si no existe.
 */
export const getItinerario = (id) =>
    apiFetch(`/Itinerarios/${id}`);

/**
 * Crea un itinerario.
 * El backend devuelve `{ mensaje }`, NO el itinerario creado.
 * Para obtener el recién creado, recarga con `getItinerarios()`.
 * @param {ItinerarioCreate} dto
 * @returns {Promise<{mensaje: string}>}
 */
export const crearItinerario = (dto) =>
    apiFetch("/Itinerarios", { method: "POST", body: dto });

/**
 * @param {number} id
 * @param {ItinerarioCreate} dto
 * @returns {Promise<null>} 204 No Content.
 */
export const actualizarItinerario = (id, dto) =>
    apiFetch(`/Itinerarios/${id}`, { method: "PUT", body: dto });

/**
 * @param {number} id
 * @returns {Promise<null>} 204 No Content.
 */
export const eliminarItinerario = (id) =>
    apiFetch(`/Itinerarios/${id}`, { method: "DELETE" });

// ============================================
// Paradas del itinerario
// ============================================

/**
 * Obtiene las paradas de un itinerario, ordenadas por `Orden`.
 * @param {number} id
 * @returns {Promise<Array<ParadaResponse>>}
 * @throws {Error} 404 si el itinerario no existe.
 */
export const getParadasItinerario = (id) =>
    apiFetch(`/Itinerarios/${id}/paradas`);

/**
 * Asigna paradas a un itinerario.
 * @param {number} id
 * @param {AsignarParada[]} lista
 * @returns {Promise<{mensaje: string}>}
 */
export const asignarParadas = (id, lista) =>
    apiFetch(`/Itinerarios/${id}/paradas`, { method: "POST", body: lista });

// ============================================
// Paquetes y turistas
// ============================================

/**
 * @param {number} id
 * @param {AsignarPaquete[]} lista
 * @returns {Promise<{mensaje: string}>}
 */
export const asignarPaquetes = (id, lista) =>
    apiFetch(`/Itinerarios/${id}/paquetes`, { method: "POST", body: lista });

/**
 * @param {number} id
 * @param {AsignarTurista[]} lista
 * @returns {Promise<{mensaje: string}>}
 */
export const asignarTuristas = (id, lista) =>
    apiFetch(`/Itinerarios/${id}/turistas`, { method: "POST", body: lista });

// ============================================
// Generación automática
// ============================================

/**
 * Genera un itinerario de forma automática.
 * Este SÍ devuelve el itinerario creado.
 * @param {ItineraryGenerationParameters} parametros
 * @returns {Promise<ItinerarioResponse>}
 */
export const generarItinerarioAutomatico = (parametros) =>
    apiFetch("/Itinerarios/generar-automatico", { method: "POST", body: parametros });

// ============================================
// Cancelación + reemplazo 
// ============================================

/**
 * Cancela una parada del itinerario y solicita su reemplazo automático.
 * Devuelve la parada cancelada, la nueva, el itinerario y sus paradas.
 * @param {Object} params
 * @param {number} params.itinerarioId
 * @param {number} params.paradaCanceladaId
 * @param {number} [params.maxDistanciaKm=15.0]
 * @param {number} [params.maxAlternativas=5]
 * @returns {Promise<{
 *   paradaCanceladaId: number,
 *   nuevaParadaId: number,
 *   itinerario: ItinerarioResponse,
 *   paradas: Array<ParadaResponse>
 * }>}
 * @throws {Error} Con `status` HTTP si falla (400, 404, 500...).
 *
 * @todo Añadir soporte de AbortSignal en `apiFetch` si se necesita cancelar la petición.
 */
export const cancelarParada = ({
    itinerarioId,
    paradaCanceladaId,
    maxDistanciaKm = 15.0,
    maxAlternativas = 5,
}) =>
    apiFetch("/itinerarios/cancelar-parada", {
        method: "POST",
        body: {
            itinerarioId,
            paradaCanceladaId,
            maxDistanciaKm,
            maxAlternativas,
        },
    });