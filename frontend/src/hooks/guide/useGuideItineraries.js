
import { useEffect, useState } from "react";
import {
    crearItinerario,
    obtenerMisItinerarios,
} from "../../services/itineraryService";

/**
 * Obtiene los itinerarios del guía identificado en la sesión.
 */
async function consultarItinerarios() {
    const guideId = Number(localStorage.getItem("usuarioID"));

    if (!Number.isInteger(guideId) || guideId <= 0) {
        throw new Error("No se encontró el ID del guía. Inicia sesión nuevamente.");
    }

    const response = await obtenerMisItinerarios();

    if (!Array.isArray(response)) {
        throw new Error("La respuesta del servidor no es válida.");
    }

    return response.filter((it) => Number(it.guiaID) === guideId);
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
     * Crea un itinerario manual para el guía actual.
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

            await crearItinerario({
                nombre: itinerary.nombre,
                origen: 1,
                guiaID: guideId,
                cantidadActividades: itinerary.cantidadActividades,
                proporcionVisitas: 30,
                proporcionExcursiones: 40,
                proporcionTalleres: 30,
                coberturaCategorias: 100,
            });

            const updated = await refresh();
            setSuccess(updated ? "Itinerary created successfully!" : "Itinerary created, but the list could not be refreshed.");
            return true;
        } catch (err) {
            setError(err.message || "No se pudo guardar el itinerario.");
            return false;
        } finally {
            setSaving(false);
        }
    }

    /**
     * Limpia los mensajes de la pestaña.
     */
    function clearMessages() {
        setError("");
        setSuccess("");
    }

    return {
        itineraries,
        loading,
        saving,
        error,
        success,
        createItinerary,
        clearMessages,
    };
}
