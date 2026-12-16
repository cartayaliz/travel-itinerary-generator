import { useMemo, useState } from "react";
import Button from "../ui/Button";

const idOf = (tourist) => tourist.usuarioID ?? tourist.UsuarioID;
const groupOf = (tourist) => tourist.grupoID ?? tourist.GrupoID;
const labelOf = (tourist) => {
  const id = idOf(tourist);
  const name = tourist.nombre ?? tourist.Nombre ?? `Tourist #${id}`;
  const username = tourist.userName ?? tourist.UserName;
  return username ? `${name} (@${username})` : name;
};

/** Editor de membresía con indicación de traslados y bajas antes de guardar. */
function GroupMembersEditor({ group, groups, tourists, busy, onSave, onCancel }) {
  const groupId = group.grupoID ?? group.GrupoID;
  const currentIds = tourists.filter((t) => String(groupOf(t) ?? "") === String(groupId)).map(idOf);
  const [selected, setSelected] = useState(currentIds);
  const [search, setSearch] = useState("");
  const query = search.trim().toLocaleLowerCase();

  const filtered = useMemo(() => tourists.filter((tourist) => {
    const name = (tourist.nombre ?? tourist.Nombre ?? "").toLocaleLowerCase();
    const username = (tourist.userName ?? tourist.UserName ?? "").toLocaleLowerCase();
    return !query || name.includes(query) || username.includes(query);
  }), [tourists, query]);

  const removed = currentIds.filter((id) => !selected.includes(id)).length;
  const moved = selected.filter((id) => {
    const tourist = tourists.find((item) => idOf(item) === id);
    const currentGroup = groupOf(tourist ?? {});
    return currentGroup != null && String(currentGroup) !== String(groupId);
  }).length;

  function toggle(id) {
    setSelected((items) => items.includes(id) ? items.filter((item) => item !== id) : [...items, id]);
  }

  return (
    <div className="group-members-editor">
      <div className="group-members-editor__summary">
        <span><strong>{selected.length}</strong> selected</span>
        {moved > 0 && <span>{moved} will move from another group</span>}
        {removed > 0 && <span>{removed} will leave this group</span>}
      </div>
      <input
        className="group-search"
        type="search"
        aria-label="Search tourists"
        placeholder="Search by name or username"
        value={search}
        onChange={(event) => setSearch(event.target.value)}
      />
      <div className="group-members-grid">
        {filtered.map((tourist) => {
          const id = idOf(tourist);
          const currentGroupId = groupOf(tourist);
          const otherGroup = groups.find((item) =>
            String(item.grupoID ?? item.GrupoID) === String(currentGroupId)
          );
          const otherGroupName = otherGroup?.nombre ?? otherGroup?.Nombre;
          return (
            <label className="group-member-option" key={id}>
              <input type="checkbox" checked={selected.includes(id)} onChange={() => toggle(id)} />
              <span>{labelOf(tourist)}</span>
              {otherGroupName && String(currentGroupId) !== String(groupId) && (
                <small>Currently in {otherGroupName}</small>
              )}
            </label>
          );
        })}
        {filtered.length === 0 && <p className="group-empty">No tourists found.</p>}
      </div>
      <div className="group-members-editor__actions">
        <Button texto={busy ? "Saving..." : "Save changes"} onClick={() => onSave(groupId, selected)} disabled={busy} />
        <Button texto="Cancel" className="btn-secondary" onClick={onCancel} disabled={busy} />
      </div>
      {(moved > 0 || removed > 0) && (
        <p className="group-members-editor__notice">
          Saving moves selected tourists from their current group and leaves unchecked members without a group.
        </p>
      )}
    </div>
  );
}

export default GroupMembersEditor;
