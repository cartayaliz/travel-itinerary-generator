import Input from "../ui/Input";

const NEW_GROUP = "__new__";

/** Opción independiente para cambiar la pertenencia a un grupo al asignar turistas. */
function TravelGroupAssignment({ groups, enabled, onEnabledChange, value, onChange, newName, onNewNameChange, movingCount }) {
  const options = [
    { value: "", label: "Choose a group" },
    ...groups.map((group) => ({
      value: String(group.grupoID ?? group.GrupoID),
      label: group.nombre ?? group.Nombre ?? "Unnamed group",
    })),
    { value: NEW_GROUP, label: "+ Create a new group" },
  ];

  return (
    <section className="travel-group-assignment">
      <label className="travel-group-assignment__toggle">
        <input type="checkbox" checked={enabled} onChange={(event) => onEnabledChange(event.target.checked)} />
        <span><strong>Also update their travel group</strong><small>Off by default. Itineraries and travel groups are managed separately.</small></span>
      </label>
      {enabled && (
        <div className="travel-group-assignment__details">
          <label htmlFor="assignment-destination-group">Destination group</label>
          <select id="assignment-destination-group" value={value} onChange={(event) => onChange(event.target.value)}>
            {options.map((option) => <option key={option.value} value={option.value}>{option.label}</option>)}
          </select>
          {value === NEW_GROUP && (
            <Input label="New group name" placeholder="Familia García" value={newName} onChange={(event) => onNewNameChange(event.target.value)} />
          )}
          {value && value !== NEW_GROUP && movingCount > 0 && (
            <p className="group-warning">{movingCount} selected tourist(s) will be moved to this group. Their current group will change.</p>
          )}
          {value === NEW_GROUP && (
            <p className="group-warning">The selected tourists will be moved to the new group. Existing groups will remain unchanged.</p>
          )}
        </div>
      )}
    </section>
  );
}

export { NEW_GROUP };
export default TravelGroupAssignment;
