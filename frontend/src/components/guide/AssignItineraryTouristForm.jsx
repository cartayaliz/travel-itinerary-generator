import { useEffect, useMemo, useState } from "react";
import Input from "../ui/Input";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import Select from "../ui/Select";
import { useAssignItineraryTourists } from "../../hooks/guide/useAssignItineraryTourists";
import { obtenerTuristas } from "../../services/turistaService";
import { obtenerGrupos } from "../../services/gruposService";

/** Valor reservado del select para crear un grupo nuevo en línea. */
const NUEVO_GRUPO = "__nuevo__";

/**
 * Permite asignar turistas a un itinerario
 * mediante POST /api/Itinerarios/{id}/turistas.
 *
 * Los turistas se eligen de una lista con buscador (nombre o username) y el
 * grupo de viaje se puede indicar, reutilizar uno existente o dejar el
 * automático del itinerario.
 */
function AssignItineraryTouristForm({
  defaultItineraryId = "",
  itineraries = [],
  onAssigned,
}) {
  const [itineraryId, setItineraryId] = useState(
    defaultItineraryId ? String(defaultItineraryId) : ""
  );
  const [tourists, setTourists] = useState([]);
  const [groups, setGroups] = useState([]);
  const [selectedIds, setSelectedIds] = useState([]);
  const [search, setSearch] = useState("");
  const [groupChoice, setGroupChoice] = useState("");
  const [newGroupName, setNewGroupName] = useState("");
  const [bulkGroupId, setBulkGroupId] = useState("");
  const [loadError, setLoadError] = useState("");
  const [validationError, setValidationError] = useState("");

  const {
    saving,
    error,
    success,
    assignTourists,
    clearMessages,
  } = useAssignItineraryTourists();

  useEffect(() => {
    if (defaultItineraryId) {
      setItineraryId(String(defaultItineraryId));
    }
  }, [defaultItineraryId]);

  // Carga los turistas (para el selector) y los grupos de viaje existentes.
  useEffect(() => {
    let cancelado = false;

    async function cargar() {
      const [resTuristas, resGrupos] = await Promise.allSettled([
        obtenerTuristas(),
        obtenerGrupos(),
      ]);

      if (cancelado) return;

      if (resTuristas.status === "fulfilled") {
        setTourists(resTuristas.value);
      } else {
        setLoadError(
          resTuristas.reason?.message ||
            "No se pudo cargar la lista de turistas."
        );
      }

      if (resGrupos.status === "fulfilled") {
        setGroups(resGrupos.value);
      }
    }

    cargar();
    return () => {
      cancelado = true;
    };
  }, []);

  const filtrados = useMemo(() => {
    const query = search.trim().toLowerCase();
    if (!query) return tourists;

    return tourists.filter((turista) => {
      const nombre = (turista.nombre ?? turista.Nombre ?? "").toLowerCase();
      const userName = (turista.userName ?? turista.UserName ?? "").toLowerCase();
      return nombre.includes(query) || userName.includes(query);
    });
  }, [tourists, search]);

  function etiquetaTurista(turista) {
    const id = turista.usuarioID ?? turista.UsuarioID;
    const nombre = turista.nombre ?? turista.Nombre ?? `Tourist #${id}`;
    const userName = turista.userName ?? turista.UserName;
    return userName ? `${nombre} (${userName})` : nombre;
  }

  /** Nombre visible del grupo actual de un turista, o null si no tiene. */
  function buscarNombreGrupo(grupoId) {
    if (grupoId === null || grupoId === undefined || grupoId === "") return null;
    const grupo = groups.find(
      (g) => String(g.grupoID ?? g.GrupoID) === String(grupoId)
    );
    if (!grupo) return null;
    return (
      grupo.nombre ?? grupo.Nombre ?? `Group #${grupo.grupoID ?? grupo.GrupoID}`
    );
  }

  function toggleTourist(id) {
    setValidationError("");
    setSelectedIds((prev) =>
      prev.includes(id)
        ? prev.filter((item) => item !== id)
        : [...prev, id]
    );
  }

  /**
   * Marca de golpe a todos los turistas de un grupo: el guía añade el
   * grupo completo en vez de ir miembro por miembro.
   */
  function addGroupMembers() {
    if (!bulkGroupId) return;

    const ids = tourists
      .filter(
        (turista) =>
          String(turista.grupoID ?? turista.GrupoID ?? "") === bulkGroupId
      )
      .map((turista) => turista.usuarioID ?? turista.UsuarioID);

    if (ids.length === 0) {
      setValidationError("Ese grupo todavía no tiene turistas asignados.");
      return;
    }

    setSelectedIds((prev) => [...new Set([...prev, ...ids])]);
    setSearch("");
    // Coherencia: si se añade el grupo, la asignación viaja con ese grupo.
    setGroupChoice(bulkGroupId);
    setValidationError("");
  }

  async function handleSubmit(event) {
    event.preventDefault();
    if (saving) return;

    setValidationError("");
    clearMessages();

    const parsedItineraryId = Number(itineraryId);
    if (!Number.isInteger(parsedItineraryId) || parsedItineraryId <= 0) {
      setValidationError("Selecciona o ingresa un ID de itinerario válido.");
      return;
    }

    if (selectedIds.length === 0) {
      setValidationError("Selecciona al menos un turista.");
      return;
    }

    const grupo = {};
    if (groupChoice === NUEVO_GRUPO) {
      const nombre = newGroupName.trim();
      if (!nombre) {
        setValidationError("Escribe el nombre del grupo nuevo.");
        return;
      }
      grupo.nombreGrupo = nombre;
    } else if (groupChoice) {
      grupo.grupoId = Number(groupChoice);
    }

    const fechaAsignacion = new Date().toISOString();

    const payload = selectedIds.map((turistaID) => ({
      TuristaID: turistaID,
      FechaAsignacion: fechaAsignacion,
    }));

    const ok = await assignTourists(parsedItineraryId, payload, grupo);

    if (ok) {
      setSelectedIds([]);
      setSearch("");
      setGroupChoice("");
      setNewGroupName("");
      if (typeof onAssigned === "function") {
        onAssigned({
          itineraryId: parsedItineraryId,
          touristIds: selectedIds,
        });
      }
    }
  }

  const groupOptions = [
    { value: "", label: "Auto — itinerary name (default)" },
    ...groups.map((grupo) => ({
      value: String(grupo.grupoID ?? grupo.GrupoID),
      label: grupo.nombre ?? grupo.Nombre ?? `Group #${grupo.grupoID ?? grupo.GrupoID}`,
    })),
    { value: NUEVO_GRUPO, label: "+ New group…" },
  ];

  return (
    <div className="form-container">
      <h3>Asignar Turistas a Itinerario</h3>

      <Alerts mensaje={loadError || validationError || error} />
      {success && <Alerts mensaje={success} tipo="exito" />}

      <form onSubmit={handleSubmit}>
        {itineraries.length > 0 ? (
          <div className="form-group" style={{ marginBottom: "0.75rem" }}>
            <label htmlFor="assign-target-itinerary">Itinerary</label>
            <select
              id="assign-target-itinerary"
              value={itineraryId}
              onChange={(event) => {
                setItineraryId(event.target.value);
                setValidationError("");
              }}
              required
            >
              <option value="">Select an itinerary</option>
              {itineraries.map((item) => {
                const id = item.itinerarioID ?? item.ItinerarioID;
                return (
                  <option key={`assign-${id}`} value={id}>
                    {item.nombre ?? item.Nombre ?? `Itinerary #${id}`}
                  </option>
                );
              })}
            </select>
          </div>
        ) : (
          <Input
            label="Itinerary ID"
            type="number"
            placeholder="4"
            value={itineraryId}
            onChange={(event) => {
              setItineraryId(event.target.value);
              setValidationError("");
            }}
            required
          />
        )}

        <div className="form-group" style={{ marginBottom: "0.75rem" }}>
          <label htmlFor="assign-tourist-search">Tourists</label>

          {groups.length > 0 && (
            <div
              style={{
                display: "flex",
                gap: "0.5rem",
                alignItems: "flex-end",
                marginBottom: "0.5rem",
              }}
            >
              <div style={{ flex: 1 }}>
                <select
                  id="assign-quick-group"
                  aria-label="Quick add: whole group"
                  value={bulkGroupId}
                  onChange={(event) => {
                    setBulkGroupId(event.target.value);
                    setValidationError("");
                  }}
                  style={{ width: "100%" }}
                >
                  <option value="">＋ Add whole group…</option>
                  {groups.map((grupo) => {
                    const id = grupo.grupoID ?? grupo.GrupoID;
                    const nombre =
                      grupo.nombre ?? grupo.Nombre ?? `Group #${id}`;
                    const total = tourists.filter(
                      (turista) =>
                        String(turista.grupoID ?? turista.GrupoID ?? "") ===
                        String(id)
                    ).length;
                    return (
                      <option key={`bulk-${id}`} value={String(id)}>
                        {nombre} ({total} {total === 1 ? "member" : "members"})
                      </option>
                    );
                  })}
                </select>
              </div>
              <Button
                texto="Add"
                type="button"
                onClick={addGroupMembers}
                disabled={!bulkGroupId}
              />
            </div>
          )}

          <input
            id="assign-tourist-search"
            type="search"
            placeholder="Search by name or username…"
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            style={{ width: "100%", marginBottom: "0.5rem" }}
          />
          <div
            style={{
              maxHeight: "180px",
              overflowY: "auto",
              border: "1px solid #ccc",
              borderRadius: "6px",
              padding: "0.5rem",
            }}
          >
            {filtrados.length === 0 && (
              <p style={{ margin: 0, opacity: 0.7 }}>
                {loadError ? "—" : "No tourists found."}
              </p>
            )}
            {filtrados.map((turista) => {
              const id = turista.usuarioID ?? turista.UsuarioID;
              const nombreGrupoActual = buscarNombreGrupo(
                turista.grupoID ?? turista.GrupoID
              );
              return (
                <label
                  key={`tourist-${id}`}
                  style={{ display: "block", padding: "0.2rem 0" }}
                >
                  <input
                    type="checkbox"
                    checked={selectedIds.includes(id)}
                    onChange={() => toggleTourist(id)}
                    style={{ marginRight: "0.5rem" }}
                  />
                  {etiquetaTurista(turista)}
                  <small style={{ opacity: 0.7 }}>
                    {nombreGrupoActual ? ` — ${nombreGrupoActual}` : " — no group"}
                  </small>
                </label>
              );
            })}
          </div>
          <small>{selectedIds.length} seleccionado(s)</small>
        </div>

        <Select
          label="Travel group"
          value={groupChoice}
          onChange={(event) => {
            const valor = event.target.value;
            setGroupChoice(valor);
            setValidationError("");
            // Elegir un grupo existente añade todos sus miembros a la
            // selección: asignar el grupo es asignar a su gente de golpe.
            if (valor && valor !== NUEVO_GRUPO) {
              const ids = tourists
                .filter(
                  (turista) =>
                    String(turista.grupoID ?? turista.GrupoID ?? "") === valor
                )
                .map((turista) => turista.usuarioID ?? turista.UsuarioID);
              if (ids.length > 0) {
                setSelectedIds((prev) => [...new Set([...prev, ...ids])]);
              }
            }
          }}
          options={groupOptions}
        />

        {groupChoice === NUEVO_GRUPO && (
          <Input
            label="New group name"
            placeholder="Familia García"
            value={newGroupName}
            onChange={(event) => {
              setNewGroupName(event.target.value);
              setValidationError("");
            }}
            required
          />
        )}

        <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
          <Button
            texto={saving ? "Assigning..." : "Assign Tourists"}
            type="submit"
            disabled={saving}
          />
        </div>
      </form>
    </div>
  );
}

export default AssignItineraryTouristForm;
