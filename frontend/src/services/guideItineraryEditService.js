import { apiFetch } from "./api";

function normalizarIdPositivo(id, mensajeError) {
    const parsed = Number(id);
    if (!Number.isInteger(parsed) || parsed <= 0) {
        throw new Error(mensajeError);
    }
    return parsed;
}

/**
 * Actualiza los datos principales de un itinerario del guía.
 *
 * @param {number} itinerarioId Identificador del itinerario.
 * @param {Object} dto Datos completos requeridos por ItinerarioCreateDto.
 * @returns {Promise<null|Object>} Respuesta del servidor.
 */
export async function actualizarItinerario(itinerarioId, dto) {
    const id = normalizarIdPositivo(
        itinerarioId,
        "El identificador del itinerario no es válido."
    );

    return apiFetch(`/Itinerarios/${id}`, {
        method: "PUT",
        body: dto,
    });
}

/**
 * Reemplaza todas las paradas del itinerario conservando el orden enviado.
 * A diferencia de asignarParadasAItinerario, permite enviar una lista vacía
 * para quitar todas las paradas.
 *
 * @param {number} itinerarioId Identificador del itinerario.
 * @param {Array<{ParadaID: number, Orden: number}>} paradasDto Paradas ordenadas.
 * @returns {Promise<Object>} Respuesta del servidor.
 */
export async function reemplazarParadasItinerario(itinerarioId, paradasDto) {
    const id = normalizarIdPositivo(
        itinerarioId,
        "El identificador del itinerario no es válido."
    );

    if (!Array.isArray(paradasDto)) {
        throw new Error("La lista de paradas no es válida.");
    }

    return apiFetch(`/Itinerarios/${id}/paradas`, {
        method: "POST",
        body: paradasDto,
    });
}
