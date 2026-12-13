import { apiFetch } from "./api";

/**
 * Obtiene la lista de todos los paquetes turísticos.
 */
export async function obtenerTodosLosPaquetes() {
  return apiFetch("/Paquetes");
}