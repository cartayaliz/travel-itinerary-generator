import { useState, useEffect, useCallback } from "react";
import Select from "../../ui/Select";
import Button from "../../ui/Button";
import Alerts from "../../ui/Alerts";
import {
  obtenerCategorias,
  eliminarCategoria,
} from "../../../services/categoriasService";

function DeleteCategory() {
  const [categorias, setCategorias] = useState([]);
  const [selectedCategoriaId, setSelectedCategoriaId] = useState("");
  const [cargando, setCargando] = useState(false);
  const [mensajeError, setMensajeError] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");

  const cargarCategorias = useCallback(async () => {
    try {
      const lista = await obtenerCategorias();
      setCategorias(lista);
      setSelectedCategoriaId((prev) => {
        if (
          prev &&
          lista.some((c) => String(c.categoriaID) === String(prev))
        ) {
          return prev;
        }
        return lista.length > 0 ? String(lista[0].categoriaID) : "";
      });
    } catch (error) {
      console.error("Error al cargar categorías:", error);
      setMensajeError(error.message || "No se pudieron cargar las categorías.");
    }
  }, []);

  useEffect(() => {
    cargarCategorias();
  }, [cargarCategorias]);

  async function handleSubmit(event) {
    event.preventDefault();
    setMensajeError("");
    setMensajeExito("");

    if (!selectedCategoriaId) {
      setMensajeError("Por favor, selecciona una categoría para eliminar.");
      return;
    }

    setCargando(true);

    try {
      const categoriaEliminada = categorias.find(
        (c) => String(c.categoriaID) === String(selectedCategoriaId)
      );
      await eliminarCategoria(selectedCategoriaId);

      setMensajeExito(
        categoriaEliminada
          ? `Categoría "${categoriaEliminada.nombre}" eliminada correctamente.`
          : "Categoría eliminada correctamente."
      );
      await cargarCategorias();
    } catch (error) {
      console.error("Error al eliminar categoría:", error);
      setMensajeError(error.message || "No se pudo eliminar la categoría.");
    } finally {
      setCargando(false);
    }
  }

  const opcionesCategorias = categorias.map((c) => ({
    value: c.categoriaID,
    label: c.nombre,
  }));

  return (
    <form className="form-container" onSubmit={handleSubmit}>
      <Alerts mensaje={mensajeError} tipo="error" />
      <Alerts mensaje={mensajeExito} tipo="exito" />
      <Alerts
        mensaje="Esta acción eliminará la categoría seleccionada."
        tipo="warning"
      />

      <Select
        label="Select a Category to Delete"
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
          texto={cargando ? "Eliminando..." : "Delete Category"}
          disabled={cargando || opcionesCategorias.length === 0}
        />
      </div>
    </form>
  );
}

export default DeleteCategory;