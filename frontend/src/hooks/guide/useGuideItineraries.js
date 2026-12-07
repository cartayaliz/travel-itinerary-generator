import { useEffect, useState } from "react";

import {
    crearItinerario,
    generarItinerarioAutomatico,
    obtenerMisItinerarios,
    obtenerItinerarioPorId,
    obtenerParadasDeItinerario,
    asignarParadasAItinerario,
} from "../../services/itinerarioService";

const ORIGEN_ITINERARIO_MANUAL = 1;

/**
 * Obtiene los itinerarios del guía autenticado.
 */
async function consultarItinerarios() {
    const response = await obtenerMisItinerarios();

    if (!Array.isArray(response)) {
        throw new Error("La respuesta del servidor no es válida.");
    }

    return response;
}

function normalizarParametroEntero(valor) {
    if (valor === "" || valor == null) return null;
    const parsed = Number(valor);
    return Number.isInteger(parsed) ? parsed : null;
}

/**
 * Gestiona las operaciones de los itinerarios del guía.
 */
export function useGuideItineraries() {
    const [itineraries, setItineraries] = useState([]);
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    const [selectedItinerary, setSelectedItinerary] = useState(null);
    const [assignedStops, setAssignedStops] = useState([]);
    const [detailLoading, setDetailLoading] = useState(false);

    useEffect(() => {
        let active = true;

        consultarItinerarios()
            .then((data) => {
                if (active) setItineraries(data);
            })
            .catch((err) => {
                if (active) setError(err.message);
            })
            .finally(() => {
                if (active) setLoading(false);
            });

        return () => {
            active = false;
        };
    }, []);

    /**
     * Actualiza el listado después de una operación.
     */
    async function refresh() {
        try {
            setItineraries(await consultarItinerarios());
            return true;
        } catch (err) {
            setError(err.message || "No se pudo actualizar la lista.");
            return false;
        }
    }

    /**
     * Crea un itinerario manual o lo genera automáticamente para el guía actual.
     */
    async function createItinerary(itinerary) {
        setError("");
        setSuccess("");
        setSaving(true);

        try {
            const guideId = Number(localStorage.getItem("usuarioID"));

            if (!Number.isInteger(guideId) || guideId <= 0) {
                throw new Error("No se encontró el ID del guía.");
            }

            const isAuto = itinerary.mode === "auto";

            if (isAuto) {
                await generarItinerarioAutomatico({
                    CantidadTotal: normalizarParametroEntero(
                        itinerary.cantidadTotal ?? itinerary.cantidadActividades
                    ),
                    NivelEsfuerzoMaximo:
                        itinerary.nivelEsfuerzoMaximo ?? null,
                    TiposActividadPermitidos: Array.isArray(
                        itinerary.tiposActividadPermitidos
                    )
                        ? itinerary.tiposActividadPermitidos
                        : [],
                    CoberturaCategoriasMinima:
                        normalizarParametroEntero(
                            itinerary.coberturaCategoriasMinima
                        ) ?? 0,
                    GuiaID: guideId,
                    HoraInicio: itinerary.horaInicio ?? null,
                    HorarioCierre: itinerary.horarioCierre ?? null,
                });
            } else {
                await crearItinerario({
                    nombre: itinerary.nombre,
                    origen: ORIGEN_ITINERARIO_MANUAL,
                    guiaID: guideId,
                    cantidadActividades: normalizarParametroEntero(
                        itinerary.cantidadActividades
                    ),
                    proporcionVisitas: normalizarParametroEntero(
                        itinerary.proporcionVisitas
                    ),
                    proporcionExcursiones: normalizarParametroEntero(
                        itinerary.proporcionExcursiones
                    ),
                    proporcionTalleres: normalizarParametroEntero(
                        itinerary.proporcionTalleres
                    ),
                    coberturaCategorias: normalizarParametroEntero(
                        itinerary.coberturaCategorias
                    ),
                });
            }

            const updated = await refresh();

            if (!updated) {
                setSuccess(
                    isAuto
                        ? "Itinerary generated, but the list could not be refreshed."
                        : "Itinerary created, but the list could not be refreshed."
                );
            } else {
                setSuccess(
                    isAuto
                        ? "Itinerary generated automatically!"
                        : "Itinerary created successfully!"
                );
            }

            return true;
        } catch (err) {
            setError(
                err.message ||
                    (itinerary.mode === "auto"
                        ? "No se pudo generar el itinerario automáticamente."
                        : "No se pudo guardar el itinerario.")
            );
            return false;
        } finally {
            setSaving(false);
        }
    }

    /**
     * Carga el detalle del itinerario y las paradas asignadas en Itinerario_Parada.
     */
    async function viewItineraryDetails(itineraryId) {
        if (!itineraryId) return;

        setError("");
        setDetailLoading(true);

        try {
            const [detail, stops] = await Promise.all([
                obtenerItinerarioPorId(itineraryId),
                obtenerParadasDeItinerario(itineraryId),
            ]);

            setSelectedItinerary(detail ?? null);
            setAssignedStops(Array.isArray(stops) ? stops : []);
        } catch (err) {
            setError(err.message || "No se pudo cargar el detalle del itinerario.");
        } finally {
            setDetailLoading(false);
        }
    }

    /**
     * Cierra la vista de detalle del itinerario.
     */
    function closeItineraryDetails() {
        setSelectedItinerary(null);
        setAssignedStops([]);
    }

    /**
     * Asigna paradas existentes del catálogo al itinerario mediante Itinerario_Parada.
     */
    async function assignStopsToItinerary(itineraryId, stopsDto) {
        setError("");
        setSuccess("");
        setSaving(true);

        try {
            await asignarParadasAItinerario(itineraryId, stopsDto);
            const updatedStops = await obtenerParadasDeItinerario(itineraryId);
            setAssignedStops(Array.isArray(updatedStops) ? updatedStops : []);
            setSuccess("Stops assigned to itinerary successfully!");
            return true;
        } catch (err) {
            setError(err.message || "No se pudieron asignar las paradas.");
            return false;
        } finally {
            setSaving(false);
        }
    }

    return {
        itineraries,
        loading,
        saving,
        error,
        success,
        selectedItinerary,
        assignedStops,
        detailLoading,
        refresh,
        createItinerary,
        viewItineraryDetails,
        closeItineraryDetails,
        assignStopsToItinerary,
    };
}