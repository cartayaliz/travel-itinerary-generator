import { useState } from "react";
import { apiFetch } from "../../services/api";

/**
 * Envía la asignación de paquetes a un turista vía POST /api/Turistas/por-username/{userName}/paquetes
 * y expone el error devuelto por el backend si el guía no está autorizado.
 */
export function useGuideAuthorizedPackages() {
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  async function assignPackagesToTourist(touristUserName, packagesDto) {
    setError("");
    setSuccess("");
    setSaving(true);

    try {
      const userName = String(touristUserName ?? "").trim();
      if (!userName) {
        throw new Error("El username del turista no es válido.");
      }

      const response = await apiFetch(`/Turistas/por-username/${encodeURIComponent(userName)}/paquetes`, {
        method: "POST",
        body: packagesDto,
      });

      setSuccess(response?.mensaje || "Paquetes asignados correctamente.");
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
    assignPackagesToTourist,
    clearMessages,
  };
}