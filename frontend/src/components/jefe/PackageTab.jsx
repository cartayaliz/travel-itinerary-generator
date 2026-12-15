import { useState, useEffect, useCallback } from "react";
import Input from "../ui/Input";
import Select from "../ui/Select";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import {
  obtenerTodosLosPaquetes,
  crearPaquete,
  eliminarPaquete,
} from "../../services/paqueteService";

/**
 * Subvista unificada para crear o eliminar paquetes turísticos.
 */
function PackagesTab() {
  const [modo, setModo] = useState("create"); // "create" | "delete"

  // Estado para crear paquete
  const [nombre, setNombre] = useState("");
  const [destino, setDestino] = useState("");

  // Estado para eliminar paquete
  const [paquetes, setPaquetes] = useState([]);
  const [selectedPaqueteId, setSelectedPaqueteId] = useState("");

  // Estados comunes de feedback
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
        if (prev && normalizados.some((p) => String(p.paqueteID) === String(prev))) {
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
    if (modo === "delete") {
      cargarPaquetes();
    }
  }, [modo, cargarPaquetes]);

  function cambiarModo(nuevoModo) {
    setModo(nuevoModo);
    setMensajeError("");
    setMensajeExito("");
    setNombre("");
    setDestino("");
    setSelectedPaqueteId("");
  }

  async function handleCreateSubmit(event) {
    event.preventDefault();
    setMensajeError("");
    setMensajeExito("");

    if (!nombre.trim() || !destino.trim()) {
      setMensajeError("Por favor, llena todos los campos.");
      return;
    }

    setCargando(true);

    try {
      const data = await crearPaquete({
        Nombre: nombre.trim(),
        Destino: destino.trim(),
      });

      setMensajeExito(
        data?.mensaje || `Paquete "${nombre.trim()}" creado exitosamente.`
      );
      setNombre("");
      setDestino("");
    } catch (error) {
      console.error("Error al crear paquete:", error);
      setMensajeError(error.message || "No se pudo crear el paquete turístico.");
    } finally {
      setCargando(false);
    }
  }

  async function handleDeleteSubmit(event) {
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
    <section className="jefe-section">
      <div className="section-header">
        <h2>Packages</h2>
      </div>

      <div style={{ display: "flex", gap: "0.75rem", marginBottom: "1.25rem" }}>
        <Button
          type="button"
          texto="Create Package"
          disabled={cargando || modo === "create"}
          onClick={() => cambiarModo("create")}
        />
        <Button
          type="button"
          texto="Delete Package"
          disabled={cargando || modo === "delete"}
          onClick={() => cambiarModo("delete")}
        />
      </div>

      <Alerts mensaje={mensajeError} tipo="error" />
      <Alerts mensaje={mensajeExito} tipo="exito" />

      {modo === "create" ? (
        <form className="form-container" onSubmit={handleCreateSubmit}>
          <Input
            label="Package Name"
            placeholder="Escribe el nombre del paquete"
            value={nombre}
            onChange={(event) => {
              setNombre(event.target.value);
              setMensajeError("");
              setMensajeExito("");
            }}
          />

          <Input
            label="Destination"
            placeholder="Escribe el destino principal"
            value={destino}
            onChange={(event) => {
              setDestino(event.target.value);
              setMensajeError("");
              setMensajeExito("");
            }}
          />

          <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
            <Button
              type="submit"
              texto={cargando ? "Guardando..." : "Create Package"}
              disabled={cargando}
            />
            <Button
              type="button"
              texto="Limpiar"
              disabled={cargando}
              onClick={() => {
                setNombre("");
                setDestino("");
                setMensajeError("");
                setMensajeExito("");
              }}
            />
          </div>
        </form>
      ) : (
        <form className="form-container" onSubmit={handleDeleteSubmit}>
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
      )}
    </section>
  );
}

export default PackagesTab;