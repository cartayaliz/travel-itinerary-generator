import { useState } from "react";
import Input from "../ui/Input";
import Select from "../ui/Select";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import { crearJefe, crearGuia } from "../../services/usuarioService";

const ROL_CREACION_OPCIONES = [
  { value: "jefe", label: "Jefe de Operaciones" },
  { value: "guia", label: "Guía Turístico" },
];

function CreateUserTab() {
  const [rolCreacion, setRolCreacion] = useState("jefe");
  const [nombre, setNombre] = useState("");
  const [userName, setUserName] = useState("");
  const [password, setPassword] = useState("");
  const [especialidad, setEspecialidad] = useState("");

  const [cargando, setCargando] = useState(false);
  const [mensajeError, setMensajeError] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");

  function limpiarCampos() {
    setNombre("");
    setUserName("");
    setPassword("");
    setEspecialidad("");
  }

  function limpiarTodo() {
    limpiarCampos();
    setMensajeError("");
    setMensajeExito("");
  }

  function handleRolChange(event) {
    const nuevoRol = event?.target ? event.target.value : event;
    setRolCreacion(nuevoRol);
    setEspecialidad("");
    setMensajeError("");
    setMensajeExito("");
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setMensajeError("");
    setMensajeExito("");

    const requiereEspecialidad = rolCreacion === "guia";
    if (
      !nombre.trim() ||
      !userName.trim() ||
      !password ||
      (requiereEspecialidad && !especialidad.trim())
    ) {
      setMensajeError("Por favor, completa todos los campos.");
      return;
    }

    setCargando(true);

    try {
      if (rolCreacion === "guia") {
        const data = await crearGuia({
          nombre,
          userName,
          password,
          especialidad,
        });
        setMensajeExito(
          data?.mensaje ||
            `Guía Turístico "${userName.trim()}" creado correctamente.`
        );
      } else {
        const data = await crearJefe({
          nombre,
          userName,
          password,
        });
        setMensajeExito(
          data?.mensaje ||
            `Jefe de Operaciones "${userName.trim()}" creado correctamente.`
        );
      }

      limpiarCampos();
    } catch (error) {
      console.error("Error al crear usuario:", error);
      setMensajeError(
        error.message ||
          (rolCreacion === "guia"
            ? "No se pudo crear el Guía Turístico."
            : "No se pudo crear el Jefe de Operaciones.")
      );
    } finally {
      setCargando(false);
    }
  }

  return (
    <form className="form-container" onSubmit={handleSubmit}>
      <Alerts mensaje={mensajeError} tipo="error" />
      <Alerts mensaje={mensajeExito} tipo="exito" />

      <Select
        label="Role"
        value={rolCreacion}
        onChange={handleRolChange}
        options={ROL_CREACION_OPCIONES}
      />

      <Input
        label="Nombre completo"
        placeholder={
          rolCreacion === "guia" ? "Ej. Laura Gómez" : "Ej. Carlos Mendoza"
        }
        value={nombre}
        onChange={(event) => {
          setNombre(event.target.value);
          setMensajeError("");
          setMensajeExito("");
        }}
      />

      <Input
        label="Nombre de usuario"
        placeholder={rolCreacion === "guia" ? "Ej. lgomez" : "Ej. cmendoza"}
        value={userName}
        onChange={(event) => {
          setUserName(event.target.value);
          setMensajeError("");
          setMensajeExito("");
        }}
      />

      <Input
        label="Contraseña"
        type="password"
        placeholder="Ingresa la contraseña inicial"
        value={password}
        onChange={(event) => {
          setPassword(event.target.value);
          setMensajeError("");
          setMensajeExito("");
        }}
      />

      {rolCreacion === "guia" && (
        <Input
          label="Especialidad"
          placeholder="Ej. Senderismo y Naturaleza"
          value={especialidad}
          onChange={(event) => {
            setEspecialidad(event.target.value);
            setMensajeError("");
            setMensajeExito("");
          }}
        />
      )}

      <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
        <Button
          type="submit"
          texto={cargando ? "Guardando..." : "Create User"}
          disabled={cargando}
        />
        <Button
          type="button"
          texto="Limpiar"
          disabled={cargando}
          onClick={limpiarTodo}
        />
      </div>
    </form>
  );
}

export default CreateUserTab;