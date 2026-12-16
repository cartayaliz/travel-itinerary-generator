import { useEffect, useState } from "react";

import {
    obtenerItinerarioPorId,
    obtenerParadasDeItinerario,
    asignarParadasAItinerario,
} from "../../services/itinerarioService";
import { createGuideItineraryRequest } from "./createGuideItinerary";
import {
    consultarItinerarios,
    extractItineraryId,
} from "./guideItineraryUtils";
import { updateGuideItineraryRequest } from "./updateGuideItinerary";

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
            const guideId = Number(sessionStorage.getItem("usuarioID"));

            if (!Number.isInteger(guideId) || guideId <= 0) {
                throw new Error("No se encontró el ID del guía.");
            }

            const isAuto = itinerary.mode === "auto";
            await createGuideItineraryRequest(itinerary, guideId);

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
     * Actualiza los datos del itinerario y, si se envían, reemplaza sus paradas.
     *
     * `changes.selectedStops` contiene las paradas en el orden deseado. Una
     * lista vacía elimina todas las paradas; si se omite, las paradas no cambian.
     */
    async function updateItinerary(itinerary, changes = {}) {
        setError("");
        setSuccess("");
        setSaving(true);

        try {
            const { itinerarioId, hasStopsUpdate } =
                await updateGuideItineraryRequest(itinerary, changes);

            if (hasStopsUpdate) {
                if (extractItineraryId(selectedItinerary) === itinerarioId) {
                    const updatedStops = await obtenerParadasDeItinerario(itinerarioId);
                    setAssignedStops(Array.isArray(updatedStops) ? updatedStops : []);
                }
            }

            const updated = await refresh();

            if (updated) {
                setSuccess("Itinerary updated successfully!");
            } else {
                setSuccess("Itinerary updated, but the list could not be refreshed.");
            }

            return true;
        } catch (err) {
            setError(err.message || "No se pudo actualizar el itinerario.");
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
        updateItinerary,
        viewItineraryDetails,
        closeItineraryDetails,
        assignStopsToItinerary,
    };
}
