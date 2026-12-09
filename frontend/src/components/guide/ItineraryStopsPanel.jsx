import { useState } from "react";

import Button from "../ui/Button";
import { useGuideItineraries } from "../../hooks/guide/useGuideItineraries";
import { useGuideItineraryStops } from "../../hooks/guide/useGuideItineraryStops";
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

function getStopIdAsNumber(value) {
    const parsed = Number(value);
    return Number.isInteger(parsed) && parsed > 0 ? parsed : null;
}

function isSameId(a, b) {
    return Number(a) === Number(b);
}

function isStopVisited(visits, itineraryID, touristID, paradaID) {
    const numericTouristID = getStopIdAsNumber(touristID);
    if (!numericTouristID) return false;

    return visits.some((visit) => {
        const visitItineraryID =
            visit.itinerarioID ?? visit.ItinerarioID ?? visit.itinerarioId;
        const visitTouristID =
            visit.turistaID ?? visit.TuristaID ?? visit.turistaId;
        const visitStopID =
            visit.paradaID ?? visit.ParadaID ?? visit.paradaId;

        return (
            esVisitaCompletada(visit) &&
            isSameId(visitItineraryID, itineraryID) &&
            isSameId(visitTouristID, numericTouristID) &&
            isSameId(visitStopID, paradaID)
        );
    });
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
 */
function ItineraryStopsPanel({ onClose }) {
    const [selectedItineraryId, setSelectedItineraryId] = useState("");
    const [touristID, setTouristID] = useState("");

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

    const selectedItineraryID = getStopIdAsNumber(selectedItineraryId);
    const numericTouristID = getStopIdAsNumber(touristID);
    const currentError = itinerariesError || error;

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
                        onChange={(event) => setSelectedItineraryId(event.target.value)}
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

                <div className="form-group" style={{ marginBottom: "1rem" }}>
                    <label htmlFor="guide-stops-tourist-id">
                        ID del turista asignado
                    </label>
                    <input
                        id="guide-stops-tourist-id"
                        type="number"
                        min="1"
                        value={touristID}
                        onChange={(event) => setTouristID(event.target.value)}
                        placeholder="Ej. 12"
                    />
                    <small className="mode-hint">
                        La visita se registra para este turista del itinerario.
                    </small>
                </div>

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
                            const visited =
                                selectedItineraryID != null &&
                                isStopVisited(
                                    visits,
                                    selectedItineraryID,
                                    numericTouristID,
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
                                                !numericTouristID ||
                                                stopID == null
                                            }
                                            onClick={() =>
                                                markStopAsVisited(stopID, numericTouristID)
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
