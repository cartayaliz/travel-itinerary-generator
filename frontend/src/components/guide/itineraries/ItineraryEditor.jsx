import { useEffect, useState } from "react";

import Alerts from "../../ui/Alerts";
import Button from "../../ui/Button";
import { obtenerParadasDeItinerario } from "../../../services/itinerarioService";
import ManualItineraryFields from "./ManualItineraryFields";
import { validateAndBuildManualPayload } from "./itineraryFormHelpers";

function getItineraryId(itinerary) {
    return itinerary?.itinerarioID ?? itinerary?.ItinerarioID ?? itinerary?.id;
}

function toInputValue(value) {
    return value == null ? "" : String(value);
}

function buildInitialFormState(itinerary) {
    return {
        name: itinerary?.nombre ?? itinerary?.Nombre ?? "",
        activitiesCount: toInputValue(
            itinerary?.cantidadActividades ?? itinerary?.CantidadActividades
        ),
        visitsProportion: toInputValue(
            itinerary?.proporcionVisitas ?? itinerary?.ProporcionVisitas
        ),
        excursionsProportion: toInputValue(
            itinerary?.proporcionExcursiones ?? itinerary?.ProporcionExcursiones
        ),
        workshopsProportion: toInputValue(
            itinerary?.proporcionTalleres ?? itinerary?.ProporcionTalleres
        ),
        categoryCoverage: toInputValue(
            itinerary?.coberturaCategorias ?? itinerary?.CoberturaCategorias
        ),
        selectedStops: [],
    };
}

function getStopId(stop) {
    return stop.paradaID ?? stop.ParadaID ?? stop.id;
}

/**
 * Editor de datos y paradas de un itinerario existente.
 * Permite agregar, quitar y reordenar paradas antes de guardar.
 */
function ItineraryEditor({
    itinerary,
    availableStops = [],
    saving = false,
    onSave,
    onCancel,
}) {
    const itineraryId = getItineraryId(itinerary);
    const [formState, setFormState] = useState(() => buildInitialFormState(itinerary));
    const [loadingStops, setLoadingStops] = useState(true);
    const [error, setError] = useState("");

    useEffect(() => {
        let active = true;

        async function loadStops() {
            setLoadingStops(true);
            setError("");

            try {
                const id = Number(itineraryId);
                if (!Number.isInteger(id) || id <= 0) {
                    throw new Error("El identificador del itinerario no es válido.");
                }

                const stops = await obtenerParadasDeItinerario(id);

                if (active) {
                    setFormState((current) => ({
                        ...current,
                        selectedStops: Array.isArray(stops) ? stops : [],
                    }));
                }
            } catch (err) {
                if (active) {
                    setError(err.message || "No se pudieron cargar las paradas.");
                }
            } finally {
                if (active) setLoadingStops(false);
            }
        }

        loadStops();

        return () => {
            active = false;
        };
    }, [itineraryId]);

    function handleFieldChange(field, value) {
        setFormState((current) => ({ ...current, [field]: value }));
        setError("");
    }

    function handleToggleStop(stop) {
        const stopId = getStopId(stop);

        setFormState((current) => {
            const exists = current.selectedStops.some(
                (item) => getStopId(item) === stopId
            );
            const nextStops = exists
                ? current.selectedStops.filter((item) => getStopId(item) !== stopId)
                : [...current.selectedStops, stop];
            return { ...current, selectedStops: nextStops };
        });
        setError("");
    }

    function moveStop(index, direction) {
        const targetIndex = index + direction;

        setFormState((current) => {
            if (
                targetIndex < 0 ||
                targetIndex >= current.selectedStops.length ||
                targetIndex === index
            ) {
                return current;
            }

            const copy = [...current.selectedStops];
            const [moved] = copy.splice(index, 1);
            copy.splice(targetIndex, 0, moved);
            return { ...current, selectedStops: copy };
        });
        setError("");
    }

    function setStopPosition(index, newPosition) {
        const desiredIndex = Number(newPosition) - 1;

        setFormState((current) => {
            if (
                !Number.isInteger(desiredIndex) ||
                desiredIndex < 0 ||
                desiredIndex >= current.selectedStops.length ||
                desiredIndex === index
            ) {
                return current;
            }

            const copy = [...current.selectedStops];
            const [moved] = copy.splice(index, 1);
            copy.splice(desiredIndex, 0, moved);
            return { ...current, selectedStops: copy };
        });
        setError("");
    }

    async function handleSubmit(event) {
        event.preventDefault();
        if (saving || loadingStops) return;

        setError("");

        const result = validateAndBuildManualPayload(formState);

        if (result.error) {
            setError(result.error);
            return;
        }

        const saved = await onSave(itinerary, result.payload);
        if (saved) onCancel();
    }

    return (
        <div className="form-container" style={{ marginTop: "1rem", width: "100%" }}>
            <h3>Edit Itinerary</h3>
            <Alerts mensaje={error} />

            <form onSubmit={handleSubmit}>
                <ManualItineraryFields
                    formState={formState}
                    onFieldChange={handleFieldChange}
                    availableStops={availableStops}
                    saving={saving || loadingStops}
                    onToggleStop={handleToggleStop}
                    onMoveStop={moveStop}
                    onSetStopPosition={setStopPosition}
                />

                {!loadingStops && formState.selectedStops.length === 0 && (
                    <p className="mode-hint">No stops selected. You can save an empty itinerary.</p>
                )}

                <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
                    <Button
                        texto={saving ? "Saving..." : "Save Changes"}
                        type="submit"
                        disabled={saving || loadingStops}
                    />
                    <Button
                        texto="Cancel"
                        type="button"
                        onClick={onCancel}
                        disabled={saving}
                    />
                </div>
            </form>
        </div>
    );
}

export default ItineraryEditor;
