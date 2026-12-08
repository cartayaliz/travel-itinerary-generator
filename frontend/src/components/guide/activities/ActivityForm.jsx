import { useEffect, useState } from "react";

import Input from "../../ui/Input";
import Button from "../../ui/Button";
import Alerts from "../../ui/Alerts";
import AttractionFields from "./AttractionFields";
import ActivityFields from "./ActivityFields";
import { TIPO_PARADA } from "../../../hooks/guide/useGuideActivities";
import { EMPTY_FORM, validateAndBuildStopPayload } from "./activityFormHelpers";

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
        setForm((current) => ({ ...current, [field]: value }));
        setError("");
    }

    async function handleSubmit(event) {
        event.preventDefault();
        if (saving) return;
        setError("");

        const result = validateAndBuildStopPayload({
            form,
            isAttraction,
            stopType,
            categories,
            categoriesLoading,
            categoriesError,
        });

        if (result.error) {
            setError(result.error);
            return;
        }

        const created = await onCreate(result.payload);

        if (created) {
            setForm(EMPTY_FORM);
            setError("");
        }
    }

    const categoriesDisabled =
        categoriesLoading || Boolean(categoriesError) || categories.length === 0;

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
                    onChange={(event) => handleChange("nombre", event.target.value)}
                    required
                />

                {isAttraction ? (
                    <AttractionFields form={form} onChange={handleChange} />
                ) : (
                    <ActivityFields form={form} onChange={handleChange} />
                )}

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
                        disabled={categoriesDisabled}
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
                            <option key={category.categoriaID} value={category.categoriaID}>
                                {category.nombre}
                            </option>
                        ))}
                    </select>
                </div>

                <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
                    <Button
                        texto={
                            saving
                                ? "Saving..."
                                : isAttraction
                                    ? "Save Attraction"
                                    : "Save Activity"
                        }
                        type="submit"
                        disabled={saving || categoriesDisabled}
                    />
                </div>
            </form>
        </div>
    );
}

export default ActivityForm;