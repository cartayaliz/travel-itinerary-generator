import { useState, useEffect, useCallback } from "react";
import Select from "../../ui/Select";
import Button from "../../ui/Button";
import Alerts from "../../ui/Alerts";
import { obtenerCategorias } from "../../../services/categoriasService";
import {
  obtenerTodosLosPaquetes,
  asignarCategoriasAPaquete,
} from "../../../services/paqueteService";

function AssignCategory() {
  const [paquetes, setPaquetes] = useState([]);
  const [categorias, setCategorias] = useState([]);
  const [selectedPaqueteId, setSelectedPaqueteId] = useState("");
  const [selectedCategoriaId, setSelectedCategoriaId] = useState("");

  const [cargando, setCargando] = useState(false);
  const [mensajeError, setMensajeError] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");

  const cargarDatos = useCallback(async () => {
    try {
      const [dataPaquetes, dataCategorias] = await Promise.all([
        obtenerTodosLosPaquetes(),
        obtenerCategorias(),
      ]);

      const listaPaquetes = Array.isArray(dataPaquetes)
        ? dataPaquetes.map((p) => ({
            paqueteID: p.paqueteID ?? p.PaqueteID,
            nombre: p.nombre ?? p.Nombre ?? "",
            destino: p.destino ?? p.Destino ?? "",
          }))
        : [];

      const listaCategorias = Array.isArray(dataCategorias) ? dataCategorias : [];

      setPaquetes(listaPaquetes);
      setCategorias(listaCategorias);

      setSelectedPaqueteId((prev) => {
        if (
          prev &&
          listaPaquetes.some((p) => String(p.paqueteID) === String(prev))
        ) {
          return prev;
        }
        return listaPaquetes.length > 0 ? String(listaPaquetes[0].paqueteID) : "";
      });

      setSelectedCategoriaId((prev) => {
        if (
          prev &&
          listaCategorias.some((c) => String(c.categoriaID) === String(prev))
        ) {
          return prev;
        }
        return listaCategorias.length > 0
          ? String(listaCategorias[0].categoriaID)
          : "";
      });
    } catch (error) {
      console.error("Error al cargar paquetes o categorías:", error);
      setMensajeError(
        error.message || "No se pudieron cargar los paquetes o categorías."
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

    if (!selectedPaqueteId || !selectedCategoriaId) {
      setMensajeError("Selecciona un paquete turístico y una categoría.");
      return;
    }

    setCargando(true);

    try {
      const categoriaIdNum = Number(selectedCategoriaId);
      const data = await asignarCategoriasAPaquete(selectedPaqueteId, [
        { CategoriaID: categoriaIdNum },
      ]);

      const paqueteElegido = paquetes.find(
        (p) => String(p.paqueteID) === String(selectedPaqueteId)
      );
      const categoriaElegida = categorias.find(
        (c) => String(c.categoriaID) === String(selectedCategoriaId)
      );

      setMensajeExito(
        data?.mensaje ||
          `Categoría "${categoriaElegida?.nombre ?? selectedCategoriaId}" asignada al paquete "${paqueteElegido?.nombre ?? selectedPaqueteId}".`
      );
    } catch (error) {
      console.error("Error al asignar categoría al paquete:", error);
      setMensajeError(
        error.message || "No se pudo asignar la categoría al paquete."
      );
    } finally {
      setCargando(false);
    }
  }

  const opcionesPaquetes = paquetes.map((p) => ({
    value: p.paqueteID,
    label: p.destino ? `${p.nombre} (${p.destino})` : p.nombre,
  }));

  const opcionesCategorias = categorias.map((c) => ({
    value: c.categoriaID,
    label: c.nombre,
  }));

  return (
    <form className="form-container" onSubmit={handleSubmit}>
      <Alerts mensaje={mensajeError} tipo="error" />
      <Alerts mensaje={mensajeExito} tipo="exito" />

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

      <Select
        label="Select a Category"
        value={selectedCategoriaId}
        onChange={(event) => {
          setSelectedCategoriaId(event.target.value);
          setMensajeError("");
          setMensajeExito("");
        }}
        options={opcionesCategorias}
        required
      />

      <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
        <Button
          type="submit"
          texto={cargando ? "Asignando..." : "Assign Category"}
          disabled={
            cargando ||
            opcionesPaquetes.length === 0 ||
            opcionesCategorias.length === 0
          }
        />
      </div>
    </form>
  );
}

export default AssignCategory;