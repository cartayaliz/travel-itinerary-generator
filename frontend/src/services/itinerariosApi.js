// src/services/itinerariosApi.js
import { apiFetch } from "./api";

/**
 * @typedef {Object} ItinerarioResponse
 * @property {number} itinerarioID
 * @property {string} nombre
 * @property {number} origen          - Valor del enum OrigenItinerario
 * @property {string} fechaCreacion   - ISO 8601
 * @property {number} guiaID
 * @property {number|null} cantidadActividades
 * @property {number|null} proporcionVisitas
 * @property {number|null} proporcionExcursiones
 * @property {number|null} proporcionTalleres
 * @property {number|null} coberturaCategorias
 */

/**
 * @typedef {Object} ItinerarioCreate
 * @property {string} Nombre
 * @property {number} Origen
 * @property {number} GuiaID
 * @property {number|null} [CantidadActividades]
 * @property {number|null} [ProporcionVisitas]
 * @property {number|null} [ProporcionExcursiones]
 * @property {number|null} [ProporcionTalleres]
 * @property {number|null} [CoberturaCategorias]
 */

/**
 * @typedef {Object} AsignarParada
 * @property {number} ParadaID
 * @property {number} Orden
 */

/**
 * @typedef {Object} AsignarPaquete
 * @property {number} PaqueteID
 */

/**
 * @typedef {Object} AsignarTurista
 * @property {number} TuristaID
 * @property {string} FechaAsignacion - ISO 8601
 */

/**
 * @typedef {Object} ItineraryGenerationParameters
 * @property {number} CantidadTotal
 * @property {number|null} NivelEsfuerzoMaximo
 * @property {number[]} TiposActividadPermitidos
 * @property {number} CoberturaCategoriasMinima
 * @property {number} GuiaID
 * @property {string|null} HoraInicio   - "HH:mm:ss"
 * @property {string|null} HorarioCierre - "HH:mm:ss"
 */

// ============================================
// CRUD
// ============================================

/**
 * Obtiene todos los itinerarios.
 * @returns {Promise<ItinerarioResponse[]>}
 */
export const getItinerarios = () =>
    apiFetch("/Itinerarios");

/**
 * Obtiene un itinerario por su ID.
 * @param {number} id
 * @returns {Promise<ItinerarioResponse>}
 * @throws {Error} 404 si no existe.
 */
export const getItinerario = (id) =>
    apiFetch(`/Itinerarios/${id}`);

/**
 * Crea un itinerario.
 * Nota: el backend devuelve `{ mensaje }`, NO el itinerario creado.
 * Para obtener el recién creado, recarga con `getItinerarios()`.
 * @param {ItinerarioCreate} dto
 * @returns {Promise<{mensaje: string}>}
 */
export const crearItinerario = (dto) =>
    apiFetch("/Itinerarios", { method: "POST", body: dto });

/**
 * Actualiza un itinerario existente.
 * @param {number} id
 * @param {ItinerarioCreate} dto
 * @returns {Promise<null>} 204 No Content.
 */
export const actualizarItinerario = (id, dto) =>
    apiFetch(`/Itinerarios/${id}`, { method: "PUT", body: dto });

/**
 * Elimina un itinerario.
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
 * @param {number} id - ID del itinerario.
 * @returns {Promise<Array<{paradaID: number, nombre: string, ...}>>}
 * @throws {Error} 404 si el itinerario no existe.
 */
export const getParadasItinerario = (id) =>
    apiFetch(`/Itinerarios/${id}/paradas`);

/**
 * Asigna paradas a un itinerario.
 * ⚠️ Verificar en backend si REEMPLAZA las existentes o AÑADE.
 *    (Mirar ItinerarioService.AsignarParadasAsync)
 * @param {number} id
 * @param {AsignarParada[]} lista
 * @returns {Promise<{mensaje: string}>}
 */
export const asignarParadas = (id, lista) =>
    apiFetch(`/Itinerarios/${id}/paradas`, { method: "POST", body: lista });

// ============================================
// Paquetes del itinerario
// ============================================

/**
 * Asigna paquetes a un itinerario.
 * @param {number} id
 * @param {AsignarPaquete[]} lista
 * @returns {Promise<{mensaje: string}>}
 */
export const asignarPaquetes = (id, lista) =>
    apiFetch(`/Itinerarios/${id}/paquetes`, { method: "POST", body: lista });

// ============================================
// Turistas del itinerario
// ============================================

/**
 * Asigna turistas a un itinerario.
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