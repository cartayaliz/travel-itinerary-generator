import { useState } from "react";
import Input from "../ui/Input";
import Button from "../ui/Button";
import ConfirmModal from "../ui/ConfirmModal";
import GroupMembersEditor from "./GroupMembersEditor";

const idOf = (group) => group.grupoID ?? group.GrupoID;
const nameOf = (group) => group.nombre ?? group.Nombre ?? `Group #${idOf(group)}`;

function GroupCard({
  group, groups, tourists, canEditMembers, busy,
  onRename, onDelete, onSaveMembers,
}) {
  const id = idOf(group);
  const members = tourists.filter((tourist) =>
    String(tourist.grupoID ?? tourist.GrupoID ?? "") === String(id)
  );
  const [editing, setEditing] = useState(false);
  const [editingName, setEditingName] = useState(nameOf(group));
  const [showMembers, setShowMembers] = useState(false);
  const [confirmDelete, setConfirmDelete] = useState(false);

  async function rename() {
    if (!editingName.trim()) return;
    if (await onRename(id, editingName.trim())) setEditing(false);
  }

  return (
    <article className="group-card">
      <div className="group-card__header">
        <div className="group-card__identity">
          {editing ? (
            <Input label="Group name" value={editingName} onChange={(event) => setEditingName(event.target.value)} />
          ) : (
            <>
              <h3>{nameOf(group)}</h3>
              <span>{members.length} {members.length === 1 ? "member" : "members"}</span>
            </>
          )}
        </div>
        <div className="group-card__actions">
          {editing ? (
            <>
              <Button texto="Save" onClick={rename} disabled={busy || !editingName.trim()} />
              <Button texto="Cancel" className="btn-secondary" onClick={() => { setEditingName(nameOf(group)); setEditing(false); }} disabled={busy} />
            </>
          ) : (
            <>
              <Button texto="Rename" className="btn-secondary" onClick={() => setEditing(true)} disabled={busy} />
              <Button texto={showMembers ? "Close members" : "Members"} className="btn-secondary" onClick={() => setShowMembers((value) => !value)} disabled={busy || !canEditMembers} />
              <Button texto="Delete" className="btn-delete" onClick={() => setConfirmDelete(true)} disabled={busy || !canEditMembers} />
            </>
          )}
        </div>
      </div>

      {showMembers && canEditMembers && (
        <GroupMembersEditor
          group={group}
          groups={groups}
          tourists={tourists}
          busy={busy}
          onSave={onSaveMembers}
          onCancel={() => setShowMembers(false)}
        />
      )}

      {confirmDelete && (
        <ConfirmModal
          title="Delete travel group"
          message={`Delete "${nameOf(group)}"? Its ${members.length} member(s) will become ungrouped. This cannot be undone.`}
          confirmText="Delete group"
          isDestructive
          onConfirm={async () => { await onDelete(id); setConfirmDelete(false); }}
          onCancel={() => setConfirmDelete(false)}
        />
      )}
    </article>
  );
}

export default GroupCard;
