import { useMemo, useState } from "react";

const getId = (tourist) => tourist.usuarioID ?? tourist.UsuarioID;
const getGroupId = (tourist) => tourist.grupoID ?? tourist.GrupoID;
const getLabel = (tourist) => {
  const id = getId(tourist);
  const name = tourist.nombre ?? tourist.Nombre ?? `Tourist #${id}`;
  const username = tourist.userName ?? tourist.UserName;
  return username ? `${name} (@${username})` : name;
};

/** Selector compacto con búsqueda, incorporación rápida de grupos y resumen. */
function TouristMultiSelector({ tourists, groups, selectedIds, onToggle, onAddGroup }) {
  const [search, setSearch] = useState("");
  const [groupToAdd, setGroupToAdd] = useState("");
  const query = search.trim().toLocaleLowerCase();

  const filtered = useMemo(() => tourists.filter((tourist) => {
    const name = (tourist.nombre ?? tourist.Nombre ?? "").toLocaleLowerCase();
    const username = (tourist.userName ?? tourist.UserName ?? "").toLocaleLowerCase();
    return !query || name.includes(query) || username.includes(query);
  }), [tourists, query]);

  return (
    <section className="assign-tourist-picker" aria-label="Choose itinerary participants">
      <div className="assign-tourist-picker__toolbar">
        <input
          className="group-search"
          type="search"
          aria-label="Search tourists"
          placeholder="Search tourists by name or username"
          value={search}
          onChange={(event) => setSearch(event.target.value)}
        />
        {groups.length > 0 && (
          <div className="assign-tourist-picker__quick-add">
            <select aria-label="Add members from a group" value={groupToAdd} onChange={(event) => setGroupToAdd(event.target.value)}>
              <option value="">Add a whole group…</option>
              {groups.map((group) => {
                const id = group.grupoID ?? group.GrupoID;
                const name = group.nombre ?? group.Nombre ?? `Group #${id}`;
                const count = tourists.filter((tourist) => String(getGroupId(tourist)) === String(id)).length;
                return <option key={id} value={id}>{name} ({count})</option>;
              })}
            </select>
            <button type="button" className="btn-secondary" disabled={!groupToAdd} onClick={() => {
              onAddGroup(groupToAdd);
              setGroupToAdd("");
              setSearch("");
            }}>Add group</button>
          </div>
        )}
      </div>

      <div className="assign-tourist-picker__summary">
        <strong>{selectedIds.length} selected</strong>
        <span>Choose individual tourists or add every member of a group.</span>
      </div>

      <div className="assign-tourist-options">
        {filtered.map((tourist) => {
          const id = getId(tourist);
          const currentGroup = groups.find((group) =>
            String(group.grupoID ?? group.GrupoID) === String(getGroupId(tourist))
          );
          const groupName = currentGroup?.nombre ?? currentGroup?.Nombre;
          return (
            <label className={`assign-tourist-option ${selectedIds.includes(id) ? "is-selected" : ""}`} key={id}>
              <input type="checkbox" checked={selectedIds.includes(id)} onChange={() => onToggle(id)} />
              <span className="assign-tourist-option__text">
                <strong>{getLabel(tourist)}</strong>
                <small>{groupName || "No travel group"}</small>
              </span>
            </label>
          );
        })}
        {filtered.length === 0 && <p className="group-empty">No tourists found.</p>}
      </div>
    </section>
  );
}

export default TouristMultiSelector;
