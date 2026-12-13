import { obtenerMisItinerarios } from "../../services/itinerarioService";

/**
 * Obtiene los itinerarios del guía autenticado.
 */
export async function consultarItinerarios() {
    const response = await obtenerMisItinerarios();

    if (!Array.isArray(response)) {
        throw new Error("La respuesta del servidor no es válida.");
    }

    return response;
}

export function normalizarParametroEntero(valor) {
    if (valor === "" || valor == null) return null;
    const parsed = Number(valor);
    return Number.isInteger(parsed) ? parsed : null;
}

export function extractItineraryId(item) {
    const rawId =
        item?.itinerarioID ??
        item?.ItinerarioID ??
        item?.itinerarioId ??
        item?.ItinerarioId ??
        item?.id ??
        item?.Id;
    const parsed = Number(rawId);
    return Number.isInteger(parsed) && parsed > 0 ? parsed : null;
}

export function hasOwn(obj, field) {
    return Object.prototype.hasOwnProperty.call(obj ?? {}, field);
}

export function getCurrentValue(source, fields, fallback = null) {
    for (const field of fields) {
        const value = source?.[field];
        if (value != null && value !== "") return value;
    }
    return fallback;
}

export function readChange(changes, field, currentValue) {
    if (hasOwn(changes, field) && changes[field] !== undefined) {
        return changes[field];
    }
    return currentValue;
}

export function normalizarEnteroOpcionalEstricto(valor, nombreCampo) {
    if (valor === "" || valor == null) return null;

    const parsed = Number(valor);
    if (!Number.isInteger(parsed)) {
        throw new Error(`${nombreCampo} debe ser un número entero.`);
    }

    return parsed;
}

export function construirParadasDto(stops) {
    const ids = new Set();

    return stops.map((stop, index) => {
        const rawId =
            stop?.paradaID ??
            stop?.ParadaID ??
            stop?.paradaId ??
            stop?.id ??
            stop?.Id;
        const paradaID = Number(rawId);

        if (!Number.isInteger(paradaID) || paradaID <= 0) {
            throw new Error("Una de las paradas no tiene un identificador válido.");
        }

        if (ids.has(paradaID)) {
            throw new Error("No se puede repetir la misma parada en el itinerario.");
        }

        ids.add(paradaID);

        return {
            ParadaID: paradaID,
            Orden: index + 1,
        };
    });
}

export async function resolveCreatedItineraryId(
    createdItinerary,
    itineraryName,
    guideId
) {
    const candidate =
        createdItinerary?.data ??
        createdItinerary?.itinerario ??
        createdItinerary;
    const directId = extractItineraryId(candidate);
    if (directId) {
        return directId;
    }

    const list = await consultarItinerarios();
    const targetName = String(itineraryName ?? "").trim().toLowerCase();

    const matches = list.filter((item) => {
        const itemName = String(item?.nombre ?? item?.Nombre ?? "")
            .trim()
            .toLowerCase();
        const itemGuideId = Number(item?.guiaID ?? item?.GuiaID);
        return itemName === targetName && itemGuideId === guideId;
    });

    if (matches.length === 0) {
        return null;
    }

    matches.sort(
        (a, b) => (extractItineraryId(b) ?? 0) - (extractItineraryId(a) ?? 0)
    );
    return extractItineraryId(matches[0]);
}
