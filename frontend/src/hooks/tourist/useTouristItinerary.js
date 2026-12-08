
import { useEffect, useMemo, useState } from "react";

import {
    obtenerMisItinerarios,
    obtenerMisVisitas,
    esVisitaCompletada,
} from "../../services/turistaService";

/**
 * Gestiona los itinerarios del turista y el estado de sus visitas.
 */
export function useTouristItinerary() {
    const [itineraries, setItineraries] = useState([]);
    const [visits, setVisits] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    useEffect(() => {
        let active = true;

        async function loadData() {
            try {
                const [myItineraries, myVisits] = await Promise.all([
                    obtenerMisItinerarios(),
                    obtenerMisVisitas(),
                ]);

                if (!active) return;

                setItineraries(
                    Array.isArray(myItineraries) ? myItineraries : []
                );

                setVisits(
                    Array.isArray(myVisits) ? myVisits : []
                );
            } catch (err) {
                if (active) {
                    setError(err.message || "Could not load your itinerary.");
                }
            } finally {
                if (active) setLoading(false);
            }
        }

        loadData();

        return () => {
            active = false;
        };
    }, []);

    // Indexa las visitas por itinerario y parada para evitar búsquedas repetidas.
    const visitStatuses = useMemo(() => {
        const statuses = new Map();

        visits.forEach((visit) => {
            const key = `${visit.itinerarioID}:${visit.paradaID}`;

            if (!statuses.has(key)) {
                statuses.set(
                    key,
                    esVisitaCompletada(visit) ? "Completed" : "Abandoned"
                );
            }
        });

        return statuses;
    }, [visits]);

    /**
     * Obtiene el estado de visita correspondiente a una parada.
     */
    function getVisitStatus(itineraryID, stopID) {
        return visitStatuses.get(`${itineraryID}:${stopID}`) ?? null;
    }

    return {
        itineraries,
        loading,
        error,
        getVisitStatus,
    };
}
