import { useEffect, useState } from "react";
import Input from "../ui/Input";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import { useAssignItineraryTourists } from "../../hooks/guide/useAssignItineraryTourists";

/**
 * Permite desapasignar turistas de un itinerario
  * mediante DELETE /api/Itinerarios/{id}/turistas-por-username.
 *
 * Antes de borrar, el backend verifica que cada turista
 * realmente pertenezca al itinerario indicado.
 */
function UnassignItineraryTouristForm({
  defaultItineraryId = "",
  itineraries = [],
  onUnassigned,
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
    desasignarTuristas,
    clearMessages,
  } = useAssignItineraryTourists();

  useEffect(() => {
    if (defaultItineraryId) {
      setItineraryId(String(defaultItineraryId));
    }
  }, [defaultItineraryId]);

  function parseTouristUserNames(rawValue) {
    const tokens = rawValue
      .split(",")
      .map((item) => item.trim())
      .filter(Boolean);

    if (tokens.length === 0) {
      return {
        valid: false,
        userNames: [],
        message: "Ingresa al menos un username de turista.",
      };
    }

    const userNames = [];
    for (const token of tokens) {
      if (!userNames.includes(token)) {
        userNames.push(token);
      }
    }

    return { valid: true, userNames, message: "" };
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

    const parsedTourists = parseTouristUserNames(touristIdsInput);
    if (!parsedTourists.valid) {
      setValidationError(parsedTourists.message);
      return;
    }

    const ok = await desasignarTuristas(parsedItineraryId, parsedTourists.userNames);
    if (ok) {
      setTouristIdsInput("");
      if (typeof onUnassigned === "function") {
        onUnassigned({
          itineraryId: parsedItineraryId,
          userNames: parsedTourists.userNames,
        });
      }
    }
  }

  return (
    <div className="form-container">
      <h3>Desasignar Turistas de Itinerario</h3>

      <Alerts mensaje={validationError || error} />
      {success && <Alerts mensaje={success} tipo="exito" />}

      <form onSubmit={handleSubmit}>
        {itineraries.length > 0 ? (
          <div className="form-group" style={{ marginBottom: "0.75rem" }}>
            <label htmlFor="unassign-target-itinerary">Itinerary</label>
            <select
              id="unassign-target-itinerary"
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
                  <option key={`unassign-${id}`} value={id}>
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
          label="Tourist usernames to remove (comma-separated)"
          placeholder="ana, luis"
          value={touristIdsInput}
          onChange={(event) => {
            setTouristIdsInput(event.target.value);
            setValidationError("");
          }}
          required
        />

        <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
          <Button
            texto={saving ? "Removing..." : "Remove Tourists"}
            type="submit"
            disabled={saving}
          />
        </div>
      </form>
    </div>
  );
}

export default UnassignItineraryTouristForm;
