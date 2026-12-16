import GroupCard from "./GroupCard";

function GroupsList({ groups, tourists, canEditMembers, busy, onRename, onDelete, onSaveMembers }) {
  if (!groups.length) return <p className="group-empty">No groups yet. Create your first travel group above.</p>;

  return (
    <div className="groups-list">
      {groups.map((group) => (
        <GroupCard
          key={group.grupoID ?? group.GrupoID}
          group={group}
          groups={groups}
          tourists={tourists}
          canEditMembers={canEditMembers}
          busy={busy}
          onRename={onRename}
          onDelete={onDelete}
          onSaveMembers={onSaveMembers}
        />
      ))}
    </div>
  );
}

export default GroupsList;
