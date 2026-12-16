import { useState } from "react";
import {
    asignarTuristasAItinerario,
    desasignarTuristasDeItinerario,
} from "../../services/itinerarioService";

/**
 * Gestiona la asignación y desapasignación de turistas a un itinerario
 * desde el panel del guía.
 */
export function useAssignItineraryTourists() {
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  /**
   * @param {number} itineraryId
   * @param {Array<Object>} touristsDto - Ej: [{ turistaID: 5 }] o [{ TuristaID: 5 }]
   * @param {{grupoId?: number, nombreGrupo?: string}} [grupo] - Grupo de viaje opcional.
   */
  async function assignTourists(itineraryId, touristsDto, grupo = {}) {
    setError("");
    setSuccess("");
    setSaving(true);

    try {
      const response = await asignarTuristasAItinerario(
        itineraryId,
        touristsDto,
        grupo
      );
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

  /**
   * @param {number} itineraryId
   * @param {Array<number>} touristIds - IDs de turistas a desapasignar.
   */
  async function desasignarTuristas(itineraryId, touristIds) {
    setError("");
    setSuccess("");
    setSaving(true);

    try {
      const response = await desasignarTuristasDeItinerario(itineraryId, touristIds);
      setSuccess(response?.mensaje || "Turistas desasignados correctamente del itinerario.");
      return true;
    } catch (err) {
      setError(err.message || "No se pudieron desasignar los turistas del itinerario.");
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
    desasignarTuristas,
    clearMessages,
  };
}
