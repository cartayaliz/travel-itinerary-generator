import {
    actualizarItinerario,
    reemplazarParadasItinerario,
} from "../../services/guideItineraryEditService";
import {
    construirParadasDto,
    extractItineraryId,
    getCurrentValue,
    hasOwn,
    normalizarEnteroOpcionalEstricto,
    readChange,
} from "./guideItineraryUtils";

function readOptionalInteger(itinerary, changes, field, pascalField, nombreCampo) {
    const currentValue = getCurrentValue(
        itinerary,
        [field, pascalField],
        null
    );

    return normalizarEnteroOpcionalEstricto(
        readChange(changes, field, currentValue),
        nombreCampo
    );
}

/**
 * Construye el DTO completo requerido por PUT /api/Itinerarios/{id}.
 */
export function buildItineraryUpdateDto(itinerary, changes = {}) {
    const nombre = String(
        readChange(
            changes,
            "nombre",
            getCurrentValue(itinerary, ["nombre", "Nombre"], "")
        ) ?? ""
    ).trim();

    if (!nombre) {
        throw new Error("El nombre del itinerario es obligatorio.");
    }

    const rawGuiaID = getCurrentValue(
        itinerary,
        ["guiaID", "GuiaID", "guiaId"],
        sessionStorage.getItem("usuarioID")
    );
    const guiaID = Number(rawGuiaID);

    if (!Number.isInteger(guiaID) || guiaID <= 0) {
        throw new Error("No se encontró el ID del guía.");
    }

    const cantidadActividades = readOptionalInteger(
        itinerary,
        changes,
        "cantidadActividades",
        "CantidadActividades",
        "CantidadActividades"
    );

    if (cantidadActividades !== null && cantidadActividades <= 0) {
        throw new Error("CantidadActividades debe ser mayor que 0.");
    }

    const proporcionVisitas = readOptionalInteger(
        itinerary,
        changes,
        "proporcionVisitas",
        "ProporcionVisitas",
        "ProporcionVisitas"
    );
    const proporcionExcursiones = readOptionalInteger(
        itinerary,
        changes,
        "proporcionExcursiones",
        "ProporcionExcursiones",
        "ProporcionExcursiones"
    );
    const proporcionTalleres = readOptionalInteger(
        itinerary,
        changes,
        "proporcionTalleres",
        "ProporcionTalleres",
        "ProporcionTalleres"
    );
    const coberturaCategorias = readOptionalInteger(
        itinerary,
        changes,
        "coberturaCategorias",
        "CoberturaCategorias",
        "CoberturaCategorias"
    );

    if (
        [proporcionVisitas, proporcionExcursiones, proporcionTalleres].some(
            (value) => value !== null && value < 0
        )
    ) {
        throw new Error("Las proporciones no pueden ser negativas.");
    }

    if (
        coberturaCategorias !== null &&
        (coberturaCategorias < 0 || coberturaCategorias > 100)
    ) {
        throw new Error("CoberturaCategorias debe estar entre 0 y 100.");
    }

    return {
        Nombre: nombre,
        Origen: getCurrentValue(itinerary, ["origen", "Origen"], 1) ?? 1,
        GuiaID: guiaID,
        CantidadActividades: cantidadActividades,
        ProporcionVisitas: proporcionVisitas,
        ProporcionExcursiones: proporcionExcursiones,
        ProporcionTalleres: proporcionTalleres,
        CoberturaCategorias: coberturaCategorias,
    };
}

/**
 * Ejecuta la actualización y, si corresponde, reemplaza las paradas ordenadas.
 */
export async function updateGuideItineraryRequest(itinerary, changes = {}) {
    const itinerarioId = extractItineraryId(itinerary);

    if (!itinerarioId) {
        throw new Error("No se encontró el ID del itinerario.");
    }

    await actualizarItinerario(
        itinerarioId,
        buildItineraryUpdateDto(itinerary, changes)
    );

    const rawSelectedStops = hasOwn(changes, "selectedStops")
        ? changes.selectedStops
        : changes.stops;
    const hasStopsUpdate = Array.isArray(rawSelectedStops);

    if (hasStopsUpdate) {
        await reemplazarParadasItinerario(
            itinerarioId,
            construirParadasDto(rawSelectedStops)
        );
    }

    return { itinerarioId, hasStopsUpdate };
}
