import { useEffect, useState } from "react";
import Input from "../ui/Input";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import { useAssignItineraryTourists } from "../../hooks/guide/useAssignItineraryTourists";

/**
 * Permite asignar turistas a un itinerario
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

  function parseTouristUserNames(value) {
    const userNames = value
      .split(",")
      .map((u) => u.trim())
      .filter((u) => u.length > 0);
  
    if (userNames.length === 0) {
      return { error: "Ingresa al menos un username de turista." };
    }
    return { userNames: [...new Set(userNames)] };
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

    const payload = userNames.map((userName) => ({ UserName: userName,
      FechaAsignacion: fechaAsignacion,
    }));

    const ok = await assignTourists(parsedItineraryId, payload);

    if (ok) {
      setTouristIdsInput("");
      if (typeof onAssigned === "function") {
        onAssigned({
          itineraryId: parsedItineraryId,
          userNames: parsedTourists.userNames,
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
          label="Tourist usernames (comma-separated)"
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
