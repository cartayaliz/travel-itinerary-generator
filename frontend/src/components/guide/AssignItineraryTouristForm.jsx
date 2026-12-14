import { useEffect, useState } from "react";
import Input from "../ui/Input";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import { useAssignItineraryTourists } from "../../hooks/guide/useAssignItineraryTourists";

/**
 * Permite asignar turistas a un itinerario
 * mediante POST /api/Itinerarios/{id}/turistas.
 */
function AssignItineraryTouristForm({
  defaultItineraryId = "",
  itineraries = [],
  onAssigned,
}) {
  const [itineraryId, setItineraryId] = useState(
    defaultItineraryId ? String(defaultItineraryId) : ""
  );
  const [touristIdsInput, setTouristIdsInput] = useState("");
  const [validationError, setValidationError] = useState("");

  const {
    saving,
    error,
    success,
    assignTourists,
    clearMessages,
  } = useAssignItineraryTourists();

  useEffect(() => {
    if (defaultItineraryId) {
      setItineraryId(String(defaultItineraryId));
    }
  }, [defaultItineraryId]);

  function parseTouristIds(rawValue) {
    const tokens = rawValue
      .split(",")
      .map((item) => item.trim())
      .filter(Boolean);

    if (tokens.length === 0) {
      return {
        valid: false,
        ids: [],
        message: "Ingresa al menos un ID de turista.",
      };
    }

    const ids = [];
    for (const token of tokens) {
      const parsed = Number(token);
      if (!Number.isInteger(parsed) || parsed <= 0) {
        return {
          valid: false,
          ids: [],
          message: `El ID de turista "${token}" no es válido.`,
        };
      }
      if (!ids.includes(parsed)) {
        ids.push(parsed);
      }
    }

    return { valid: true, ids, message: "" };
  }

  async function handleSubmit(event) {
    event.preventDefault();
    if (saving) return;

    setValidationError("");
    clearMessages();

    const parsedItineraryId = Number(itineraryId);
    if (!Number.isInteger(parsedItineraryId) || parsedItineraryId <= 0) {
      setValidationError("Selecciona o ingresa un ID de itinerario válido.");
      return;
    }

    const parsedTourists = parseTouristIds(touristIdsInput);
    if (!parsedTourists.valid) {
      setValidationError(parsedTourists.message);
      return;
    }

    const fechaAsignacion = new Date().toISOString();

    const payload = parsedTourists.ids.map((turistaID) => ({
      TuristaID: turistaID,
      FechaAsignacion: fechaAsignacion,
    }));

    const ok = await assignTourists(parsedItineraryId, payload);

    if (ok) {
      setTouristIdsInput("");
      if (typeof onAssigned === "function") {
        onAssigned({
          itineraryId: parsedItineraryId,
          touristIds: parsedTourists.ids,
        });
      }
    }
  }

  return (
    <div className="form-container">
      <h3>Asignar Turistas a Itinerario</h3>

      <Alerts mensaje={validationError || error} />
      {success && <Alerts mensaje={success} tipo="exito" />}

      <form onSubmit={handleSubmit}>
        {itineraries.length > 0 ? (
          <div className="form-group" style={{ marginBottom: "0.75rem" }}>
            <label htmlFor="assign-target-itinerary">Itinerary</label>
            <select
              id="assign-target-itinerary"
              value={itineraryId}
              onChange={(event) => {
                setItineraryId(event.target.value);
                setValidationError("");
              }}
              required
            >
              <option value="">Select an itinerary</option>
              {itineraries.map((item) => {
                const id = item.itinerarioID ?? item.ItinerarioID;
                return (
                  <option key={`assign-${id}`} value={id}>
                    {item.nombre ?? item.Nombre ?? `Itinerary #${id}`}
                  </option>
                );
              })}
            </select>
          </div>
        ) : (
          <Input
            label="Itinerary ID"
            type="number"
            placeholder="4"
            value={itineraryId}
            onChange={(event) => {
              setItineraryId(event.target.value);
              setValidationError("");
            }}
            required
          />
        )}

        <Input
          label="Tourist IDs (comma-separated)"
          placeholder="8, 12"
          value={touristIdsInput}
          onChange={(event) => {
            setTouristIdsInput(event.target.value);
            setValidationError("");
          }}
          required
        />

        <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
          <Button
            texto={saving ? "Assigning..." : "Assign Tourists"}
            type="submit"
            disabled={saving}
          />
        </div>
      </form>
    </div>
  );
}

export default AssignItineraryTouristForm;
