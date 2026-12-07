
import { useEffect, useState } from "react";
import Input from "../../Input";
import Button from "../../Button";
import Alerts from "../../Alerts";
import { obtenerCategorias } from "../../../services/categoriasService";

const EMPTY_FORM = {
    nombre: "",
    latitud: "",
    longitud: "",
    horaInicio: "",
    horaFin: "",
    categoriaId: "",
};

/**
 * Formulario para registrar una nueva actividad.
 *
 * @param {Object} props Propiedades del formulario.
 * @param {Function} props.onCreate Acción de creación.
 * @param {boolean} props.saving Indica si se está guardando.
 */
function ActivityForm({ onCreate, saving }) {
    const [form, setForm] = useState(EMPTY_FORM);
    const [categories, setCategories] = useState([]);
    const [categoriesLoading, setCategoriesLoading] = useState(true);
    const [categoriesError, setCategoriesError] = useState("");
    const [error, setError] = useState("");

    /**
     * Carga las categorías disponibles desde el backend.
     */
    useEffect(() => {
        let active = true;

        obtenerCategorias()
            .then((data) => {
                if (active) setCategories(data);
            })
            .catch((err) => {
                if (active) {
                    setCategoriesError(
                        err.message || "Could not load categories."
                    );
                }
            })
            .finally(() => {
                if (active) setCategoriesLoading(false);
            });

        return () => {
            active = false;
        };
    }, []);

    /**
     * Actualiza un campo del formulario.
     */
    function handleChange(field, value) {
        setForm((current) => ({ ...current, [field]: value }));
        setError("");
    }

    /**
     * Valida y envía los datos de la actividad.
     */
    async function handleSubmit(event) {
        event.preventDefault();

        if (saving) return;

        setError("");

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

        if (created) setForm(EMPTY_FORM);
    }

    return (
        <div className="form-container">
            <h3>Create New Activity</h3>

            <Alerts mensaje={categoriesError || error} />

            <form onSubmit={handleSubmit}>
                <Input
                    label="Activity Name"
                    placeholder="Museum Visit"
                    value={form.nombre}
                    onChange={(event) => handleChange("nombre", event.target.value)}
                    required
                />

                <Input
                    label="Start Time"
                    type="time"
                    value={form.horaInicio}
                    onChange={(event) => handleChange("horaInicio", event.target.value)}
                    required
                />

                <Input
                    label="End Time"
                    type="time"
                    value={form.horaFin}
                    onChange={(event) => handleChange("horaFin", event.target.value)}
                    required
                />

                <Input
                    label="Latitude"
                    type="number"
                    step="any"
                    placeholder="18.4861"
                    value={form.latitud}
                    onChange={(event) => handleChange("latitud", event.target.value)}
                    required
                />

                <Input
                    label="Longitude"
                    type="number"
                    step="any"
                    placeholder="-69.9312"
                    value={form.longitud}
                    onChange={(event) => handleChange("longitud", event.target.value)}
                    required
                />

                <div className="form-group" style={{ marginTop: "0.75rem" }}>
                    <label htmlFor="activity-category">Category</label>

                    <select
                        id="activity-category"
                        value={form.categoriaId}
                        onChange={(event) => handleChange("categoriaId", event.target.value)}
                        disabled={categoriesLoading || categories.length === 0}
                        required
                    >
                        <option value="">
                            {categoriesLoading
                                ? "Loading categories..."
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

                <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
                    <Button
                        texto={saving ? "Saving..." : "Save"}
                        type="submit"
                    />
                </div>
            </form>
        </div>
    );
}

export default ActivityForm;
