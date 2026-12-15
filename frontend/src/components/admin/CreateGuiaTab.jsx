import { useState } from "react";
import Input from "../ui/Input";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import { hashearPasswordSHA256 } from "../../utils/crypto";
import { obtenerTokenActual } from "../../services/sessionService";

const API_BASE_URL = import.meta.env.VITE_API_URL || "http://localhost:5064/api";

function CreateGuiaTab() {
  const [nombre, setNombre] = useState("");
  const [userName, setUserName] = useState("");
  const [password, setPassword] = useState("");
  const [especialidad, setEspecialidad] = useState("");
  const [cargando, setCargando] = useState(false);
  const [mensajeError, setMensajeError] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");

  async function handleSubmit(e) {
    e.preventDefault();
    setMensajeError("");
    setMensajeExito("");

    if (!nombre.trim() || !userName.trim() || !password || !especialidad.trim()) {
      setMensajeError("Por favor, completa todos los campos.");
      return;
    }

    setCargando(true);
    try {
      const passwordHash = await hashearPasswordSHA256(password);
      const token = obtenerTokenActual();

      const response = await fetch(`${API_BASE_URL}/Guias`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          ...(token ? { Authorization: `Bearer ${token}` } : {}),
        },
        body: JSON.stringify({
          Nombre: nombre.trim(),
          UserName: userName.trim(),
          Password: passwordHash,
          Especialidad: especialidad.trim(),
        }),
      });

      const data = await response.json().catch(() => ({}));
      const errorMessage =
        typeof data === "string" ? data : data?.message;

      if (!response.ok) {
        throw new Error(errorMessage || "No se pudo crear el Guía Turístico.");
      }

      setMensajeExito(`Guía Turístico "${userName.trim()}" creado correctamente.`);
      setNombre("");
      setUserName("");
      setPassword("");
      setEspecialidad("");
    } catch (error) {
      setMensajeError(error.message || "Ocurrió un error al crear el Guía Turístico.");
    } finally {
      setCargando(false);
    }
  }

  return (
    <section className="guide-section">
      <div className="section-header">
        <h2>Crear Guía Turístico</h2>
      </div>

      <form className="form-container" onSubmit={handleSubmit}>
        <Alerts mensaje={mensajeError} />
        {mensajeExito && <Alerts mensaje={mensajeExito} tipo="exito" />}

        <Input
          label="Nombre completo"
          placeholder="Ej. Laura Gómez"
          value={nombre}
          onChange={(e) => {
            setNombre(e.target.value);
            setMensajeError("");
            setMensajeExito("");
          }}
        />

        <Input
          label="Nombre de usuario"
          placeholder="Ej. lgomez"
          value={userName}
          onChange={(e) => {
            setUserName(e.target.value);
            setMensajeError("");
            setMensajeExito("");
          }}
        />

        <Input
          label="Contraseña"
          type="password"
          placeholder="Ingresa la contraseña inicial"
          value={password}
          onChange={(e) => {
            setPassword(e.target.value);
            setMensajeError("");
            setMensajeExito("");
          }}
        />

        <Input
          label="Especialidad"
          placeholder="Ej. Senderismo y Naturaleza"
          value={especialidad}
          onChange={(e) => {
            setEspecialidad(e.target.value);
            setMensajeError("");
            setMensajeExito("");
          }}
        />

        <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
          <Button
            type="submit"
            texto={cargando ? "Guardando..." : "Crear Guía"}
            disabled={cargando}
          />
          <Button
            type="button"
            texto="Limpiar"
            onClick={() => {
              setNombre("");
              setUserName("");
              setPassword("");
              setEspecialidad("");
              setMensajeError("");
              setMensajeExito("");
            }}
          />
        </div>
      </form>
    </section>
  );
}

export default CreateGuiaTab;