import { useEffect, useState } from "react";

import Button from "../ui/Button";
import { useGuideItineraries } from "../../hooks/guide/useGuideItineraries";
import { useGuideItineraryStops } from "../../hooks/guide/useGuideItineraryStops";
import { obtenerTuristasAsignados } from "../../services/itinerarioService";
import { esVisitaCompletada } from "../../services/turistaService";

function getItineraryId(itinerary) {
    return itinerary?.itinerarioID ?? itinerary?.ItinerarioID ?? itinerary?.id;
}

function getItineraryName(itinerary) {
    return itinerary?.nombre ?? itinerary?.Nombre ?? `Itinerario #${getItineraryId(itinerary)}`;
}

function getStopId(stop) {
    return stop?.paradaID ?? stop?.ParadaID ?? stop?.id;
}

function getStopName(stop) {
    return stop?.nombre ?? stop?.Nombre ?? `Parada #${getStopId(stop)}`;
}

function formatTime(time) {
    return time ? String(time).slice(0, 5) : "—";
}

function getStopSchedule(stop) {
    if (stop.horaInicio ?? stop.HoraInicio) {
        return `Start: ${formatTime(stop.horaInicio ?? stop.HoraInicio)}`;
    }

    const horarioApertura = stop.horarioApertura ?? stop.HorarioApertura;
    const horarioCierre = stop.horarioCierre ?? stop.HorarioCierre;

    if (horarioApertura || horarioCierre) {
        return `Hours: ${formatTime(horarioApertura)} - ${formatTime(horarioCierre)}`;
    }

    return "Schedule not available";
}

/**
 * Muestra las paradas de cada itinerario del guía y registra visitas.
 * Permite seleccionar un turista (por username) de los asignados al itinerario.
 */
