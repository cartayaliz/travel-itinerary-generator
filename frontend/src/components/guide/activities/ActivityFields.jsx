import Input from "../../ui/Input";
import { ACTIVITY_TYPE_OPTIONS, EFFORT_LEVEL_OPTIONS } from "./activityFormHelpers";

function ActivityFields({ form, onChange }) {
    return (
        <>
            <div className="form-group" style={{ marginTop: "0.75rem" }}>
                <label htmlFor="activity-type">Activity Type</label>

                <select
                    id="activity-type"
                    value={form.tipoActividad}
                    onChange={(event) => onChange("tipoActividad", event.target.value)}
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
                    onChange={(event) => onChange("nivelEsfuerzo", event.target.value)}
                    required
                >
                    <option value="">Select effort level</option>
                    {EFFORT_LEVEL_OPTIONS.map((option) => (
                        <option key={option.value} value={option.value}>
                            {option.label}
                        </option>
                    ))}
                </select>
            </div>

            <Input
                label="Start Time"
                type="time"
                value={form.horaInicio}
                onChange={(event) => onChange("horaInicio", event.target.value)}
                required
            />

            <Input
                label="End Time"
                type="time"
                value={form.horaFin}
                onChange={(event) => onChange("horaFin", event.target.value)}
                required
            />
        </>
    );
}

export default ActivityFields;