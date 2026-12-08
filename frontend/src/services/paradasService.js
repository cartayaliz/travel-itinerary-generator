import { apiFetch } from "./api";

/**
 * @typedef {Object} ParadaResponse
 * @property {number} paradaID
 * @property {string} nombre
 * @property {number} latitud
 * @property {number} longitud
 * @property {number} categoriaID
 * @property {number} guiaID
 * @property {number} tipoParada
 * @property {string|null} horarioApertura
 * @property {string|null} horarioCierre
 * @property {string|null} tipoActividad
 * @property {string|null} nivelEsfuerzo
 * @property {string|null} horaInicio
 * @property {number|null} duracionMinutos
 */

/**
 * @typedef {Object} ParadaCreate
 * @property {string} Nombre
 * @property {number} Latitud
 * @property {number} Longitud
 * @property {number} CategoriaID
 * @property {number} GuiaID
 * @property {number} TipoParada
 * @property {string|null} [HorarioApertura]
 * @property {string|null} [HorarioCierre]
 * @property {string|null} [TipoActividad]
 * @property {string|null} [NivelEsfuerzo]
 * @property {string|null} [HoraInicio]
 * @property {number|null} [DuracionMinutos]
 */

/**
 * Obtiene todas las paradas registradas.
 *
 * Se utiliza para cargar las actividades del guía.
 *
 * @returns {Promise<ParadaResponse[]>} Lista de paradas.
 */
export const getParadas = () =>
    apiFetch("/Paradas");

/**
 * Registra una nueva parada turística.
 *
 * Actualmente se utiliza para crear actividades desde el panel del guía.
 *
 * @param {ParadaCreate} dto - Datos de la parada.
 * @returns {Promise<{mensaje: string}>} Confirmación del backend.
 */
export const crearParada = (dto) =>
    apiFetch("/Paradas", {
        method: "POST",
        body: dto,
    });

/**
 * Elimina una parada mediante su identificador.
 *
 * Actualmente se utiliza para eliminar actividades desde el panel del guía.
 *
 * @param {number} id - Identificador de la parada.
 * @returns {Promise<null>} Respuesta vacía del backend (204).
 */
export const eliminarParada = (id) =>
    apiFetch(`/Paradas/${id}`, {
        method: "DELETE",
    });