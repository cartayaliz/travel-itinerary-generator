import { useState, useEffect, useCallback } from "react";
import Select from "../../../components/ui/Select";
import Button from "../../../components/ui/Button";
import Alerts from "../../../components/ui/Alerts";
import {
  obtenerTodosLosPaquetes,
  eliminarPaquete,
} from "../../../services/paqueteService";

function DeletePackageTab() {
  const [paquetes, setPaquetes] = useState([]);
  const [selectedPaqueteId, setSelectedPaqueteId] = useState("");
  const [cargando, setCargando] = useState(false);
  const [mensajeError, setMensajeError] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");

  const cargarPaquetes = useCallback(async () => {
    try {
      const data = await obtenerTodosLosPaquetes();
      const normalizados = Array.isArray(data)
        ? data.map((p) => ({
            paqueteID: p.paqueteID ?? p.PaqueteID,
            nombre: p.nombre ?? p.Nombre ?? "",
            destino: p.destino ?? p.Destino ?? "",
          }))
        : [];
      setPaquetes(normalizados);
      setSelectedPaqueteId((prev) => {
        if (
          prev &&
          normalizados.some((p) => String(p.paqueteID) === String(prev))
        ) {
          return prev;
        }
        return normalizados.length > 0 ? String(normalizados[0].paqueteID) : "";
      });
    } catch (error) {
      console.error("Error al cargar paquetes:", error);
      setMensajeError(error.message || "No se pudieron cargar los paquetes.");
    }
  }, []);

  useEffect(() => {
    cargarPaquetes();
  }, [cargarPaquetes]);

  async function handleSubmit(event) {
    event.preventDefault();
    setMensajeError("");
    setMensajeExito("");

    if (!selectedPaqueteId) {
      setMensajeError("Por favor, selecciona un paquete para eliminar.");
      return;
    }

    setCargando(true);

    try {
      const paqueteEliminado = paquetes.find(
        (p) => String(p.paqueteID) === String(selectedPaqueteId)
      );
      await eliminarPaquete(selectedPaqueteId);

      setMensajeExito(
        paqueteEliminado
          ? `Paquete "${paqueteEliminado.nombre}" eliminado correctamente.`
          : "Paquete eliminado correctamente."
      );
      await cargarPaquetes();
    } catch (error) {
      console.error("Error al eliminar paquete:", error);
      setMensajeError(error.message || "No se pudo eliminar el paquete.");
    } finally {
      setCargando(false);
    }
  }

  const opcionesPaquetes = paquetes.map((p) => ({
    value: p.paqueteID,
    label: p.destino ? `${p.nombre} (${p.destino})` : p.nombre,
  }));

  return (
    <form className="form-container" onSubmit={handleSubmit}>
      <Alerts mensaje={mensajeError} tipo="error" />
      <Alerts mensaje={mensajeExito} tipo="exito" />
      <Alerts
        mensaje="Esta acción eliminará el paquete turístico seleccionado."
        tipo="warning"
      />

      <Select
        label="Select a Package to Delete"
        value={selectedPaqueteId}
        onChange={(event) => {
          setSelectedPaqueteId(event.target.value);
          setMensajeError("");
          setMensajeExito("");
        }}
        options={opcionesPaquetes}
        required
      />

      <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
        <Button
          type="submit"
          texto={cargando ? "Eliminando..." : "Delete Package"}
          disabled={cargando || opcionesPaquetes.length === 0}
        />
      </div>
    </form>
  );
}

export default DeletePackageTab;