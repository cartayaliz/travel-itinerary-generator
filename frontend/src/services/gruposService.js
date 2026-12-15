import { apiFetch } from "./api";

/**
 * Obtiene los grupos de viaje registrados (nombre e identificador).
 *
 * @returns {Promise<Array>} Lista de grupos; array vacío si no hay datos.
 */
export async function obtenerGrupos() {
  return (await apiFetch("/Grupos")) ?? [];
}
