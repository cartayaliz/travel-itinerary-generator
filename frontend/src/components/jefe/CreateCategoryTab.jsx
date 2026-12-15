import { useState } from "react";
import Input from "../ui/Input";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import { crearCategoria } from "../../services/categoriasService";

/**
 * Subvista para que el Jefe de Operaciones cree una categoría.
 */
function CreateCategoryTab() {
  const [nombre, setNombre] = useState("");
  const [cargando, setCargando] = useState(false);
  const [mensajeError, setMensajeError] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");

  async function handleSubmit(event) {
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
      setMensajeError(
        error.message || "No se pudo crear la categoría."
      );
    } finally {
      setCargando(false);
    }
  }

  return (
    <section className="jefe-section">
      <div className="section-header">
        <h2>Create Category</h2>
      </div>

      <form className="form-container" onSubmit={handleSubmit}>
        <Alerts mensaje={mensajeError} tipo="error" />
        <Alerts mensaje={mensajeExito} tipo="exito" />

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
    </section>
  );
}

export default CreateCategoryTab;