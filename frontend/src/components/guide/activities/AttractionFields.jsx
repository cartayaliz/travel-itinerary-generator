import Input from "../../ui/Input";

function AttractionFields({ form, onChange }) {
    return (
        <>
            <Input
                label="Opening Time"
                type="time"
                value={form.horarioApertura}
                onChange={(event) => onChange("horarioApertura", event.target.value)}
                required
            />

            <Input
                label="Closing Time"
                type="time"
                value={form.horarioCierre}
                onChange={(event) => onChange("horarioCierre", event.target.value)}
                required
            />
        </>
    );
}

export default AttractionFields;