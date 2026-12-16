import { useState } from "react";

import Button from "../../ui/Button";
import ItineraryEditor from "./ItineraryEditor";
import Alerts from "../../ui/Alerts";
import ConfirmModal from "../../ui/ConfirmModal";

/**
 * Muestra los parámetros almacenados junto al itinerario.
 */
function ItineraryParameters({ itinerary }) {
    const total = itinerary.cantidadActividades ?? itinerary.CantidadActividades;
    const visits = itinerary.proporcionVisitas ?? itinerary.ProporcionVisitas;
    const excursions = itinerary.proporcionExcursiones ?? itinerary.ProporcionExcursiones;
    const workshops = itinerary.proporcionTalleres ?? itinerary.ProporcionTalleres;
    const coverage = itinerary.coberturaCategorias ?? itinerary.CoberturaCategorias;

    const hasAnyParam = [total, visits, excursions, workshops, coverage].some(
        (value) => value != null
    );

    if (!hasAnyParam) {
        return null;
    }

    return (
        <div className="itinerary-params">
            <p>
                <strong>Activities target:</strong> {total ?? "—"}
                {" · "}
                <strong>Category coverage:</strong>{" "}
                {coverage != null ? `${coverage}%` : "—"}
            </p>
            <p>
                <strong>Mix (Visits / Excursions / Workshops):</strong>{" "}
                {visits ?? "—"} / {excursions ?? "—"} / {workshops ?? "—"}
            </p>
        </div>
    );
}

/**
 * Presenta una lista de itinerarios del área del guía.
 */
function GuideItineraryList({
    itineraries = [],
    loading,
    emptyMessage,
    showGuide = false,
    onViewDetails,
    editable = false,
    availableStops = [],
    saving = false,
    onSave,
}) {
    const [editingId, setEditingId] = useState(null);
    const [confirmEditId, setConfirmEditId] = useState(null);

    if (loading) {
        return <p>Loading itineraries...</p>;
    }

    if (itineraries.length === 0) {
        return <p>{emptyMessage}</p>;
    }

    const canEdit = editable && typeof onSave === "function";

    return (
        <div className="itinerary-list">
            {itineraries.map((itinerary) => {
                const id =
                    itinerary.itinerarioID ??
                    itinerary.ItinerarioID ??
                    itinerary.itinerarioId ??
                    itinerary.id;
                const guideId = itinerary.guiaID ?? itinerary.GuiaID;
                const name = itinerary.nombre ?? itinerary.Nombre;

                const guideName =
                    itinerary.nombreGuia
                    ?? itinerary.NombreGuia
                    ?? (guideId ? `Guide #${guideId}` : "Unknown Guide");

                const isEditing = editingId === id;

                return (
                    <article
                        key={id}
                        className="itinerary-card"
                        style={{ flexWrap: "wrap", width: "100%" }}
                    >
                        <div className="itinerary-info" style={{ flex: "1 1 240px" }}>
                            <h3>{name}</h3>

                            {showGuide && (
                                <p>
                                    Guide: <strong>{guideName}</strong>
                                </p>
                            )}

                            <ItineraryParameters itinerary={itinerary} />
                        </div>

                        <div style={{ display: "flex", gap: "8px", flexWrap: "wrap" }}>
                            <Button
                                texto="View details"
                                onClick={() => onViewDetails(id)}
                            />

                            {canEdit && (
                                <Button
                                    texto={isEditing ? "Close editor" : "Edit"}
                                    onClick={() => {
                                        if (isEditing) {
                                            setEditingId(null);
                                            return;
                                        }

                                        const estadoActual = itinerary.estado || itinerary.status;
                                        const estaAprobado = estadoActual === "Aprobado" || estadoActual === "Approved";

                                        if (estaAprobado) {
                                            setConfirmEditId(id); 
                                        } else {
                                            setEditingId(id);
                                        }
                                    }}
                                    disabled={saving}
                                />
                            )}
                        </div>

                        {isEditing && canEdit && (
                            <ItineraryEditor
                                itinerary={itinerary}
                                availableStops={availableStops}
                                saving={saving}
                                onSave={onSave}
                                onCancel={() => setEditingId(null)}
                            />
                        )}
                    </article>
                );
            })}

            {/* MODAL DE CONFIRMACIÓN REUTILIZABLE */}
            {confirmEditId && (
                <ConfirmModal
                    title="¿Editar itinerario aprobado?"
                    confirmText="Sí, continuar"
                    onConfirm={() => {
                        setEditingId(confirmEditId);
                        setConfirmEditId(null);
                    }}
                    onCancel={() => setConfirmEditId(null)}
                >
                    {/* Aquí le pasamos la alerta amarilla como children */}
                    <Alerts 
                        mensaje="⚠️ Este itinerario ya está Aprobado. Si lo editas, volverá a estar En Revisión y el Jefe tendrá que revisarlo de nuevo."
                        tipo="warning" 
                    />
                </ConfirmModal>
            )}
        </div>
    );
}

export default GuideItineraryList;