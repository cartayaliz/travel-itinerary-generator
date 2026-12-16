import { useState } from "react";
import Button from "../../ui/Button";
import Alerts from "../../ui/Alerts";
import ManualItineraryFields from "./ManualItineraryFields";
import AutoItineraryFields from "./AutoItineraryFields";
import {
    getStopId,
    validateAndBuildAutoPayload,
    validateAndBuildManualPayload,
} from "./itineraryFormHelpers";

const INITIAL_STATE = {
    name: "",
    activitiesCount: "",
    visitsProportion: "",
    excursionsProportion: "",
    workshopsProportion: "",
    categoryCoverage: "",
    selectedStops: [],
    totalCount: "",
    allowedActivityTypes: [],
    maxEffortLevel: "",
    minCategoryCoverage: "0",
    startTime: "",
    closingTime: "",
    selectedPackageIds: [],
};

function ItineraryForm({
    onCreate,
    onCancel,
    saving,
    availableStops = [],
    availablePackages = [],
}) {
    const [mode, setMode] = useState("manual");
    const [formState, setFormState] = useState(INITIAL_STATE);
    const [error, setError] = useState("");

    const isAuto = mode === "auto";

    function handleFieldChange(field, value) {
        setFormState((prev) => ({ ...prev, [field]: value }));
        setError("");
    }

    function handleToggleStop(stop) {
        const stopId = getStopId(stop);

        setFormState((prev) => {
            const exists = prev.selectedStops.some(
                (item) => getStopId(item) === stopId
            );

            const nextStops = exists
                ? prev.selectedStops.filter(
                    (item) => getStopId(item) !== stopId
                )
                : [...prev.selectedStops, stop];

            return { ...prev, selectedStops: nextStops };
        });

        setError("");
    }

    function moveStop(index, direction) {
        const targetIndex = index + direction;

        setFormState((prev) => {
            if (
                targetIndex < 0 ||
                targetIndex >= prev.selectedStops.length
            ) {
                return prev;
            }

            const copy = [...prev.selectedStops];
            const [moved] = copy.splice(index, 1);
            copy.splice(targetIndex, 0, moved);

            return { ...prev, selectedStops: copy };
        });

        setError("");
    }

    function setStopPosition(index, newPosition) {
        const desiredIndex = Number(newPosition) - 1;

        setFormState((prev) => {
            if (
                !Number.isInteger(desiredIndex) ||
                desiredIndex < 0 ||
                desiredIndex >= prev.selectedStops.length ||
                desiredIndex === index
            ) {
                return prev;
            }

            const copy = [...prev.selectedStops];
            const [moved] = copy.splice(index, 1);
            copy.splice(desiredIndex, 0, moved);

            return { ...prev, selectedStops: copy };
        });

        setError("");
    }

    function handleToggleActivityType(typeValue) {
        setFormState((prev) => {
            const exists = prev.allowedActivityTypes.includes(typeValue);

            const nextTypes = exists
                ? prev.allowedActivityTypes.filter(
                    (item) => item !== typeValue
                )
                : [...prev.allowedActivityTypes, typeValue];

            return { ...prev, allowedActivityTypes: nextTypes };
        });

        setError("");
    }

    function handleTogglePackage(packageId) {
        const id = Number(packageId);

        setFormState((prev) => {
            const exists = prev.selectedPackageIds.includes(id);

            const nextIds = exists
                ? prev.selectedPackageIds.filter((item) => item !== id)
                : [...prev.selectedPackageIds, id];

            return { ...prev, selectedPackageIds: nextIds };
        });

        setError("");
    }

    async function handleSubmit(event) {
        event.preventDefault();

        if (saving) return;

        setError("");

        const result = isAuto
            ? validateAndBuildAutoPayload(formState)
            : validateAndBuildManualPayload(formState);

        if (result.error) {
            setError(result.error);
            return;
        }

        const created = await onCreate(result.payload);

        if (created) {
            setMode("manual");
            setFormState(INITIAL_STATE);
            setError("");
            onCancel();
        }
    }

    return (
        <div className="form-container">
            <h3>
                {isAuto
                    ? "Generate Automatic Itinerary"
                    : "Create New Itinerary"}
            </h3>

            <div
                className="mode-selector"
                role="group"
                aria-label="Creation mode"
            >
                <button
                    type="button"
                    className={`mode-btn ${!isAuto ? "mode-btn--active" : ""}`}
                    aria-pressed={!isAuto}
                    onClick={() => {
                        setMode("manual");
                        setError("");
                    }}
                    disabled={saving}
                >
                    Manual
                </button>

                <button
                    type="button"
                    className={`mode-btn ${isAuto ? "mode-btn--active" : ""}`}
                    aria-pressed={isAuto}
                    onClick={() => {
                        setMode("auto");
                        setError("");
                    }}
                    disabled={saving}
                >
                    Automatic
                </button>
            </div>

            <p className="mode-hint">
                {isAuto
                    ? "Generates stops automatically from total count, allowed activity types, effort limit, category coverage, and schedule."
                    : "Creates a manual itinerary with your parameters, selected activities/attractions, and custom order."}
            </p>

            <Alerts mensaje={error} />

            <form onSubmit={handleSubmit}>
                {isAuto ? (
                    <AutoItineraryFields
                        formState={formState}
                        onFieldChange={handleFieldChange}
                        onToggleActivityType={handleToggleActivityType}
                        availablePackages={availablePackages}
                        onTogglePackage={handleTogglePackage}
                    />
                ) : (
                    <ManualItineraryFields
                        formState={formState}
                        onFieldChange={handleFieldChange}
                        availableStops={availableStops}
                        saving={saving}
                        onToggleStop={handleToggleStop}
                        onMoveStop={moveStop}
                        onSetStopPosition={setStopPosition}
                    />
                )}

                <div
                    style={{
                        marginTop: "1rem",
                        display: "flex",
                        gap: "1rem",
                    }}
                >
                    <Button
                        texto={
                            saving
                                ? isAuto
                                    ? "Generating..."
                                    : "Saving..."
                                : isAuto
                                    ? "Generate"
                                    : "Save"
                        }
                        type="submit"
                        disabled={saving}
                    />

                    <Button
                        texto="Cancel"
                        type="button"
                        onClick={onCancel}
                    />
                </div>
            </form>
        </div>
    );
}

export default ItineraryForm;
