import { useEffect, useMemo, useState } from "react";
import Input from "../ui/Input";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import ConfirmModal from "../ui/ConfirmModal";
import {
  obtenerGrupos,
  crearGrupo,
  actualizarGrupo,
  eliminarGrupo,
  reemplazarMiembros,
} from "../../services/gruposService";
import { obtenerTuristas } from "../../services/turistaService";

/**
 * Pestaña de gestión de grupos de viaje (guía y jefe): crear, renombrar,
 * eliminar (solo vacíos) y reasignar miembros con un selector que muestra
 * "Nombre (username)" — nunca IDs.
 */
function ManageGroupsTab() {
  const [grupos, setGrupos] = useState([]);
  const [turistas, setTuristas] = useState([]);
  const [cargando, setCargando] = useState(true);

  const [nuevoNombre, setNuevoNombre] = useState("");
  const [editandoId, setEditandoId] = useState(null);
  const [nombreEdicion, setNombreEdicion] = useState("");

  const [abriendoId, setAbriendoId] = useState(null);
  const [seleccion, setSeleccion] = useState([]);
  const [busqueda, setBusqueda] = useState("");

  const [guardando, setGuardando] = useState(false);
  const [grupoAEliminar, setGrupoAEliminar] = useState(null);
  const [mensajeError, setMensajeError] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");

  async function recargar() {
    const [resGrupos, resTuristas] = await Promise.allSettled([
      obtenerGrupos(),
      obtenerTuristas(),
    ]);

    if (resGrupos.status === "fulfilled") {
      setGrupos(resGrupos.value);
    } else {
      setMensajeError(
        resGrupos.reason?.message || "No se pudieron cargar los grupos."
      );
    }

    if (resTuristas.status === "fulfilled") {
      setTuristas(resTuristas.value);
    }
  }

  useEffect(() => {
    let cancelado = false;

    async function cargar() {
      await recargar();
      if (!cancelado) setCargando(false);
    }

    cargar();

    return () => {
      cancelado = true;
    };
  }, []);

  function limpiarMensajes() {
    setMensajeError("");
    setMensajeExito("");
  }

  function miembrosDe(grupoId) {
    return turistas.filter(
      (turista) =>
        String(turista.grupoID ?? turista.GrupoID ?? "") === String(grupoId)
    );
  }

  function etiquetaTurista(turista) {
    const id = turista.usuarioID ?? turista.UsuarioID;
    const nombre = turista.nombre ?? turista.Nombre ?? `Tourist #${id}`;
    const userName = turista.userName ?? turista.UserName;
    return userName ? `${nombre} (${userName})` : nombre;
  }

  function nombreDeGrupo(grupo) {
    return (
      grupo.nombre ?? grupo.Nombre ?? `Group #${grupo.grupoID ?? grupo.GrupoID}`
    );
  }

  function buscarNombreGrupo(grupoId) {
    if (grupoId === null || grupoId === undefined) return null;
    const grupo = grupos.find(
      (g) => String(g.grupoID ?? g.GrupoID) === String(grupoId)
    );
    return grupo ? nombreDeGrupo(grupo) : null;
  }

  const filtrados = useMemo(() => {
    const query = busqueda.trim().toLowerCase();
    if (!query) return turistas;

    return turistas.filter((turista) => {
      const nombre = (turista.nombre ?? turista.Nombre ?? "").toLowerCase();
      const userName = (turista.userName ?? turista.UserName ?? "").toLowerCase();
      return nombre.includes(query) || userName.includes(query);
    });
  }, [turistas, busqueda]);

  async function handleCrear(event) {
    event.preventDefault();
    limpiarMensajes();

    const nombre = nuevoNombre.trim();
    if (!nombre) {
      setMensajeError("Escribe el nombre del grupo.");
      return;
    }

    setGuardando(true);
    try {
      await crearGrupo(nombre);
      setNuevoNombre("");
      setMensajeExito(`Grupo "${nombre}" creado exitosamente.`);
      await recargar();
    } catch (error) {
      setMensajeError(error.message || "No se pudo crear el grupo.");
    } finally {
      setGuardando(false);
    }
  }

  async function handleRenombrar(grupoId) {
    limpiarMensajes();

    const nombre = nombreEdicion.trim();
    if (!nombre) {
      setMensajeError("El nombre del grupo no puede quedar vacío.");
      return;
    }

    setGuardando(true);
    try {
      await actualizarGrupo(grupoId, nombre);
      setEditandoId(null);
      setMensajeExito("Grupo renombrado exitosamente.");
      await recargar();
    } catch (error) {
      setMensajeError(error.message || "No se pudo renombrar el grupo.");
    } finally {
      setGuardando(false);
    }
  }

  async function handleEliminar() {
    if (!grupoAEliminar) return;
    limpiarMensajes();

    setGuardando(true);
    try {
      await eliminarGrupo(grupoAEliminar.grupoID ?? grupoAEliminar.GrupoID);
      setMensajeExito(
        `Grupo "${nombreDeGrupo(grupoAEliminar)}" eliminado exitosamente.`
      );
      await recargar();
    } catch (error) {
      setMensajeError(error.message || "No se pudo eliminar el grupo.");
    } finally {
      setGuardando(false);
      setGrupoAEliminar(null);
    }
  }

  function abrirMiembros(grupo) {
    limpiarMensajes();
    const grupoId = grupo.grupoID ?? grupo.GrupoID;
    setAbriendoId(grupoId);
    setBusqueda("");
    setSeleccion(
      miembrosDe(grupoId).map(
        (turista) => turista.usuarioID ?? turista.UsuarioID
      )
    );
  }

  function toggleTurista(id) {
    setSeleccion((prev) =>
      prev.includes(id)
        ? prev.filter((item) => item !== id)
        : [...prev, id]
    );
  }

  async function handleGuardarMiembros() {
    if (abriendoId === null) return;
    limpiarMensajes();

    setGuardando(true);
    try {
      await reemplazarMiembros(abriendoId, seleccion);
      setAbriendoId(null);
      setMensajeExito("Miembros del grupo actualizados exitosamente.");
      await recargar();
    } catch (error) {
      setMensajeError(error.message || "No se pudieron guardar los miembros.");
    } finally {
      setGuardando(false);
    }
  }

  const mensajeEliminar = grupoAEliminar
    ? (() => {
        const id = grupoAEliminar.grupoID ?? grupoAEliminar.GrupoID;
        const total = miembrosDe(id).length;
        return (
          `¿Eliminar el grupo "${nombreDeGrupo(grupoAEliminar)}"?` +
          (total > 0 ? ` Sus ${total} miembro(s) quedarán sin grupo.` : "") +
          " Esta acción no se puede deshacer."
        );
      })()
    : "";

  return (
    <section className="jefe-section">
      <div className="section-header">
        <h2>Manage Groups</h2>
      </div>

      <Alerts mensaje={mensajeError} tipo="error" />
      <Alerts mensaje={mensajeExito} tipo="exito" />

      <form className="form-container" onSubmit={handleCrear}>
        <Input
          label="New Group Name"
          placeholder="Familia García"
          value={nuevoNombre}
          onChange={(event) => {
            setNuevoNombre(event.target.value);
            limpiarMensajes();
          }}
        />
        <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
          <Button
            type="submit"
            texto={guardando ? "Guardando..." : "Create Group"}
            disabled={guardando}
          />
        </div>
      </form>

      <div style={{ marginTop: "1.5rem" }}>
        {cargando && <p>Cargando grupos...</p>}

        {!cargando && grupos.length === 0 && !mensajeError && (
          <p>No hay grupos todavía. Crea el primero arriba.</p>
        )}

        {grupos.map((grupo) => {
          const grupoId = grupo.grupoID ?? grupo.GrupoID;
          const miembros = miembrosDe(grupoId);
          const conMiembros = miembros.length > 0;
          const editando = editandoId === grupoId;
          const panelAbierto = abriendoId === grupoId;

          return (
            <div
              key={`grupo-${grupoId}`}
              style={{
                border: "1px solid #ddd",
                borderRadius: "8px",
                padding: "0.75rem 1rem",
                marginBottom: "0.75rem",
              }}
            >
              <div
                style={{
                  display: "flex",
                  gap: "0.75rem",
                  alignItems: "center",
                  flexWrap: "wrap",
                }}
              >
                {editando ? (
                  <>
                    <Input
                      label="Group name"
                      value={nombreEdicion}
                      onChange={(event) => setNombreEdicion(event.target.value)}
                    />
                    <Button
                      texto="Save"
                      onClick={() => handleRenombrar(grupoId)}
                      disabled={guardando}
                    />
                    <Button
                      texto="Cancel"
                      onClick={() => setEditandoId(null)}
                      disabled={guardando}
                    />
                  </>
                ) : (
                  <>
                    <strong style={{ flex: 1 }}>
                      {nombreDeGrupo(grupo)}
                    </strong>
                    <small>
                      {miembros.length}{" "}
                      {miembros.length === 1 ? "member" : "members"}
                    </small>
                    <Button
                      texto="Rename"
                      onClick={() => {
                        limpiarMensajes();
                        setEditandoId(grupoId);
                        setNombreEdicion(nombreDeGrupo(grupo));
                      }}
                      disabled={guardando}
                    />
                    <Button
                      texto={panelAbierto ? "Close" : "Members"}
                      onClick={() => {
                        if (panelAbierto) {
                          setAbriendoId(null);
                          limpiarMensajes();
                        } else {
                          abrirMiembros(grupo);
                        }
                      }}
                      disabled={guardando}
                    />
                    <Button
                      texto="Delete"
                      className="btn-delete"
                      onClick={() => {
                        limpiarMensajes();
                        setGrupoAEliminar(grupo);
                      }}
                      disabled={guardando}
                      title={
                        conMiembros
                          ? "Its members will be left without a group"
                          : undefined
                      }
                    />
                  </>
                )}
              </div>

              {panelAbierto && (
                <div
                  style={{
                    marginTop: "0.75rem",
                    borderTop: "1px dashed #ddd",
                    paddingTop: "0.75rem",
                  }}
                >
                  <label htmlFor={`miembros-${grupoId}`}>Members</label>
                  <input
                    id={`miembros-${grupoId}`}
                    type="search"
                    placeholder="Search by name or username…"
                    value={busqueda}
                    onChange={(event) => setBusqueda(event.target.value)}
                    style={{ width: "100%", margin: "0.5rem 0" }}
                  />
                  <div
                    style={{
                      maxHeight: "200px",
                      overflowY: "auto",
                      border: "1px solid #ccc",
                      borderRadius: "6px",
                      padding: "0.5rem",
                    }}
                  >
                    {filtrados.length === 0 && (
                      <p style={{ margin: 0, opacity: 0.7 }}>
                        No tourists found.
                      </p>
                    )}
                    {filtrados.map((turista) => {
                      const id = turista.usuarioID ?? turista.UsuarioID;
                      const grupoActualId = turista.grupoID ?? turista.GrupoID;
                      const enOtroGrupo =
                        grupoActualId &&
                        String(grupoActualId) !== String(grupoId);
                      const nombreGrupoActual = buscarNombreGrupo(grupoActualId);

                      return (
                        <label
                          key={`miembro-${id}`}
                          style={{ display: "block", padding: "0.2rem 0" }}
                        >
                          <input
                            type="checkbox"
                            checked={seleccion.includes(id)}
                            onChange={() => toggleTurista(id)}
                            style={{ marginRight: "0.5rem" }}
                          />
                          {etiquetaTurista(turista)}
                          {enOtroGrupo && (
                            <small style={{ opacity: 0.7 }}>
                              {" "}
                              — currently in{" "}
                              {nombreGrupoActual || "another group"}
                            </small>
                          )}
                        </label>
                      );
                    })}
                  </div>
                  <div style={{ marginTop: "0.75rem", display: "flex", gap: "1rem" }}>
                    <Button
                      texto={guardando ? "Saving..." : "Save Members"}
                      onClick={handleGuardarMiembros}
                      disabled={guardando}
                    />
                    <Button
                      texto="Cancel"
                      onClick={() => setAbriendoId(null)}
                      disabled={guardando}
                    />
                    <small style={{ alignSelf: "center" }}>
                      {seleccion.length} selected
                    </small>
                  </div>
                </div>
              )}
            </div>
          );
        })}
      </div>

      {grupoAEliminar && (
        <ConfirmModal
          title="Eliminar grupo"
          message={mensajeEliminar}
          confirmText="Sí, eliminar"
          isDestructive
          onConfirm={handleEliminar}
          onCancel={() => setGrupoAEliminar(null)}
        />
      )}
    </section>
  );
}

export default ManageGroupsTab;
