
import { useCallback, useEffect, useState } from "react";

import {
    obtenerMisItinerarios,
    obtenerMisSolicitudes,
    solicitarModificacion,
} from "../../services/turistaService";

/**
 * Gestiona la carga, validación y envío de solicitudes de modificación.
 */
export function useModificationRequest() {
    const [itineraries, setItineraries] = useState([]);
    const [requests, setRequests] = useState([]);

    const [itineraryID, setItineraryID] = useState("");
    const [reason, setReason] = useState("");

    const [loading, setLoading] = useState(true);
    const [submitting, setSubmitting] = useState(false);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    /**
     * Carga los itinerarios y el historial del turista.
     */
    const loadData = useCallback(async () => {
        setError("");

        try {
            const [myItineraries, myRequests] = await Promise.all([
                obtenerMisItinerarios(),
                obtenerMisSolicitudes(),
            ]);

            setItineraries(
                Array.isArray(myItineraries) ? myItineraries : []
            );

            setRequests(
                Array.isArray(myRequests) ? myRequests : []
            );

            return true;
        } catch (err) {
            setError(err.message || "Could not load your requests.");
            return false;
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        loadData();
    }, [loadData]);

    /**
     * Limpia los mensajes cuando el usuario modifica el formulario.
     */
    function clearMessages() {
        setError("");
        setSuccess("");
    }

    /**
     * Actualiza el itinerario seleccionado.
     */
    function changeItinerary(value) {
        setItineraryID(value);
        clearMessages();
    }

    /**
     * Actualiza el motivo de la solicitud.
     */
    function changeReason(value) {
        setReason(value);
        clearMessages();
    }

    /**
     * Valida y envía una solicitud de modificación.
     */
    async function submitRequest() {
        clearMessages();

        if (!itineraryID) {
            setError("Please select the itinerary you want to change.");
            return;
        }

        if (!reason.trim()) {
            setError("Please explain why you want to change this itinerary.");
            return;
        }

        setSubmitting(true);

        try {
            await solicitarModificacion({
                itinerarioID: Number(itineraryID),
                motivo: reason.trim(),
            });

            setItineraryID("");
            setReason("");

            const refreshed = await loadData();

            setSuccess(
                refreshed
                    ? "Your request has been sent to your guide."
                    : "Your request was sent, but the history could not be refreshed."
            );
        } catch (err) {
            setError(err.message || "Could not send the request.");
        } finally {
            setSubmitting(false);
        }
    }

    return {
        itineraries,
        requests,
        itineraryID,
        reason,
        loading,
        submitting,
        error,
        success,
        changeItinerary,
        changeReason,
        submitRequest,
    };
}
