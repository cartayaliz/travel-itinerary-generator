
import { useEffect, useState } from "react";

import { obtenerTodosLosItinerarios } from "../../services/itinerarioService";

/**
 * Obtiene todos los itinerarios y excluye los pertenecientes al guía actual.
 */
export function useOtherGuidesItineraries() {
    const [itineraries, setItineraries] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    useEffect(() => {
        let active = true;

        async function loadItineraries() {
            try {
                const guideId = Number(sessionStorage.getItem("usuarioID"));

                if (!Number.isInteger(guideId) || guideId <= 0) {
                    throw new Error("Could not identify the current guide.");
                }

                const data = await obtenerTodosLosItinerarios();

                if (!Array.isArray(data)) {
                    throw new Error("Invalid itineraries response.");
                }

                const otherGuides = data.filter((itinerary) => (
                    Number(itinerary.guiaID ?? itinerary.GuiaID) !== guideId
                ));

                if (active) setItineraries(otherGuides);
            } catch (err) {
                if (active) {
                    setError(
                        err.message || "Could not load other guides' itineraries."
                    );
                }
            } finally {
                if (active) setLoading(false);
            }
        }

        loadItineraries();

        return () => {
            active = false;
        };
    }, []);

    return { itineraries, loading, error };
}
