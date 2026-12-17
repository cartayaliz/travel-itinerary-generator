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

/**
 * Asigna una o varias categorías a un paquete turístico.
 *
 * @param {number|string} paqueteId - Identificador del paquete turístico.
 * @param {Array<{ CategoriaID: number }>} categoriasDto - Lista de AsignarCategoriaDto.
 * @returns {Promise<{ mensaje: string }>}
 */
export async function asignarCategoriasAPaquete(paqueteId, categoriasDto) {
  const id = Number(paqueteId);
  if (!Number.isInteger(id) || id <= 0) {
    throw new Error("El identificador del paquete no es válido.");
  }

  if (!Array.isArray(categoriasDto) || categoriasDto.length === 0) {
    throw new Error("Debes seleccionar al menos una categoría para asignar.");
  }

  return apiFetch(`/Paquetes/${id}/categorias`, {
    method: "POST",
    body: categoriasDto,
  });
}
