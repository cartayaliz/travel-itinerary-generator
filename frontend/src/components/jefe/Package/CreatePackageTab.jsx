import { useState } from "react";
import Input from "../../../components/ui/Input";
import Button from "../../../components/ui/Button";
import Alerts from "../../../components/ui/Alerts";
import { crearPaquete } from "../../../services/paqueteService";

function CreatePackageTab() {
  const [nombre, setNombre] = useState("");
  const [destino, setDestino] = useState("");
  const [cargando, setCargando] = useState(false);
  const [mensajeError, setMensajeError] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");

  function limpiarFormulario() {
    setNombre("");
    setDestino("");
    setMensajeError("");
    setMensajeExito("");
  }

  async function handleSubmit(event) {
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

  return (
    <form className="form-container" onSubmit={handleSubmit}>
      <Alerts mensaje={mensajeError} tipo="error" />
      <Alerts mensaje={mensajeExito} tipo="exito" />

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
          onClick={limpiarFormulario}
        />
      </div>
    </form>
  );
}

export default CreatePackageTab;