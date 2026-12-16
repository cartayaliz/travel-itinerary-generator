import { useEffect, useState } from "react";

import { obtenerParadasDeItinerario } from "../../services/itinerarioService";
import { obtenerVisitasGuia, registrarVisita } from "../../services/visitasService";

function normalizarId(value) {
    const parsed = Number(value);
    return Number.isInteger(parsed) && parsed > 0 ? parsed : null;
}

/**
 * Carga las paradas de un itinerario del guía y permite registrar visitas.
 */
export function useGuideItineraryStops(itineraryId) {
    const [stops, setStops] = useState([]);
    const [visits, setVisits] = useState([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");
    const [savingStopId, setSavingStopId] = useState(null);

    const validItineraryId = normalizarId(itineraryId);

    async function refreshVisits() {
        const itineraryVisits = await obtenerVisitasGuia();
        setVisits(Array.isArray(itineraryVisits) ? itineraryVisits : []);
    }

    useEffect(() => {
        let active = true;

        async function loadItineraryData() {
            if (!validItineraryId) {
                setStops([]);
                setVisits([]);
                setError("");
                setSuccess("");
                return;
            }

            setLoading(true);
            setError("");
            setSuccess("");

            try {
                const [itineraryStops, itineraryVisits] = await Promise.all([
                    obtenerParadasDeItinerario(validItineraryId),
                    obtenerVisitasGuia(),
                ]);

                if (active) {
                    setStops(Array.isArray(itineraryStops) ? itineraryStops : []);
                    setVisits(Array.isArray(itineraryVisits) ? itineraryVisits : []);
                }
            } catch (err) {
                if (active) {
                    setStops([]);
                    setVisits([]);
                    setError(err.message || "No se pudieron cargar las paradas.");
                }
            } finally {
                if (active) setLoading(false);
            }
        }

        loadItineraryData();

        return () => {
            active = false;
        };
    }, [validItineraryId]);

    async function markStopAsVisited(stopID, userName) {
        setError("");
        setSuccess("");
        setSavingStopId(stopID);

        try {
            if (!validItineraryId) {
                throw new Error("Selecciona un itinerario válido.");
            }

            const paradaID = normalizarId(stopID);

            if (!paradaID) throw new Error("La parada no tiene un identificador válido.");
            if (!userName || String(userName).trim() === "") throw new Error("Indica el nombre de usuario del turista.");

            await registrarVisita({
                itinerarioID: validItineraryId,
                userName: String(userName).trim(),
                paradaID: paradaID,
            });

            await refreshVisits();
            setSuccess("Parada marcada como visitada.");
            return true;
        } catch (err) {
            setError(err.message || "No se pudo marcar la parada como visitada.");
            return false;
        } finally {
            setSavingStopId(null);
        }
    }

    return {
        stops,
        visits,
        loading,
        error,
        success,
        savingStopId,
        markStopAsVisited,
    };
}
