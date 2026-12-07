
import { useState } from "react";
import Input from "../../ui/Input";
import Button from "../../ui/Button";
import Alerts from "../../ui/Alerts";

/**
 * Formulario para solicitar la creación de un itinerario.
 *
 * @param {Object} props Propiedades del formulario.
 * @param {Function} props.onCreate Acción de creación.
 * @param {Function} props.onCancel Acción para cerrar el formulario.
 * @param {boolean} props.saving Indica si se está guardando.
 */
function ItineraryForm({ onCreate, onCancel, saving }) {
    const [name, setName] = useState("");
    const [activitiesCount, setActivitiesCount] = useState("");
    const [error, setError] = useState("");

    /**
     * Valida y envía los datos básicos del itinerario.
     *
     * @param {Event} event Evento de envío.
     */
    async function handleSubmit(event) {
        event.preventDefault();
        if (saving) return;
        setError("");

        const count = Number(activitiesCount);

        if (!name.trim() || !activitiesCount.trim()) {
            setError("Please fill all fields.");
            return;
        }

        if (!Number.isInteger(count) || count <= 0) {
            setError("Enter a valid number of activities.");
            return;
        }

        const created = await onCreate({
            nombre: name.trim(),
            cantidadActividades: count,
        });

        if (created) {
            onCancel();
        }
    }

    return (
        <div className="form-container">
            <h3>Create New Itinerary</h3>

            <Alerts mensaje={error} />

            <form onSubmit={handleSubmit}>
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

                <Input
                    label="Number of Activities"
                    type="number"
                    placeholder="5"
                    value={activitiesCount}
                    onChange={(event) => {
                        setActivitiesCount(event.target.value);
                        setError("");
                    }}
                    required
                />

                <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
                    <Button
                        texto={saving ? "Saving..." : "Save"}
                        type="submit"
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
