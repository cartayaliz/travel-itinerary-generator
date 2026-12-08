
import { useEffect, useState } from "react";

import {
    obtenerItinerarioPorId,
    obtenerParadasDeItinerario,
} from "../../services/itinerarioService";

/**
 * Gestiona la consulta de los detalles y las paradas de un itinerario.
 */
export function useGuideItineraryDetail(id) {
    const [itinerary, setItinerary] = useState(null);
    const [stops, setStops] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    useEffect(() => {
        let active = true;

        async function loadDetail() {
            setLoading(true);
            setError("");
            setItinerary(null);
            setStops([]);

            try {
                const itineraryId = Number(id);

                if (!Number.isInteger(itineraryId) || itineraryId <= 0) {
                    throw new Error("Invalid itinerary identifier.");
                }

                const [detail, itineraryStops] = await Promise.all([
                    obtenerItinerarioPorId(itineraryId),
                    obtenerParadasDeItinerario(itineraryId),
                ]);

                if (!detail) {
                    throw new Error("Itinerary not found.");
                }

                if (!Array.isArray(itineraryStops)) {
                    throw new Error("Invalid itinerary stops response.");
                }

                if (active) {
                    setItinerary(detail);
                    setStops(itineraryStops);
                }
            } catch (err) {
                if (active) {
                    setError(err.message || "Could not load itinerary details.");
                }
            } finally {
                if (active) setLoading(false);
            }
        }

        loadDetail();

        return () => {
            active = false;
        };
    }, [id]);

    return {
        itinerary,
        stops,
        loading,
        error,
    };
}
