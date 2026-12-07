
import { useState } from "react";

import Input from "../../ui/Input";
import Button from "../../ui/Button";
import Alerts from "../../ui/Alerts";

const EMPTY_FORM = {
    nombre: "",
    latitud: "",
    longitud: "",
    horaInicio: "",
    horaFin: "",
    categoriaId: "",
};

/**
 * Formulario para registrar una actividad.
 *
 * Las categorías y su estado de carga se reciben desde el componente padre.
 * Este formulario solo gestiona los campos y sus validaciones.
 *
 * @param {Object} props Propiedades del formulario.
 * @param {Function} props.onCreate Acción para crear la actividad.
 * @param {boolean} props.saving Indica si se está guardando la actividad.
 * @param {Array} props.categories Categorías disponibles.
 * @param {boolean} props.categoriesLoading Indica si se cargan las categorías.
 * @param {string} props.categoriesError Error al cargar las categorías.
 */
function ActivityForm({
    onCreate,
    saving,
    categories = [],
    categoriesLoading = false,
    categoriesError = "",
}) {
    const [form, setForm] = useState(EMPTY_FORM);
    const [error, setError] = useState("");

    /**
     * Actualiza un campo del formulario y limpia su error.
     */
    function handleChange(field, value) {
        setForm((current) => ({
            ...current,
            [field]: value,
        }));

        setError("");
    }

    /**
     * Valida los datos y solicita la creación de la actividad.
     */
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
            horaInicio,
            horaFin,
            categoriaId,
        } = form;

        if (!nombre.trim()) {
            setError("Please enter an activity name.");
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

        if (!horaInicio || !horaFin) {
            setError("Please select both start and end times.");
            return;
        }

        const [startHour, startMinute] = horaInicio.split(":").map(Number);
        const [endHour, endMinute] = horaFin.split(":").map(Number);

        const duration = (
            endHour * 60 + endMinute
            - (startHour * 60 + startMinute)
        );

        if (duration <= 0) {
            setError("End time must be later than start time.");
            return;
        }

        const created = await onCreate({
            nombre: nombre.trim(),
            latitud: latitude,
            longitud: longitude,
            horaInicio,
            categoriaId: category,
            duracionMinutos: duration,
        });

        if (created) {
            setForm(EMPTY_FORM);
            setError("");
        }
    }

    return (
        <div className="form-container">
            <h3>Create New Activity</h3>

            <Alerts mensaje={categoriesError} />
            <Alerts mensaje={error} />

            <form onSubmit={handleSubmit}>
                <Input
                    label="Activity Name"
                    placeholder="Museum Visit"
                    value={form.nombre}
                    onChange={(event) =>
                        handleChange("nombre", event.target.value)
                    }
                    required
                />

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
                        texto={saving ? "Saving..." : "Save"}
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
