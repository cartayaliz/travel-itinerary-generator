import { useEffect, useState } from "react";

import {
    obtenerSolicitudesModificacionGuia,
    responderSolicitudModificacion,
} from "../../services/modificacionesService";

function normalizarLista(response) {
    if (Array.isArray(response)) return response;
    return response?.items ?? response?.data ?? [];
}

/**
 * Consulta las solicitudes de modificación hechas por turistas.
 */
export function useGuideModificationRequests() {
    const [requests, setRequests] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [respondingId, setRespondingId] = useState(null);

    async function refresh() {
        setLoading(true);
        setError("");

        try {
            const data = await obtenerSolicitudesModificacionGuia();
            setRequests(normalizarLista(data));
            return true;
        } catch (err) {
            setError(err.message || "No se pudieron cargar las solicitudes.");
            return false;
        } finally {
            setLoading(false);
        }
    }

    async function respondToRequest(modificacionID, estado) {
        setError("");
        setRespondingId(modificacionID);

        try {
            await responderSolicitudModificacion(modificacionID, estado);
            await refresh();
            return true;
        } catch (err) {
            setError(err.message || "No se pudo responder la solicitud.");
            return false;
        } finally {
            setRespondingId(null);
        }
    }

    useEffect(() => {
        let active = true;

        async function loadRequests() {
            try {
                const data = await obtenerSolicitudesModificacionGuia();
                if (active) setRequests(normalizarLista(data));
            } catch (err) {
                if (active) {
                    setError(
                        err.message || "No se pudieron cargar las solicitudes."
                    );
                }
            } finally {
                if (active) setLoading(false);
            }
        }

        loadRequests();

        return () => {
            active = false;
        };
    }, []);

    return {
        requests,
        loading,
        error,
        respondingId,
        refresh,
        respondToRequest,
    };
}
