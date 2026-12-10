import { apiFetch } from "./api";

/**
 * Obtiene la lista de todos los guías registrados.
 */
export async function obtenerTodosLosGuias() {
  return apiFetch("/Guias");
}

/**
 * Autoriza a un guía para uno o varios paquetes turísticos.
 */
export async function autorizarPaquetesAGuia(guiaId, paquetesIds) {
  // Convertimos el arreglo de IDs al formato que espera el backend
  const body = paquetesIds.map(id => ({ PaqueteID: Number(id) }));

  return apiFetch(`/Guias/${guiaId}/paquetes-autorizados`, {
    method: 'POST',
    body: body,
  });
}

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
