import { useState } from "react";
import Input from "../../ui/Input";
import Button from "../../ui/Button";
import Alerts from "../../ui/Alerts";

const ACTIVITY_TYPES = [
    { label: "Visit", value: "Visita" },
    { label: "Excursion", value: "Excursion" },
    { label: "Workshop", value: "Taller" },
];

const EFFORT_LEVELS = [
    { label: "No maximum limit", value: "" },
    { label: "Low", value: "Bajo" },
    { label: "Medium", value: "Medio" },
    { label: "High", value: "Alto" },
];

function parseOptionalInt(raw) {
    if (String(raw).trim() === "") return null;
    const parsed = Number(raw);
    return Number.isInteger(parsed) ? parsed : NaN;
}

function normalizeTimeOnly(raw) {
    if (!raw || String(raw).trim() === "") return null;
    const value = String(raw).trim();
    return value.length === 5 ? `${value}:00` : value;
}

/**
 * Formulario para crear un itinerario de forma manual o automática.
 *
 * @param {Object} props Propiedades del formulario.
 * @param {Function} props.onCreate Acción de creación o generación.
 * @param {Function} props.onCancel Acción para cerrar el formulario.
 * @param {boolean} props.saving Indica si se está procesando la solicitud.
 */
function ItineraryForm({ onCreate, onCancel, saving }) {
    const [mode, setMode] = useState("manual"); // "manual" | "auto"
    const [name, setName] = useState("");
    const [activitiesCount, setActivitiesCount] = useState("");

    // Parámetros modo manual
    const [visitsProportion, setVisitsProportion] = useState("");
    const [excursionsProportion, setExcursionsProportion] = useState("");
    const [workshopsProportion, setWorkshopsProportion] = useState("");
    const [categoryCoverage, setCategoryCoverage] = useState("");

    // Parámetros modo automático (ItineraryGenerationParametersDto)
    const [totalCount, setTotalCount] = useState("");
    const [allowedActivityTypes, setAllowedActivityTypes] = useState([]);
    const [maxEffortLevel, setMaxEffortLevel] = useState("");
    const [minCategoryCoverage, setMinCategoryCoverage] = useState("0");
    const [startTime, setStartTime] = useState("");
    const [closingTime, setClosingTime] = useState("");

    const [error, setError] = useState("");

    const isAuto = mode === "auto";

    function resetFields() {
        setMode("manual");
        setName("");
        setActivitiesCount("");
        setVisitsProportion("");
        setExcursionsProportion("");
        setWorkshopsProportion("");
        setCategoryCoverage("");
        setTotalCount("");
        setAllowedActivityTypes([]);
        setMaxEffortLevel("");
        setMinCategoryCoverage("0");
        setStartTime("");
        setClosingTime("");
        setError("");
    }

    function handleToggleActivityType(typeValue) {
        setAllowedActivityTypes((current) =>
            current.includes(typeValue)
                ? current.filter((item) => item !== typeValue)
                : [...current, typeValue]
        );
        setError("");
    }

    /**
     * Valida y envía los datos según el modo seleccionado.
     *
     * @param {Event} event Evento de envío.
     */
    async function handleSubmit(event) {
        event.preventDefault();
        if (saving) return;
        setError("");

        if (isAuto) {
            const total = parseOptionalInt(totalCount);
            const minCoverage = parseOptionalInt(minCategoryCoverage);

            if (Number.isNaN(total) || total === null || total <= 0) {
                setError("Enter a valid total number of activities greater than 0.");
                return;
            }

            if (allowedActivityTypes.length === 0) {
                setError("Select at least one allowed activity type.");
                return;
            }

            if (
                Number.isNaN(minCoverage) ||
                minCoverage === null ||
                minCoverage < 0 ||
                minCoverage > 100
            ) {
                setError("Minimum category coverage must be between 0 and 100.");
                return;
            }

            const created = await onCreate({
                mode: "auto",
                nombre: name.trim(),
                cantidadTotal: total,
                tiposActividadPermitidos: allowedActivityTypes,
                nivelEsfuerzoMaximo: maxEffortLevel || null,
                coberturaCategoriasMinima: minCoverage,
                horaInicio: normalizeTimeOnly(startTime),
                horarioCierre: normalizeTimeOnly(closingTime),
            });

            if (created) {
                resetFields();
                onCancel();
            }
            return;
        }

        const count = Number(activitiesCount);

        if (!name.trim() || !String(activitiesCount).trim()) {
            setError("Please fill all fields.");
            return;
        }

        if (!Number.isInteger(count) || count <= 0) {
            setError("Enter a valid number of activities.");
            return;
        }

        const visits = parseOptionalInt(visitsProportion);
        const excursions = parseOptionalInt(excursionsProportion);
        const workshops = parseOptionalInt(workshopsProportion);
        const coverage = parseOptionalInt(categoryCoverage);

        if (
            [visits, excursions, workshops, coverage].some((val) =>
                Number.isNaN(val)
            )
        ) {
            setError("All numeric parameters must be whole numbers.");
            return;
        }

        if (
            [visits, excursions, workshops].some(
                (val) => val !== null && val < 0
            )
        ) {
            setError("Activity proportions cannot be negative.");
            return;
        }

        if (coverage !== null && (coverage < 0 || coverage > 100)) {
            setError("Category coverage must be between 0 and 100.");
            return;
        }

        const created = await onCreate({
            mode: "manual",
            nombre: name.trim(),
            cantidadActividades: count,
            proporcionVisitas: visits,
            proporcionExcursiones: excursions,
            proporcionTalleres: workshops,
            coberturaCategorias: coverage,
        });

        if (created) {
            resetFields();
            onCancel();
        }
    }

    return (
        <div className="form-container">
            <h3>{isAuto ? "Generate Automatic Itinerary" : "Create New Itinerary"}</h3>

            <div className="mode-selector" role="group" aria-label="Creation mode">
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
                    : "Creates a manual itinerary with your parameters so you can assign stops afterwards."}
            </p>

            <Alerts mensaje={error} />

            <form onSubmit={handleSubmit}>
                {!isAuto && (
                    <Input
                        label="Itinerary Name"
                        placeholder="Havana Adventure"
                        value={name}
                        onChange={(event) => {
                            setName(event.target.value);
                            setError("");
                        }}
                        required
                    />
                )}

                {isAuto ? (
                    <>
                        <Input
                            label="Total Activities"
                            type="number"
                            min="1"
                            placeholder="5"
                            value={totalCount}
                            onChange={(event) => {
                                setTotalCount(event.target.value);
                                setError("");
                            }}
                            required
                        />

                        <div className="form-field">
                            <label>Allowed Activity Types</label>
                            <div className="checkbox-group">
                                {ACTIVITY_TYPES.map((item) => {
                                    const checked = allowedActivityTypes.includes(
                                        item.value
                                    );
                                    return (
                                        <label
                                            key={item.value}
                                            className="checkbox-item"
                                        >
                                            <input
                                                type="checkbox"
                                                checked={checked}
                                                onChange={() =>
                                                    handleToggleActivityType(
                                                        item.value
                                                    )
                                                }
                                            />
                                            {item.label}
                                        </label>
                                    );
                                })}
                            </div>
                        </div>

                        <div className="form-field">
                            <label htmlFor="max-effort">
                                Maximum Effort Level
                            </label>
                            <select
                                id="max-effort"
                                value={maxEffortLevel}
                                onChange={(event) => {
                                    setMaxEffortLevel(event.target.value);
                                    setError("");
                                }}
                            >
                                {EFFORT_LEVELS.map((level) => (
                                    <option
                                        key={level.value}
                                        value={level.value}
                                    >
                                        {level.label}
                                    </option>
                                ))}
                            </select>
                        </div>

                        <Input
                            label="Minimum Category Coverage (%)"
                            type="number"
                            min="0"
                            max="100"
                            placeholder="0"
                            value={minCategoryCoverage}
                            onChange={(event) => {
                                setMinCategoryCoverage(event.target.value);
                                setError("");
                            }}
                            required
                        />

                        <Input
                            label="Start Time"
                            type="time"
                            value={startTime}
                            onChange={(event) => {
                                setStartTime(event.target.value);
                                setError("");
                            }}
                        />

                        <Input
                            label="Closing Time"
                            type="time"
                            value={closingTime}
                            onChange={(event) => {
                                setClosingTime(event.target.value);
                                setError("");
                            }}
                        />
                    </>
                ) : (
                    <>
                        <Input
                            label="Number of Activities"
                            type="number"
                            min="1"
                            placeholder="5"
                            value={activitiesCount}
                            onChange={(event) => {
                                setActivitiesCount(event.target.value);
                                setError("");
                            }}
                            required
                        />

                        <Input
                            label="Visits Proportion (%)"
                            type="number"
                            min="0"
                            placeholder="40"
                            value={visitsProportion}
                            onChange={(event) => {
                                setVisitsProportion(event.target.value);
                                setError("");
                            }}
                        />

                        <Input
                            label="Excursions Proportion (%)"
                            type="number"
                            min="0"
                            placeholder="40"
                            value={excursionsProportion}
                            onChange={(event) => {
                                setExcursionsProportion(event.target.value);
                                setError("");
                            }}
                        />

                        <Input
                            label="Workshops Proportion (%)"
                            type="number"
                            min="0"
                            placeholder="20"
                            value={workshopsProportion}
                            onChange={(event) => {
                                setWorkshopsProportion(event.target.value);
                                setError("");
                            }}
                        />

                        <Input
                            label="Category Coverage (%)"
                            type="number"
                            min="0"
                            max="100"
                            placeholder="80"
                            value={categoryCoverage}
                            onChange={(event) => {
                                setCategoryCoverage(event.target.value);
                                setError("");
                            }}
                        />
                    </>
                )}

                <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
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