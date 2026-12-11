import { useState } from "react";

import Button from "../../ui/Button";
import ItineraryEditor from "./ItineraryEditor";

/**
 * Muestra los parámetros almacenados junto al itinerario.
 */
function ItineraryParameters({ itinerary }) {
    const total =
        itinerary.cantidadActividades ?? itinerary.CantidadActividades;
    const visits =
        itinerary.proporcionVisitas ?? itinerary.ProporcionVisitas;
    const excursions =
        itinerary.proporcionExcursiones ?? itinerary.ProporcionExcursiones;
    const workshops =
        itinerary.proporcionTalleres ?? itinerary.ProporcionTalleres;
    const coverage =
        itinerary.coberturaCategorias ?? itinerary.CoberturaCategorias;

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
 *
 * Permite mostrar opcionalmente el nombre del guía propietario.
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

                                        console.log("Datos del itinerario al editar:", itinerary);
                                    // Si ya está abierto, simplemente lo cerramos
                                    if (isEditing) {
                                        setEditingId(null);
                                        return;
                                    }

                                    // Verificamos el estado.
                                    const estadoActual = itinerary.estado || itinerary.status;
                                    const estaAprobado = estadoActual === "Aprobado" || estadoActual === "Approved";

                                    // Si está aprobado, mostramos advertencia
                                    if (estaAprobado) {
                                        const confirmar = window.confirm(
                                        "⚠️ Este itinerario ya está Aprobado.\n\nSi lo editas, volverá a estar Pendiente de revisión por el Jefe de Operaciones.\n\n¿Deseas continuar?"
                                        );
                                        if (!confirmar) return; // Si cancela, no abrimos el editor
                                    }

                                    // Si confirma la edicion o no estaba aprobado, abrimos el editor
                                    setEditingId(id);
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
        </div>
    );
}

export default GuideItineraryList;