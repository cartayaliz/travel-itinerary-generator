import {
    asignarParadasAItinerario,
    crearItinerario,
    generarItinerarioAutomatico,
} from "../../services/itinerarioService";
import {
    normalizarParametroEntero,
    resolveCreatedItineraryId,
} from "./guideItineraryUtils";

const ORIGEN_ITINERARIO_MANUAL = 1;

/**
 * Ejecuta la creación (o generación automática) del itinerario.
 */
export async function createGuideItineraryRequest(itinerary, guideId) {
    if (itinerary.mode === "auto") {
        const paquetesID = Array.isArray(itinerary.selectedPackageIds)
            ? itinerary.selectedPackageIds
            : Array.isArray(itinerary.PaquetesID)
                ? itinerary.PaquetesID
                : [];

        return await generarItinerarioAutomatico({
            CantidadTotal: normalizarParametroEntero(
                itinerary.cantidadTotal ?? itinerary.cantidadActividades
            ),
            NivelEsfuerzoMaximo: itinerary.nivelEsfuerzoMaximo ?? null,
            TiposActividadPermitidos: Array.isArray(itinerary.tiposActividadPermitidos)
                ? itinerary.tiposActividadPermitidos
                : [],
            CoberturaCategoriasMinima:
                normalizarParametroEntero(itinerary.coberturaCategoriasMinima) ?? 0,
            GuiaID: guideId,
            HoraInicio: itinerary.horaInicio ?? null,
            HorarioCierre: itinerary.horarioCierre ?? null,
            PaquetesID: paquetesID,
        });
    }

    const createdItinerary = await crearItinerario({
        nombre: itinerary.nombre,
        origen: ORIGEN_ITINERARIO_MANUAL,
        guiaID: guideId,
        cantidadActividades: normalizarParametroEntero(
            itinerary.cantidadActividades
        ),
        proporcionVisitas: normalizarParametroEntero(itinerary.proporcionVisitas),
        proporcionExcursiones: normalizarParametroEntero(
            itinerary.proporcionExcursiones
        ),
        proporcionTalleres: normalizarParametroEntero(itinerary.proporcionTalleres),
        coberturaCategorias: normalizarParametroEntero(itinerary.coberturaCategorias),
    });

    const selectedStops = Array.isArray(itinerary.selectedStops)
        ? itinerary.selectedStops
        : [];

    if (selectedStops.length === 0) return createdItinerary;

    const createdId = await resolveCreatedItineraryId(
        createdItinerary,
        itinerary.nombre,
        guideId
    );

    if (!createdId) {
        throw new Error(
            "El itinerario se creó, pero no se recibió un ID válido para asignar las paradas."
        );
    }

    const stopsDto = selectedStops.map((stop, index) => ({
        ParadaID: Number(stop.paradaID ?? stop.ParadaID ?? stop.id),
        Orden: index + 1,
    }));

    await asignarParadasAItinerario(createdId, stopsDto);

    return createdItinerary;
}
