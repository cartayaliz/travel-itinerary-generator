import { apiFetch } from "./api";

/**
 * Obtiene los paquetes turísticos autorizados para un guía.
 *
 * @param {number} guiaId
 * @returns {Promise<Array<Object>>}
 */
export async function obtenerPaquetesAutorizadosGuia(guiaId) {
  const id = Number(guiaId);

  if (!Number.isInteger(id) || id <= 0) {
    throw new Error("El identificador del guía no es válido.");
  }

  return apiFetch(`/Guias/${id}/paquetes-autorizados`, {
    method: "GET",
  });
}