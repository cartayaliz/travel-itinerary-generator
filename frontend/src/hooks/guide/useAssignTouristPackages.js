import { useState } from "react";
import { apiFetch } from "../../services/api";

/**
 * Assigns one or more tour packages to a tourist via POST /api/Turistas/{id}/paquetes.
 */
export function useAssignTouristPackages() {
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  async function assignPackages(touristId, packagesDto) {
    setError("");
    setSuccess("");
    setSaving(true);

    try {
      const id = Number(touristId);
      if (!Number.isInteger(id) || id <= 0) {
        throw new Error("El identificador del turista no es válido.");
      }

      const response = await apiFetch(`/Turistas/${id}/paquetes`, {
        method: "POST",
        body: packagesDto,
      });

      setSuccess(response?.mensaje || "Paquetes asignados correctamente al turista.");
      return true;
    } catch (err) {
      if (err.status === 403) {
        setError(err.message || "No estás autorizado para asignar uno o más de estos paquetes.");
      } else if (err.status === 409) {
        setError(err.message || "El turista ya tiene asignado alguno de estos paquetes.");
      } else {
        setError(err.message || "No se pudieron asignar los paquetes al turista.");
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
    assignPackages,
    clearMessages,
  };
}