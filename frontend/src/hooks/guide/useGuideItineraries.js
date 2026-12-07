
import { useEffect, useState } from "react";

import {
    crearItinerario,
    obtenerMisItinerarios,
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
     *
     * Las estadísticas de generación automática no se inventan
     * para itinerarios creados manualmente.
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
                origen: ORIGEN_ITINERARIO_MANUAL,
                guiaID: guideId,
                cantidadActividades: itinerary.cantidadActividades,
                proporcionVisitas: null,
                proporcionExcursiones: null,
                proporcionTalleres: null,
                coberturaCategorias: null,
            });

            const updated = await refresh();

            setSuccess(
                updated
                    ? "Itinerary created successfully!"
                    : "Itinerary created, but the list could not be refreshed."
            );

            return true;
        } catch (err) {
            setError(err.message || "No se pudo guardar el itinerario.");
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
        createItinerary,
    };
}
