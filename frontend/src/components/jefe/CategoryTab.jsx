import { useState, useEffect, useCallback } from "react";
import Input from "../ui/Input";
import Select from "../ui/Select";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import {
  obtenerCategorias,
  crearCategoria,
  eliminarCategoria,
} from "../../services/categoriasService";

/**
 * Subvista unificada para crear o eliminar categorías de paradas.
 */
function CategoriesTab() {
  const [modo, setModo] = useState("create"); // "create" | "delete"

  // Estado para crear categoría
  const [nombre, setNombre] = useState("");

  // Estado para eliminar categoría
  const [categorias, setCategorias] = useState([]);
  const [selectedCategoriaId, setSelectedCategoriaId] = useState("");

  // Estados comunes de feedback
  const [cargando, setCargando] = useState(false);
  const [mensajeError, setMensajeError] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");

  const cargarCategorias = useCallback(async () => {
    try {
      const lista = await obtenerCategorias();
      setCategorias(lista);
      setSelectedCategoriaId((prev) => {
        if (prev && lista.some((c) => String(c.categoriaID) === String(prev))) {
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
    if (modo === "delete") {
      cargarCategorias();
    }
  }, [modo, cargarCategorias]);

  function cambiarModo(nuevoModo) {
    setModo(nuevoModo);
    setMensajeError("");
    setMensajeExito("");
    setNombre("");
    setSelectedCategoriaId("");
  }

  async function handleCreateSubmit(event) {
    event.preventDefault();
    setMensajeError("");
    setMensajeExito("");

    if (!nombre.trim()) {
      setMensajeError("Por favor, ingresa el nombre de la categoría.");
      return;
    }

    setCargando(true);

    try {
      const data = await crearCategoria({
        Nombre: nombre.trim(),
      });

      setMensajeExito(
        data?.mensaje || `Categoría "${nombre.trim()}" creada exitosamente.`
      );
      setNombre("");
    } catch (error) {
      console.error("Error al crear categoría:", error);
      setMensajeError(error.message || "No se pudo crear la categoría.");
    } finally {
      setCargando(false);
    }
  }

  async function handleDeleteSubmit(event) {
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
    <section className="jefe-section">
      <div className="section-header">
        <h2>Categories</h2>
      </div>

      <div style={{ display: "flex", gap: "0.75rem", marginBottom: "1.25rem" }}>
        <Button
          type="button"
          texto="Create Category"
          disabled={cargando || modo === "create"}
          onClick={() => cambiarModo("create")}
        />
        <Button
          type="button"
          texto="Delete Category"
          disabled={cargando || modo === "delete"}
          onClick={() => cambiarModo("delete")}
        />
      </div>

      <Alerts mensaje={mensajeError} tipo="error" />
      <Alerts mensaje={mensajeExito} tipo="exito" />

      {modo === "create" ? (
        <form className="form-container" onSubmit={handleCreateSubmit}>
          <Input
            label="Category Name"
            placeholder="Escribe el nombre de la categoría"
            value={nombre}
            onChange={(event) => {
              setNombre(event.target.value);
              setMensajeError("");
              setMensajeExito("");
            }}
          />

          <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
            <Button
              type="submit"
              texto={cargando ? "Guardando..." : "Create Category"}
              disabled={cargando}
            />
            <Button
              type="button"
              texto="Limpiar"
              disabled={cargando}
              onClick={() => {
                setNombre("");
                setMensajeError("");
                setMensajeExito("");
              }}
            />
          </div>
        </form>
      ) : (
        <form className="form-container" onSubmit={handleDeleteSubmit}>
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
      )}
    </section>
  );
}

export default CategoriesTab;