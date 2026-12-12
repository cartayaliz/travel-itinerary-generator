import { useState } from "react";

import Button from "../../ui/Button";
import ItineraryEditor from "./ItineraryEditor";
import Alerts from "../../ui/Alerts";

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

            {/* MODAL DE CONFIRMACIÓN PERSONALIZADO */}
            {confirmEditId && (
                <div style={{
                    position: 'fixed', top: 0, left: 0, width: '100%', height: '100%',
                    backgroundColor: 'rgba(0,0,0,0.5)', display: 'flex', justifyContent: 'center', alignItems: 'center', zIndex: 1000
                }}>
                    <div style={{ background: 'white', padding: '2rem', borderRadius: '12px', width: '90%', maxWidth: '450px', textAlign: 'center' }}>
                        <h3 style={{ marginTop: 0, color: '#333' }}>¿Editar itinerario aprobado?</h3>
                        
                        <div style={{ margin: '1.5rem 0', textAlign: 'left' }}>
                            <Alerts 
                                mensaje="⚠️ Este itinerario ya está Aprobado. Si lo editas, volverá a estar Pendiente y el Jefe tendrá que revisarlo de nuevo." 
                                tipo="warning" 
                            />
                        </div>

                        <div style={{ display: 'flex', gap: '1rem', justifyContent: 'center' }}>
                            <Button 
                                texto="Cancelar" 
                                onClick={() => setConfirmEditId(null)} 
                            />
                            <Button 
                                texto="Sí, continuar" 
                                onClick={() => {
                                    setEditingId(confirmEditId);
                                    setConfirmEditId(null);
                                }} 
                            />
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
}

export default GuideItineraryList;