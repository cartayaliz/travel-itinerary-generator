
import { apiFetch } from "./api";

/**
 * Obtiene las categorías disponibles desde el backend.
 *
 * @returns {Promise<Array<{categoriaID: number, nombre: string}>>}
 */
export async function obtenerCategorias() {
    const response = await apiFetch("/Categorias");

    if (!Array.isArray(response)) {
        throw new Error("Invalid categories response.");
    }

    return response
        .map((category) => ({
            categoriaID: Number(
                category.categoriaID ?? category.CategoriaID
            ),
            nombre: (
                category.nombre ?? category.Nombre ?? ""
            ).trim(),
        }))
        .filter((category) => (
            Number.isInteger(category.categoriaID)
            && category.categoriaID > 0
            && category.nombre !== ""
        ));
}

/**
 * Crea una nueva categoría de paradas.
 *
 * @param {{ Nombre: string }} dto
 */
export async function crearCategoria(dto) {
  return apiFetch("/Categorias", {
    method: "POST",
    body: dto,
  });
}

/**
 * Elimina una categoría de paradas por su identificador.
 *
 * @param {number|string} id - Identificador de la categoría.
 */
export async function eliminarCategoria(id) {
  return apiFetch(`/Categorias/${id}`, {
    method: "DELETE",
  });
}
