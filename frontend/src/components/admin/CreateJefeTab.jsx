import { useState } from "react";
import Input from "../ui/Input";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import { hashearPasswordSHA256 } from "../../utils/crypto";
import { obtenerTokenActual } from "../../services/sessionService";

const API_BASE_URL = import.meta.env.VITE_API_URL || "http://localhost:5064/api";

function CreateJefeTab() {
  const [nombre, setNombre] = useState("");
  const [userName, setUserName] = useState("");
  const [password, setPassword] = useState("");
  const [cargando, setCargando] = useState(false);
  const [mensajeError, setMensajeError] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");

  async function handleSubmit(e) {
    e.preventDefault();
    setMensajeError("");
    setMensajeExito("");

    if (!nombre.trim() || !userName.trim() || !password) {
      setMensajeError("Por favor, completa todos los campos.");
      return;
    }

    setCargando(true);
    try {
      const passwordHash = await hashearPasswordSHA256(password);
      const token = obtenerTokenActual();

      const response = await fetch(`${API_BASE_URL}/Jefes`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          ...(token ? { Authorization: `Bearer ${token}` } : {}),
        },
        body: JSON.stringify({
          Nombre: nombre.trim(),
          UserName: userName.trim(),
          Password: passwordHash,
        }),
      });

      const data = await response.json().catch(() => ({}));
      const errorMessage =
        typeof data === "string" ? data : data?.message;

      if (!response.ok) {
        throw new Error(errorMessage || "No se pudo crear el Jefe de Operaciones.");
      }

      setMensajeExito(`Jefe de Operaciones "${userName.trim()}" creado correctamente.`);
      setNombre("");
      setUserName("");
      setPassword("");
    } catch (error) {
      setMensajeError(error.message || "Ocurrió un error al crear el Jefe de Operaciones.");
    } finally {
      setCargando(false);
    }
  }

  return (
    <section className="guide-section">
      <div className="section-header">
        <h2>Crear Jefe de Operaciones</h2>
      </div>

      <form className="form-container" onSubmit={handleSubmit}>
        <Alerts mensaje={mensajeError} />
        {mensajeExito && <Alerts mensaje={mensajeExito} tipo="exito" />}

        <Input
          label="Nombre completo"
          placeholder="Ej. Carlos Mendoza"
          value={nombre}
          onChange={(e) => {
            setNombre(e.target.value);
            setMensajeError("");
            setMensajeExito("");
          }}
        />

        <Input
          label="Nombre de usuario"
          placeholder="Ej. cmendoza"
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

        <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
          <Button
            type="submit"
            texto={cargando ? "Guardando..." : "Crear Jefe"}
            disabled={cargando}
          />
          <Button
            type="button"
            texto="Limpiar"
            onClick={() => {
              setNombre("");
              setUserName("");
              setPassword("");
              setMensajeError("");
              setMensajeExito("");
            }}
          />
        </div>
      </form>
    </section>
  );
}

export default CreateJefeTab;