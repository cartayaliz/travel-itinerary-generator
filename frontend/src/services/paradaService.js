import { apiFetch } from "./api";

/**
 * @typedef {Object} ParadaResponse
 * @property {number} paradaID
 * @property {string} nombre
 * @property {number} latitud
 * @property {number} longitud
 * @property {number} categoriaID
 * @property {number} guiaID
 * @property {number} tipoParada          - Enum TipoParada (Atraccion=1, Actividad=2, ...)
 * @property {string|null} horarioApertura - "HH:mm:ss" o null (solo Atracción)
 * @property {string|null} horarioCierre   - "HH:mm:ss" o null (solo Atracción)
 * @property {string|null} tipoActividad   - Solo Actividad
 * @property {string|null} nivelEsfuerzo   - Solo Actividad
 * @property {string|null} horaInicio      - "HH:mm:ss" o null (solo Actividad)
 * @property {number|null} duracionMinutos - Solo Actividad
 */

/**
 * @typedef {Object} ParadaCreate
 * @property {string} Nombre
 * @property {number} Latitud
 * @property {number} Longitud
 * @property {number} CategoriaID
 * @property {number} GuiaID
 * @property {number} TipoParada
 * @property {string|null} [HorarioApertura]  - "HH:mm:ss"
 * @property {string|null} [HorarioCierre]    - "HH:mm:ss"
 * @property {string|null} [TipoActividad]
 * @property {string|null} [NivelEsfuerzo]
 * @property {string|null} [HoraInicio]       - "HH:mm:ss"
 * @property {number|null} [DuracionMinutos]
 */

// ============================================
// CRUD
// ============================================

/**
 * Obtiene todas las paradas (atracciones y actividades).
 * @returns {Promise<ParadaResponse[]>}
 */
export const getParadas = () =>
    apiFetch("/Paradas");

/**
 * Obtiene una parada por su ID.
 * @param {number} id
 * @returns {Promise<ParadaResponse>}
 * @throws {Error} 404 si no existe.
 */
export const getParada = (id) =>
    apiFetch(`/Paradas/${id}`);

/**
 * Crea una parada (atracción o actividad).
 * El backend devuelve `{ mensaje }`, NO la parada creada.
 * Para obtener el recién creado, recarga con `getParadas()`.
 * @param {ParadaCreate} dto
 * @returns {Promise<{mensaje: string}>}
 */
export const crearParada = (dto) =>
    apiFetch("/Paradas", { method: "POST", body: dto });

/**
 * Actualiza una parada existente.
 * @param {number} id
 * @param {ParadaCreate} dto
 * @returns {Promise<null>} 204 No Content.
 */
export const actualizarParada = (id, dto) =>
    apiFetch(`/Paradas/${id}`, { method: "PUT", body: dto });

/**
 * Elimina una parada.
 * @param {number} id
 * @returns {Promise<null>} 204 No Content.
 */
export const eliminarParada = (id) =>
    apiFetch(`/Paradas/${id}`, { method: "DELETE" });