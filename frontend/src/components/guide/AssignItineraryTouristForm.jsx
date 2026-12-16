import { useEffect, useState } from "react";
import "../../styles/groups.css";
import Input from "../ui/Input";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import { useAssignItineraryTourists } from "../../hooks/guide/useAssignItineraryTourists";
import { obtenerTuristas } from "../../services/turistaService";
import { obtenerGrupos } from "../../services/gruposService";
import TouristMultiSelector from "./TouristMultiSelector";
import TravelGroupAssignment, { NEW_GROUP } from "../groups/TravelGroupAssignment";

/** Añade participantes al itinerario; los cambios de grupo son explícitos y opcionales. */
function AssignItineraryTouristForm({ defaultItineraryId = "", itineraries = [], onAssigned }) {
  const [itineraryId, setItineraryId] = useState(defaultItineraryId ? String(defaultItineraryId) : "");
  const [tourists, setTourists] = useState([]);
  const [groups, setGroups] = useState([]);
  const [selectedIds, setSelectedIds] = useState([]);
  const [groupEnabled, setGroupEnabled] = useState(false);
  const [groupChoice, setGroupChoice] = useState("");
  const [newGroupName, setNewGroupName] = useState("");
  const [loadError, setLoadError] = useState("");
  const [validationError, setValidationError] = useState("");
  const [loading, setLoading] = useState(true);
  const { saving, error, success, assignTourists, clearMessages } = useAssignItineraryTourists();

  useEffect(() => {
    if (defaultItineraryId) setItineraryId(String(defaultItineraryId));
  }, [defaultItineraryId]);

  useEffect(() => {
    let active = true;
    async function load() {
      const [touristsResult, groupsResult] = await Promise.allSettled([obtenerTuristas(), obtenerGrupos()]);
      if (!active) return;
      if (touristsResult.status === "fulfilled") setTourists(touristsResult.value);
      else setLoadError(touristsResult.reason?.message || "Could not load tourists. Try again.");
      if (groupsResult.status === "fulfilled") setGroups(groupsResult.value);
      else setLoadError((current) => current || "Could not load travel groups. Group quick-add is unavailable.");
      setLoading(false);
    }
    void load();
    return () => { active = false; };
  }, []);

  function toggleTourist(id) {
    setValidationError("");
    setSelectedIds((current) => current.includes(id)
      ? current.filter((item) => item !== id)
      : [...current, id]);
  }

  function addGroupMembers(groupId) {
    const ids = tourists
      .filter((tourist) => String(tourist.grupoID ?? tourist.GrupoID ?? "") === String(groupId))
      .map((tourist) => tourist.usuarioID ?? tourist.UsuarioID);
    if (!ids.length) {
      setValidationError("That group has no members to add.");
      return;
    }
    setSelectedIds((current) => [...new Set([...current, ...ids])]);
    setValidationError("");
  }

  const movingCount = groupChoice && groupChoice !== NEW_GROUP
    ? selectedIds.filter((id) => {
        const tourist = tourists.find((item) => (item.usuarioID ?? item.UsuarioID) === id);
        const currentGroupId = tourist?.grupoID ?? tourist?.GrupoID;
        return currentGroupId != null && String(currentGroupId) !== groupChoice;
      }).length
    : 0;

  async function handleSubmit(event) {
    event.preventDefault();
    if (saving || loading) return;
    setValidationError("");
    clearMessages();

    const id = Number(itineraryId);
    if (!Number.isInteger(id) || id <= 0) {
      setValidationError("Select a valid itinerary.");
      return;
    }
    if (!selectedIds.length) {
      setValidationError("Select at least one tourist.");
      return;
    }

    const group = {};
    if (groupEnabled) {
      if (!groupChoice) {
        setValidationError("Choose the destination group or turn off the group update.");
        return;
      }
      if (groupChoice === NEW_GROUP) {
        if (!newGroupName.trim()) {
          setValidationError("Enter a name for the new group.");
          return;
        }
        group.nombreGrupo = newGroupName.trim();
      } else {
        group.grupoId = Number(groupChoice);
      }
    }

    const timestamp = new Date().toISOString();
    const payload = selectedIds.map((touristID) => ({ TuristaID: touristID, FechaAsignacion: timestamp }));
    const ok = await assignTourists(id, payload, group);
    if (!ok) return;

    const [updatedTourists, updatedGroups] = await Promise.allSettled([
      obtenerTuristas(),
      obtenerGrupos(),
    ]);
    if (updatedTourists.status === "fulfilled") setTourists(updatedTourists.value);
    if (updatedGroups.status === "fulfilled") setGroups(updatedGroups.value);
    if (updatedTourists.status === "rejected" || updatedGroups.status === "rejected") {
      setLoadError("The assignment was saved, but the participant list could not be refreshed.");
    }

    setSelectedIds([]);
    setGroupEnabled(false);
    setGroupChoice("");
    setNewGroupName("");
    if (onAssigned) onAssigned({ itineraryId: id, touristIds: payload.map((item) => item.TuristaID) });
  }

  return (
    <section className="form-container assign-tourists-page">
      <header className="assign-tourists-page__header">
        <h3>Add tourists to an itinerary</h3>
        <p>Choose participants, then optionally update their travel group.</p>
      </header>
      <Alerts mensaje={loadError || validationError || error} />
      {success && <Alerts mensaje={success} tipo="exito" />}

      <form onSubmit={handleSubmit}>
        {itineraries.length ? (
          <div className="form-group">
            <label htmlFor="assign-target-itinerary">Itinerary</label>
            <select id="assign-target-itinerary" value={itineraryId} onChange={(event) => setItineraryId(event.target.value)} required>
              <option value="">Select an itinerary</option>
              {itineraries.map((item) => {
                const id = item.itinerarioID ?? item.ItinerarioID;
                return <option key={id} value={id}>{item.nombre ?? item.Nombre ?? `Itinerary #${id}`}</option>;
              })}
            </select>
          </div>
        ) : (
          <Input label="Itinerary ID" type="number" placeholder="4" value={itineraryId} onChange={(event) => setItineraryId(event.target.value)} required />
        )}

        {loading ? <p>Loading tourists...</p> : (
          <TouristMultiSelector
            tourists={tourists}
            groups={groups}
            selectedIds={selectedIds}
            onToggle={toggleTourist}
            onAddGroup={addGroupMembers}
          />
        )}

        <TravelGroupAssignment
          groups={groups}
          enabled={groupEnabled}
          onEnabledChange={(enabled) => {
            setGroupEnabled(enabled);
            if (!enabled) { setGroupChoice(""); setNewGroupName(""); }
          }}
          value={groupChoice}
          onChange={setGroupChoice}
          newName={newGroupName}
          onNewNameChange={setNewGroupName}
          movingCount={movingCount}
        />

        <div className="assign-tourists-page__footer">
          <p>Already assigned participants remain on the itinerary. Only new selections are added; existing group membership is preserved unless you enable the option above.</p>
          <Button texto={saving ? "Adding..." : "Add tourists"} type="submit" disabled={saving || loading || Boolean(loadError && !tourists.length)} />
        </div>
      </form>
    </section>
  );
}

export default AssignItineraryTouristForm;
