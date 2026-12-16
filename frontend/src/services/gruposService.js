import { apiFetch } from "./api";

/**
 * Obtiene los grupos de viaje registrados (nombre e identificador).
 *
 * @returns {Promise<Array>} Lista de grupos; array vacío si no hay datos.
 */
export async function obtenerGrupos() {
  return (await apiFetch("/Grupos")) ?? [];
}

/**
 * Crea un grupo con el nombre indicado.
 *
 * @param {string} nombre - Nombre visible del grupo.
 * @returns {Promise<{mensaje: string}>}
 */
export async function crearGrupo(nombre) {
  return apiFetch("/Grupos", {
    method: "POST",
    body: { Nombre: nombre },
  });
}

/**
 * Renombra un grupo existente.
 *
 * @param {number} grupoId - Identificador del grupo.
 * @param {string} nombre - Nuevo nombre del grupo.
 * @returns {Promise<void>}
 */
export async function actualizarGrupo(grupoId, nombre) {
  return apiFetch(`/Grupos/${grupoId}`, {
    method: "PUT",
    body: { Nombre: nombre },
  });
}

/**
 * Elimina un grupo. Sus miembros conservan sus cuentas y quedan sin grupo.
 *
 * @param {number} grupoId - Identificador del grupo.
 * @returns {Promise<void>}
 */
export async function eliminarGrupo(grupoId) {
  return apiFetch(`/Grupos/${grupoId}`, { method: "DELETE" });
}

/**
 * Reemplaza los miembros del grupo: los indicados entran (aunque estuvieran
 * en otro grupo) y los actuales que falten quedan sin grupo.
 *
 * @param {number} grupoId - Identificador del grupo.
 * @param {Array<number>} turistaIds - Nueva lista completa de miembros.
 * @returns {Promise<{mensaje: string}>}
 */
export async function reemplazarMiembros(grupoId, turistaIds) {
  return apiFetch(`/Grupos/${grupoId}/turistas`, {
    method: "PUT",
    body: { TuristaIds: turistaIds },
  });
}
