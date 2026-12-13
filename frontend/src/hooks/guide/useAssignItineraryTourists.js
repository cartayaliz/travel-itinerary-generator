import { useState } from "react";
import { asignarTuristasAItinerario } from "../../services/itinerarioService";

/**
 * Gestiona la asignación de turistas a un itinerario desde el panel del guía.
 */
export function useAssignItineraryTourists() {
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  /**
   * @param {number} itineraryId
   * @param {Array<Object>} touristsDto - Ej: [{ turistaID: 5 }] o [{ TuristaID: 5 }]
   */
  async function assignTourists(itineraryId, touristsDto) {
    setError("");
    setSuccess("");
    setSaving(true);

    try {
      const response = await asignarTuristasAItinerario(itineraryId, touristsDto);
      setSuccess(response?.mensaje || "Turistas asignados correctamente al itinerario.");
      return true;
    } catch (err) {
      if (err.status === 409) {
        setError(err.message || "Uno o más turistas ya están asignados a este itinerario.");
      } else {
        setError(err.message || "No se pudieron asignar los turistas al itinerario.");
      }
      return false;
    } finally {
      setSaving(false);
    }
  }

  function clearMessages() {
    setError("");
    setSuccess("");
  }

  return {
    saving,
    error,
    success,
    assignTourists,
    clearMessages,
  };
}