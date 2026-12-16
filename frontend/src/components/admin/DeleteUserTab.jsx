import { useState, useEffect, useCallback } from "react";
import Select from "../ui/Select";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import { obtenerUsuarios, eliminarUsuario } from "../../services/usuarioService";

const FILTRO_ROL_OPCIONES = [
  { value: "todos", label: "Todos los roles" },
  { value: "jefe", label: "Jefe de Operaciones" },
  { value: "guia", label: "Guía Turístico" },
  { value: "turista", label: "Turista" },
];

function normalizarTipoUsuario(tipo) {
  if (tipo === 1 || String(tipo).toLowerCase() === "guia") return "guia";
  if (tipo === 2 || String(tipo).toLowerCase() === "turista") return "turista";
  if (
    tipo === 3 ||
    String(tipo).toLowerCase() === "jefeoperaciones" ||
    String(tipo).toLowerCase() === "jefe"
  ) {
    return "jefe";
  }
  return "otro";
}

function etiquetaRol(rolNormalizado) {
  if (rolNormalizado === "jefe") return "Jefe de Operaciones";
  if (rolNormalizado === "guia") return "Guía Turístico";
  if (rolNormalizado === "turista") return "Turista";
  return "Usuario";
}

function DeleteUserTab() {
  const [usuarios, setUsuarios] = useState([]);
  const [filtroRol, setFiltroRol] = useState("todos");
  const [selectedUsuarioId, setSelectedUsuarioId] = useState("");

  const [cargando, setCargando] = useState(false);
  const [mensajeError, setMensajeError] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");

  const usuariosFiltrados = usuarios.filter((u) => {
    const rol = normalizarTipoUsuario(u.tipoUsuario ?? u.TipoUsuario);
    return filtroRol === "todos" || rol === filtroRol;
  });

  const cargarUsuarios = useCallback(async () => {
    try {
      const data = await obtenerUsuarios();
      const lista = Array.isArray(data)
        ? data.map((u) => ({
            usuarioID: u.usuarioID ?? u.UsuarioID,
            nombre: u.nombre ?? u.Nombre ?? "",
            userName: u.userName ?? u.UserName ?? "",
            tipoUsuario: u.tipoUsuario ?? u.TipoUsuario,
          }))
        : [];
      setUsuarios(lista);
    } catch (error) {
      console.error("Error al cargar usuarios:", error);
      setMensajeError(error.message || "No se pudieron cargar los usuarios.");
    }
  }, []);

  useEffect(() => {
    cargarUsuarios();
  }, [cargarUsuarios]);

  useEffect(() => {
    setSelectedUsuarioId((prev) => {
      if (
        prev &&
        usuariosFiltrados.some((u) => String(u.usuarioID) === String(prev))
      ) {
        return prev;
      }
      return usuariosFiltrados.length > 0
        ? String(usuariosFiltrados[0].usuarioID)
        : "";
    });
  }, [usuariosFiltrados]);

  async function handleDeleteSubmit(event) {
    event.preventDefault();
    setMensajeError("");
    setMensajeExito("");

    if (!selectedUsuarioId) {
      setMensajeError("Por favor, selecciona un usuario para eliminar.");
      return;
    }

    setCargando(true);

    try {
      const usuarioEliminado = usuarios.find(
        (u) => String(u.usuarioID) === String(selectedUsuarioId)
      );
      await eliminarUsuario(selectedUsuarioId);

      setMensajeExito(
        usuarioEliminado
          ? `Usuario "${usuarioEliminado.userName}" eliminado correctamente.`
          : "Usuario eliminado correctamente."
      );
      await cargarUsuarios();
    } catch (error) {
      console.error("Error al eliminar usuario:", error);
      setMensajeError(error.message || "No se pudo eliminar el usuario.");
    } finally {
      setCargando(false);
    }
  }

  const opcionesUsuarios = usuariosFiltrados.map((u) => {
    const rol = etiquetaRol(normalizarTipoUsuario(u.tipoUsuario));
    return {
      value: u.usuarioID,
      label: `${u.userName} (${rol})`,
    };
  });

  return (
    <form className="form-container" onSubmit={handleDeleteSubmit}>
      <Alerts mensaje={mensajeError} tipo="error" />
      <Alerts mensaje={mensajeExito} tipo="exito" />
      <Alerts
        mensaje="Esta acción eliminará el usuario seleccionado."
        tipo="warning"
      />

      <Select
        label="Filter by Role"
        value={filtroRol}
        onChange={(event) => {
          setFiltroRol(event.target.value);
          setMensajeError("");
          setMensajeExito("");
        }}
        options={FILTRO_ROL_OPCIONES}
      />

      <Select
        label="Select a User to Delete"
        value={selectedUsuarioId}
        onChange={(event) => {
          setSelectedUsuarioId(event.target.value);
          setMensajeError("");
          setMensajeExito("");
        }}
        options={opcionesUsuarios}
        required
      />

      <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
        <Button
          type="submit"
          texto={cargando ? "Eliminando..." : "Delete User"}
          disabled={cargando || opcionesUsuarios.length === 0}
        />
      </div>
    </form>
  );
}

export default DeleteUserTab;