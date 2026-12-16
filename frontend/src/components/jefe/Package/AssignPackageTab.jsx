import { useState, useEffect, useCallback } from "react";
import Select from "../../../components/ui/Select";
import Button from "../../../components/ui/Button";
import Alerts from "../../../components/ui/Alerts";
import { obtenerTodosLosPaquetes } from "../../../services/paqueteService";
import {
  obtenerTodosLosItinerarios,
  asignarPaquetesAItinerario,
} from "../../../services/itinerarioService";

function AssignPackageTab() {
  const [itinerarios, setItinerarios] = useState([]);
  const [paquetes, setPaquetes] = useState([]);
  const [selectedItinerarioId, setSelectedItinerarioId] = useState("");
  const [selectedPaqueteId, setSelectedPaqueteId] = useState("");

  const [cargando, setCargando] = useState(false);
  const [mensajeError, setMensajeError] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");

  const cargarDatos = useCallback(async () => {
    try {
      const [dataItinerarios, dataPaquetes] = await Promise.all([
        obtenerTodosLosItinerarios(),
        obtenerTodosLosPaquetes(),
      ]);

      const listaItinerarios = Array.isArray(dataItinerarios)
        ? dataItinerarios.map((it) => ({
            itinerarioID: it.itinerarioID ?? it.ItinerarioID,
            nombre: it.nombre ?? it.Nombre ?? "",
          }))
        : [];

      const listaPaquetes = Array.isArray(dataPaquetes)
        ? dataPaquetes.map((p) => ({
            paqueteID: p.paqueteID ?? p.PaqueteID,
            nombre: p.nombre ?? p.Nombre ?? "",
            destino: p.destino ?? p.Destino ?? "",
          }))
        : [];

      setItinerarios(listaItinerarios);
      setPaquetes(listaPaquetes);

      setSelectedItinerarioId((prev) => {
        if (
          prev &&
          listaItinerarios.some((it) => String(it.itinerarioID) === String(prev))
        ) {
          return prev;
        }
        return listaItinerarios.length > 0
          ? String(listaItinerarios[0].itinerarioID)
          : "";
      });

      setSelectedPaqueteId((prev) => {
        if (
          prev &&
          listaPaquetes.some((p) => String(p.paqueteID) === String(prev))
        ) {
          return prev;
        }
        return listaPaquetes.length > 0
          ? String(listaPaquetes[0].paqueteID)
          : "";
      });
    } catch (error) {
      console.error("Error al cargar itinerarios o paquetes:", error);
      setMensajeError(
        error.message || "No se pudieron cargar los itinerarios o paquetes."
      );
    }
  }, []);

  useEffect(() => {
    cargarDatos();
  }, [cargarDatos]);

  async function handleSubmit(event) {
    event.preventDefault();
    setMensajeError("");
    setMensajeExito("");

    if (!selectedItinerarioId || !selectedPaqueteId) {
      setMensajeError("Selecciona un itinerario y un paquete turístico.");
      return;
    }

    setCargando(true);

    try {
      const paqueteIdNum = Number(selectedPaqueteId);
      const data = await asignarPaquetesAItinerario(selectedItinerarioId, [
        { PaqueteID: paqueteIdNum },
      ]);

      const paqueteElegido = paquetes.find(
        (p) => String(p.paqueteID) === String(selectedPaqueteId)
      );
      const itinerarioElegido = itinerarios.find(
        (it) => String(it.itinerarioID) === String(selectedItinerarioId)
      );

      setMensajeExito(
        data?.mensaje ||
          `Paquete "${paqueteElegido?.nombre ?? selectedPaqueteId}" asignado al itinerario "${itinerarioElegido?.nombre ?? selectedItinerarioId}".`
      );
    } catch (error) {
      console.error("Error al asignar paquete al itinerario:", error);
      setMensajeError(
        error.message || "No se pudo asignar el paquete al itinerario."
      );
    } finally {
      setCargando(false);
    }
  }

  const opcionesItinerarios = itinerarios.map((it) => ({
    value: it.itinerarioID,
    label: `#${it.itinerarioID} - ${it.nombre}`,
  }));

  const opcionesPaquetes = paquetes.map((p) => ({
    value: p.paqueteID,
    label: p.destino ? `${p.nombre} (${p.destino})` : p.nombre,
  }));

  return (
    <form className="form-container" onSubmit={handleSubmit}>
      <Alerts mensaje={mensajeError} tipo="error" />
      <Alerts mensaje={mensajeExito} tipo="exito" />

      <Select
        label="Select an Itinerary"
        value={selectedItinerarioId}
        onChange={(event) => {
          setSelectedItinerarioId(event.target.value);
          setMensajeError("");
          setMensajeExito("");
        }}
        options={opcionesItinerarios}
        required
      />

      <Select
        label="Select a Package"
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
          texto={cargando ? "Asignando..." : "Assign Package"}
          disabled={
            cargando ||
            opcionesItinerarios.length === 0 ||
            opcionesPaquetes.length === 0
          }
        />
      </div>
    </form>
  );
}

export default AssignPackageTab;