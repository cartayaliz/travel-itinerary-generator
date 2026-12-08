import { useState } from "react";
import Input from "../ui/Input";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";

const EMPTY_FORM = {
  nombre: "",
  cantidadActividades: "",
  proporcionVisitas: "",
  proporcionExcursiones: "",
  proporcionTalleres: "",
  coberturaCategorias: "",
};

function parseOptionalInt(raw) {
  if (String(raw).trim() === "") return null;
  const num = Number(raw);
  return Number.isFinite(num) ? Math.trunc(num) : NaN;
}

function ManualItineraryForm({ onCreate, saving = false }) {
  const [form, setForm] = useState(EMPTY_FORM);
  const [error, setError] = useState("");

  function handleChange(field, value) {
    setForm((current) => ({ ...current, [field]: value }));
    setError("");
  }

  async function handleSubmit(event) {
    event.preventDefault();
    if (saving) return;

    if (!form.nombre.trim()) {
      setError("Please enter an itinerary name.");
      return;
    }

    const cantidad = parseOptionalInt(form.cantidadActividades);
    const visitas = parseOptionalInt(form.proporcionVisitas);
    const excursiones = parseOptionalInt(form.proporcionExcursiones);
    const talleres = parseOptionalInt(form.proporcionTalleres);
    const cobertura = parseOptionalInt(form.coberturaCategorias);

    if (
      [cantidad, visitas, excursiones, talleres, cobertura].some(
        (val) => Number.isNaN(val)
      )
    ) {
      setError("Please enter valid numeric parameters.");
      return;
    }

    if (cantidad !== null && cantidad <= 0) {
      setError("Activity count must be greater than 0.");
      return;
    }

    if (
      [visitas, excursiones, talleres].some((val) => val !== null && val < 0)
    ) {
      setError("Activity type proportions cannot be negative.");
      return;
    }

    if (cobertura !== null && (cobertura < 0 || cobertura > 100)) {
      setError("Category coverage must be between 0 and 100.");
      return;
    }

    const created = await onCreate({
      nombre: form.nombre.trim(),
      cantidadActividades: cantidad,
      proporcionVisitas: visitas,
      proporcionExcursiones: excursiones,
      proporcionTalleres: talleres,
      coberturaCategorias: cobertura,
    });

    if (created) {
      setForm(EMPTY_FORM);
      setError("");
    }
  }

  return (
    <div className="form-container">
      <h3>Create Manual Itinerary</h3>
      <Alerts mensaje={error} />

      <form onSubmit={handleSubmit}>
        <Input
          label="Itinerary Name"
          placeholder="Old Havana Cultural Route"
          value={form.nombre}
          onChange={(e) => handleChange("nombre", e.target.value)}
          required
        />

        <Input
          label="Total Activities (CantidadActividades)"
          type="number"
          min="1"
          placeholder="6"
          value={form.cantidadActividades}
          onChange={(e) => handleChange("cantidadActividades", e.target.value)}
        />

        <Input
          label="Visits Proportion (ProporcionVisitas)"
          type="number"
          min="0"
          placeholder="50"
          value={form.proporcionVisitas}
          onChange={(e) => handleChange("proporcionVisitas", e.target.value)}
        />

        <Input
          label="Excursions Proportion (ProporcionExcursiones)"
          type="number"
          min="0"
          placeholder="30"
          value={form.proporcionExcursiones}
          onChange={(e) => handleChange("proporcionExcursiones", e.target.value)}
        />

        <Input
          label="Workshops Proportion (ProporcionTalleres)"
          type="number"
          min="0"
          placeholder="20"
          value={form.proporcionTalleres}
          onChange={(e) => handleChange("proporcionTalleres", e.target.value)}
        />

        <Input
          label="Category Coverage % (CoberturaCategorias)"
          type="number"
          min="0"
          max="100"
          placeholder="80"
          value={form.coberturaCategorias}
          onChange={(e) => handleChange("coberturaCategorias", e.target.value)}
        />

        <div style={{ marginTop: "1rem" }}>
          <Button
            texto={saving ? "Creating..." : "Create Itinerary"}
            type="submit"
            disabled={saving}
          />
        </div>
      </form>
    </div>
  );
}

export default ManualItineraryForm;