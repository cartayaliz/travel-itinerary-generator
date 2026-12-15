import { apiFetch } from "./api";

/**
 * Obtiene la lista de todos los paquetes turísticos.
 */
export async function obtenerTodosLosPaquetes() {
  return apiFetch("/Paquetes");
}

/**
 * Crea un nuevo paquete turístico.
 *
 * @param {{ Nombre: string, Destino: string }} dto
 */
export async function crearPaquete(dto) {
  return apiFetch("/Paquetes", {
    method: "POST",
    body: dto,
  });
}

/**
 * Elimina un paquete turístico por su identificador.
 *
 * @param {number|string} id - Identificador del paquete.
 */
export async function eliminarPaquete(id) {
  return apiFetch(`/Paquetes/${id}`, {
    method: "DELETE",
  });
}