function ItineraryStopsPanel({ onClose }) {
    const [selectedItineraryId, setSelectedItineraryId] = useState("");
    const [selectedUserName, setSelectedUserName] = useState("");
    const [availableTourists, setAvailableTourists] = useState([]);
    const [loadingTourists, setLoadingTourists] = useState(false);

    const {
        itineraries,
        loading: itinerariesLoading,
        error: itinerariesError,
    } = useGuideItineraries();

    const {
        stops,
        visits,
        loading,
        error,
        success,
        savingStopId,
        markStopAsVisited,
    } = useGuideItineraryStops(selectedItineraryId);

    const currentError = itinerariesError || error;

    // Cargar turistas asignados cuando cambia el itinerario
    useEffect(() => {
        let active = true;

        async function loadTourists() {
            if (!selectedItineraryId) {
                setAvailableTourists([]);
                setLoadingTourists(false);
                return;
            }

            const id = Number(selectedItineraryId);
            if (!Number.isInteger(id) || id <= 0) {
                setAvailableTourists([]);
                setLoadingTourists(false);
                return;
            }

            setLoadingTourists(true);

            try {
                const turistas = await obtenerTuristasAsignados(id);
                if (active) {
                    setAvailableTourists(Array.isArray(turistas) ? turistas : []);
                }
            } catch {
                if (active) setAvailableTourists([]);
            } finally {
                if (active) setLoadingTourists(false);
            }
        }

        loadTourists();

        return () => {
            active = false;
        };
    }, [selectedItineraryId]);

    const selectedItineraryID = Number(selectedItineraryId);
    const isValidItinerary = Number.isInteger(selectedItineraryID) && selectedItineraryID > 0;
    const isValidTourine = Boolean(selectedUserName && selectedUserName.trim() !== "");

    function isStopVisited(visit, itineraryID, userName, paradaID) {
        if (!visit) return false;

        const visitItineraryID =
            visit.itinerarioID ?? visit.ItinerarioID ?? visit.itinerarioId;
        const visitUserName =
            visit.turistaUserName ?? visit.TuristaUserName ?? visit.turistaUser;
        const visitStopID =
            visit.paradaID ?? visit.ParadaID ?? visit.paradaId;

        return (
            esVisitaCompletada(visit) &&
            Number(visitItineraryID) === Number(itineraryID) &&
            String(visitUserName) === String(userName) &&
            Number(visitStopID) === Number(paradaID)
        );
    }

    return (
        <div
            role="dialog"
            aria-modal="true"
            aria-labelledby="itinerary-stops-title"
            style={{
                position: "fixed",
                inset: 0,
                zIndex: 1000,
                background: "rgba(0, 0, 0, 0.45)",
                display: "flex",
                justifyContent: "flex-end",
            }}
        >
            <section
                className="dashboard-sidebar"
                style={{
                    width: "min(560px, 100vw)",
                    height: "100%",
                    overflowY: "auto",
                    background: "#fff",
                    color: "#111",
                    padding: "1.25rem",
                    boxShadow: "-4px 0 18px rgba(0, 0, 0, 0.25)",
                }}
            >
                <header
                    style={{
                        display: "flex",
                        alignItems: "center",
                        justifyContent: "space-between",
                        gap: "1rem",
                        marginBottom: "1rem",
                    }}
                >
                    <h3 id="itinerary-stops-title" style={{ margin: 0 }}>
                        Paradas por itinerario
                    </h3>
                    <Button texto="Cerrar" onClick={onClose} />
                </header>

                <div className="form-group" style={{ marginBottom: "0.75rem" }}>
                    <label htmlFor="guide-stops-itinerary">Itinerario</label>
                    <select
                        id="guide-stops-itinerary"
                        value={selectedItineraryId}
                        onChange={(event) => {
                            setSelectedItineraryId(event.target.value);
                            setSelectedUserName("");
                        }}
                        disabled={itinerariesLoading || itineraries.length === 0}
                    >
                        <option value="">
                            {itinerariesLoading ? "Cargando..." : "Selecciona un itinerario"}
                        </option>
                        {itineraries.map((itinerary) => {
                            const id = getItineraryId(itinerary);
                            return (
                                <option key={id} value={id}>
                                    {getItineraryName(itinerary)}
                                </option>
                            );
                        })}
                    </select>
                </div>

                {isValidItinerary && (
                    <div className="form-group" style={{ marginBottom: "0.75rem" }}>
                        <label htmlFor="guide-stops-tourist-username">
                            Turista (username)
                        </label>
                        <select
                            id="guide-stops-tourist-username"
                            value={selectedUserName}
                            onChange={(event) => setSelectedUserName(event.target.value)}
                            disabled={availableTourists.length === 0}
                        >
                            <option value="">
                                {loadingTourists ? "Cargando turistas..." : "Selecciona un turista"}
                            </option>
                            {(availableTourists ?? []).map((turista) => {
                                const userName =
                                    turista.userName ??
                                    turista.UserName ??
                                    turista.username ??
                                    "";
                                const nombre =
                                    turista.nombre ??
                                    turista.Nombre ??
                                    `Usuario ${userName}`;
                                return (
                                    <option key={userName} value={userName}>
                                        {nombre} ({userName})
                                    </option>
                                );
                            })}
                        </select>
                        <small className="mode-hint">
                            Solo se muestran turistas asignados a este itinerario.
                        </small>
                    </div>
                )}

                {currentError && (
                    <div className="alert-mensaje alert-error" role="alert">
                        {currentError}
                    </div>
                )}

                {success && (
                    <div className="alert-mensaje alert-exito" role="status">
                        {success}
                    </div>
                )}

                {!selectedItineraryId ? (
                    <p>Selecciona un itinerario para ver sus paradas.</p>
                ) : loading ? (
                    <p>Cargando paradas...</p>
                ) : stops.length === 0 ? (
                    <p>Este itinerario no tiene paradas asignadas.</p>
                ) : (
                    <ol style={{ listStyle: "none", padding: 0, margin: 0 }}>
                        {stops.map((stop, index) => {
                            const stopID = getStopId(stop);
                            const visitRecord = Array.isArray(visits)
                                ? visits.find(
                                      (v) =>
                                          Number(
                                              v.itinerarioID ??
                                                  v.ItinerarioID ??
                                                  v.itinerarioId
                                          ) === selectedItineraryID &&
                                          String(
                                              v.turistaUserName ??
                                                  v.TuristaUserName ??
                                                  v.turistaUser
                                          ) === String(selectedUserName) &&
                                          Number(
                                              v.paradaID ??
                                                  v.ParadaID ??
                                                  v.paradaId
                                          ) === Number(stopID)
                                  )
                                : undefined;

                            const visited =
                                isValidItinerary &&
                                isValidTourine &&
                                isStopVisited(
                                    visitRecord,
                                    selectedItineraryID,
                                    selectedUserName,
                                    stopID
                                );
                            const isSaving = savingStopId === stopID;

                            return (
                                <li
                                    key={stopID ?? index}
                                    style={{
                                        border: "1px solid #ddd",
                                        borderRadius: "8px",
                                        padding: "0.85rem",
                                        marginBottom: "0.75rem",
                                    }}
                                >
                                    <div
                                        style={{
                                            display: "flex",
                                            justifyContent: "space-between",
                                            gap: "0.75rem",
                                            alignItems: "flex-start",
                                        }}
                                    >
                                        <div>
                                            <strong>
                                                {index + 1}. {getStopName(stop)}
                                            </strong>
                                            <p style={{ margin: "0.35rem 0" }}>
                                                {getStopSchedule(stop)}
                                            </p>
                                            {(stop.tipoActividad ?? stop.TipoActividad) && (
                                                <small>
                                                    Tipo: {stop.tipoActividad ?? stop.TipoActividad}
                                                </small>
                                            )}
                                        </div>

                                        <span>{visited ? "Visitada" : "Pendiente"}</span>
                                    </div>

                                    <div style={{ marginTop: "0.75rem" }}>
                                        <Button
                                            texto={
                                                visited
                                                    ? "Visitada"
                                                    : isSaving
                                                      ? "Guardando..."
                                                      : "Marcar como visitada"
                                            }
                                            disabled={
                                                visited ||
                                                isSaving ||
                                                !isValidItinerary ||
                                                !isValidTourine ||
                                                stopID == null
                                            }
                                            onClick={() =>
                                                markStopAsVisited(stopID, selectedUserName)
                                            }
                                        />
                                    </div>
                                </li>
                            );
                        })}
                    </ol>
                )}
            </section>
        </div>
    );
}

export default ItineraryStopsPanel;
