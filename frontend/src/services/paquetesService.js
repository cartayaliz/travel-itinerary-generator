import { apiFetch } from "./api";

/**
 * @typedef {Object} PaqueteResponse
 * @property {number} paqueteID
 * @property {string} nombre
 * @property {string} destino
 */

/**
 * @typedef {Object} PaqueteCreate
 * @property {string} Nombre
 * @property {string} Destino
 */

// ============================================
// CRUD
// ============================================

/**
 * Obtiene todos los paquetes turísticos.
 * @returns {Promise<PaqueteResponse[]>}
 */
export const getPaquetes = () =>
    apiFetch("/Paquetes");

/**
 * Obtiene un paquete por su ID.
 * @param {number} id
 * @returns {Promise<PaqueteResponse>}
 * @throws {Error} 404 si no existe.
 */
export const getPaquete = (id) =>
    apiFetch(`/Paquetes/${id}`);

/**
 * Crea un paquete.
 * El backend devuelve `{ mensaje }`, NO el paquete creado.
 * Para obtener el recién creado, recarga con `getPaquetes()`.
 * @param {PaqueteCreate} dto
 * @returns {Promise<{mensaje: string}>}
 */
export const crearPaquete = (dto) =>
    apiFetch("/Paquetes", { method: "POST", body: dto });

/**
 * Actualiza un paquete existente.
 * @param {number} id
 * @param {PaqueteCreate} dto
 * @returns {Promise<null>} 204 No Content.
 */
export const actualizarPaquete = (id, dto) =>
    apiFetch(`/Paquetes/${id}`, { method: "PUT", body: dto });

/**
 * Elimina un paquete.
 * @param {number} id
 * @returns {Promise<null>} 204 No Content.
 */
export const eliminarPaquete = (id) =>
    apiFetch(`/Paquetes/${id}`, { method: "DELETE" });

// ============================================
// Categorías del paquete
// ============================================

/**
 * Asigna categorías a un paquete.
 * @param {number} id                 - ID del paquete.
 * @param {number[]} categoriaIds     - IDs de categorías a asignar.
 * @returns {Promise<{mensaje: string}>}
 *
 * @example
 * await asignarCategorias(3, [1, 5, 7]);
 */
export const asignarCategorias = (id, categoriaIds) =>
    apiFetch(`/Paquetes/${id}/categorias`, {
        method: "POST",
        body: categoriaIds.map(CategoriaID => ({ CategoriaID })),
    });