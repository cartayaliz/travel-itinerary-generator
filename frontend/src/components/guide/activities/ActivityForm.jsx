import { useEffect, useState } from "react";

import Input from "../../ui/Input";
import Button from "../../ui/Button";
import Alerts from "../../ui/Alerts";
import {
    TIPO_ACTIVIDAD,
    TIPO_PARADA,
} from "../../../hooks/guide/useGuideActivities";

const EMPTY_FORM = {
    nombre: "",
    latitud: "",
    longitud: "",
    categoriaId: "",
    tipoActividad: "",
    nivelEsfuerzo: "",
    horaInicio: "",
    horaFin: "",
    horarioApertura: "",
    horarioCierre: "",
};

const ACTIVITY_TYPE_OPTIONS = [
    { value: "Visita", label: `Visita (${TIPO_ACTIVIDAD.VISITA})` },
    { value: "Excursion", label: `Excursion (${TIPO_ACTIVIDAD.EXCURSION})` },
    { value: "Taller", label: `Taller (${TIPO_ACTIVIDAD.TALLER})` },
];

function parseMinutes(timeStr) {
    const [hours, minutes] = timeStr.split(":").map(Number);
    return hours * 60 + minutes;
}

function ActivityForm({
    stopType = TIPO_PARADA.ACTIVIDAD,
    onCreate,
    saving,
    categories = [],
    categoriesLoading = false,
    categoriesError = "",
}) {
    const [form, setForm] = useState(EMPTY_FORM);
    const [error, setError] = useState("");

    const isAttraction = Number(stopType) === TIPO_PARADA.ATRACCION;

    useEffect(() => {
        setError("");
    }, [stopType]);

    function handleChange(field, value) {
        setForm((current) => ({
            ...current,
            [field]: value,
        }));

        setError("");
    }

    async function handleSubmit(event) {
        event.preventDefault();

        if (saving) return;

        setError("");

        if (categoriesLoading || categoriesError || categories.length === 0) {
            setError("Categories are not available. Please try again later.");
            return;
        }

        const {
            nombre,
            latitud,
            longitud,
            categoriaId,
            tipoActividad,
            nivelEsfuerzo,
            horaInicio,
            horaFin,
            horarioApertura,
            horarioCierre,
        } = form;

        if (!nombre.trim()) {
            setError(
                isAttraction
                    ? "Please enter an attraction name."
                    : "Please enter an activity name."
            );
            return;
        }

        if (!latitud.trim() || !longitud.trim()) {
            setError("Please enter both geographic coordinates.");
            return;
        }

        const latitude = Number(latitud);
        const longitude = Number(longitud);
        const category = Number(categoriaId);

        if (
            !Number.isFinite(latitude)
            || latitude < -90
            || latitude > 90
            || !Number.isFinite(longitude)
            || longitude < -180
            || longitude > 180
        ) {
            setError("Please enter valid geographic coordinates.");
            return;
        }

        if (!categories.some((item) => item.categoriaID === category)) {
            setError("Please select a valid category.");
            return;
        }

        let payload;

        if (isAttraction) {
            if (!horarioApertura || !horarioCierre) {
                setError("Please select both opening and closing times.");
                return;
            }

            if (parseMinutes(horarioCierre) <= parseMinutes(horarioApertura)) {
                setError("Closing time must be later than opening time.");
                return;
            }

            payload = {
                nombre: nombre.trim(),
                latitud: latitude,
                longitud: longitude,
                categoriaId: category,
                horarioApertura,
                horarioCierre,
            };
        } else {
            if (!tipoActividad.trim()) {
                setError("Please select an activity type.");
                return;
            }

            if (!nivelEsfuerzo.trim()) {
                setError("Please select an effort level.");
                return;
            }

            if (!horaInicio || !horaFin) {
                setError("Please select both start and end times.");
                return;
            }

            const duration = parseMinutes(horaFin) - parseMinutes(horaInicio);

            if (duration <= 0) {
                setError("End time must be later than start time.");
                return;
            }

            payload = {
                nombre: nombre.trim(),
                latitud: latitude,
                longitud: longitude,
                categoriaId: category,
                tipoActividad: tipoActividad.trim(),
                nivelEsfuerzo: nivelEsfuerzo.trim(),
                horaInicio,
                duracionMinutos: duration,
            };
        }

        const created = await onCreate(payload);

        if (created) {
            setForm(EMPTY_FORM);
            setError("");
        }
    }

    return (
        <div className="form-container">
            <h3>{isAttraction ? "Create New Attraction" : "Create New Activity"}</h3>

            <Alerts mensaje={categoriesError} />
            <Alerts mensaje={error} />

            <form onSubmit={handleSubmit}>
                <Input
                    label={isAttraction ? "Attraction Name" : "Activity Name"}
                    placeholder={isAttraction ? "National Museum" : "Museum Visit"}
                    value={form.nombre}
                    onChange={(event) =>
                        handleChange("nombre", event.target.value)
                    }
                    required
                />

                {isAttraction ? (
                    <>
                        <Input
                            label="Opening Time"
                            type="time"
                            value={form.horarioApertura}
                            onChange={(event) =>
                                handleChange("horarioApertura", event.target.value)
                            }
                            required
                        />

                        <Input
                            label="Closing Time"
                            type="time"
                            value={form.horarioCierre}
                            onChange={(event) =>
                                handleChange("horarioCierre", event.target.value)
                            }
                            required
                        />
                    </>
                ) : (
                    <>
                        <div className="form-group" style={{ marginTop: "0.75rem" }}>
                            <label htmlFor="activity-type">Activity Type</label>

                            <select
                                id="activity-type"
                                value={form.tipoActividad}
                                onChange={(event) =>
                                    handleChange("tipoActividad", event.target.value)
                                }
                                required
                            >
                                <option value="">Select activity type</option>
                                {ACTIVITY_TYPE_OPTIONS.map((option) => (
                                    <option key={option.value} value={option.value}>
                                        {option.label}
                                    </option>
                                ))}
                            </select>
                        </div>

                        <div className="form-group" style={{ marginTop: "0.75rem" }}>
                            <label htmlFor="activity-effort-level">Effort Level</label>

                            <select
                                id="activity-effort-level"
                                value={form.nivelEsfuerzo}
                                onChange={(event) =>
                                    handleChange("nivelEsfuerzo", event.target.value)
                                }
                                required
                            >
                                <option value="">Select effort level</option>
                                <option value="Bajo">Low</option>
                                <option value="Medio">Medium</option>
                                <option value="Alto">High</option>
                            </select>
                        </div>

                        <Input
                            label="Start Time"
                            type="time"
                            value={form.horaInicio}
                            onChange={(event) =>
                                handleChange("horaInicio", event.target.value)
                            }
                            required
                        />

                        <Input
                            label="End Time"
                            type="time"
                            value={form.horaFin}
                            onChange={(event) =>
                                handleChange("horaFin", event.target.value)
                            }
                            required
                        />
                    </>
                )}

                <Input
                    label="Latitude"
                    type="number"
                    step="any"
                    placeholder="18.4861"
                    value={form.latitud}
                    onChange={(event) =>
                        handleChange("latitud", event.target.value)
                    }
                    required
                />

                <Input
                    label="Longitude"
                    type="number"
                    step="any"
                    placeholder="-69.9312"
                    value={form.longitud}
                    onChange={(event) =>
                        handleChange("longitud", event.target.value)
                    }
                    required
                />

                <div className="form-group" style={{ marginTop: "0.75rem" }}>
                    <label htmlFor="activity-category">Category</label>

                    <select
                        id="activity-category"
                        value={form.categoriaId}
                        onChange={(event) =>
                            handleChange("categoriaId", event.target.value)
                        }
                        disabled={
                            categoriesLoading
                            || Boolean(categoriesError)
                            || categories.length === 0
                        }
                        required
                    >
                        <option value="">
                            {categoriesLoading
                                ? "Loading categories..."
                                : categoriesError
                                    ? "Categories unavailable"
                                    : "Select a category"}
                        </option>

                        {categories.map((category) => (
                            <option
                                key={category.categoriaID}
                                value={category.categoriaID}
                            >
                                {category.nombre}
                            </option>
                        ))}
                    </select>
                </div>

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
                                ? "Saving..."
                                : isAttraction
                                    ? "Save Attraction"
                                    : "Save Activity"
                        }
                        type="submit"
                        disabled={
                            saving
                            || categoriesLoading
                            || Boolean(categoriesError)
                            || categories.length === 0
                        }
                    />
                </div>
            </form>
        </div>
    );
}

export default ActivityForm;