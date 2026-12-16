import { useCallback, useEffect, useState } from "react";
import {
  obtenerGrupos, crearGrupo, actualizarGrupo, eliminarGrupo, reemplazarMiembros,
} from "../../services/gruposService";
import { obtenerTuristas } from "../../services/turistaService";

/** Centraliza la carga y las operaciones de administración de grupos. */
export function useManageGroups() {
  const [groups, setGroups] = useState([]);
  const [tourists, setTourists] = useState([]);
  const [loading, setLoading] = useState(true);
  const [groupsError, setGroupsError] = useState("");
  const [touristsError, setTouristsError] = useState("");
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");
  const [busy, setBusy] = useState(false);

  const reload = useCallback(async () => {
    setLoading(true);
    const [groupResult, touristResult] = await Promise.allSettled([
      obtenerGrupos(), obtenerTuristas(),
    ]);

    setGroupsError(groupResult.status === "rejected"
      ? groupResult.reason?.message || "No se pudieron cargar los grupos."
      : "");
    setTouristsError(touristResult.status === "rejected"
      ? touristResult.reason?.message || "No se pudieron cargar los turistas."
      : "");

    if (groupResult.status === "fulfilled") setGroups(groupResult.value);
    if (touristResult.status === "fulfilled") setTourists(touristResult.value);
    setLoading(false);
    return groupResult.status === "fulfilled" && touristResult.status === "fulfilled";
  }, []);

  useEffect(() => { void reload(); }, [reload]);

  function clearMessages() {
    setError("");
    setSuccess("");
  }

  async function perform(action, successMessage) {
    clearMessages();
    setBusy(true);
    try {
      await action();
      setSuccess(successMessage);
      await reload();
      return true;
    } catch (cause) {
      setError(cause?.message || "No se pudo completar la operación.");
      return false;
    } finally {
      setBusy(false);
    }
  }

  return {
    groups, tourists, loading, groupsError, touristsError,
    canEditMembers: !loading && !groupsError && !touristsError,
    error, success, busy, clearMessages, reload,
    createGroup: (name) => perform(() => crearGrupo(name), `Grupo "${name}" creado.`),
    renameGroup: (id, name) => perform(() => actualizarGrupo(id, name), "Grupo renombrado."),
    deleteGroup: (id) => perform(() => eliminarGrupo(id), "Grupo eliminado; sus miembros quedaron sin grupo."),
    saveMembers: (id, ids) => perform(() => reemplazarMiembros(id, ids), "Miembros del grupo actualizados."),
  };
}
