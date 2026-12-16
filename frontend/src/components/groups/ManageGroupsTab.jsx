import Alerts from "../ui/Alerts";
import "../../styles/groups.css";
import CreateGroupForm from "./CreateGroupForm";
import GroupsList from "./GroupsList";
import { useManageGroups } from "../../hooks/groups/useManageGroups";

/** Ensambla las operaciones de gestión de grupos para guías y jefes. */
function ManageGroupsTab() {
  const {
    groups, tourists, loading, groupsError, touristsError, canEditMembers,
    error, success, busy, createGroup, renameGroup, deleteGroup, saveMembers,
  } = useManageGroups();

  return (
    <section className="jefe-section groups-page">
      <header className="section-header">
        <div>
          <h2>Manage travel groups</h2>
          <p>Create groups and keep their membership up to date.</p>
        </div>
      </header>

      <Alerts mensaje={error || groupsError || touristsError} />
      <Alerts mensaje={success} tipo="exito" />

      <CreateGroupForm busy={busy} onCreate={createGroup} />

      {loading ? (
        <p className="group-empty">Loading groups and tourists...</p>
      ) : (
        <>
          {touristsError && (
            <p className="group-warning">
              Membership editing and group deletion are disabled until the tourist list can be loaded.
            </p>
          )}
          {groupsError ? (
            <p className="group-warning">The group list is unavailable, so existing groups cannot be edited safely.</p>
          ) : (
            <GroupsList
              groups={groups}
              tourists={tourists}
              canEditMembers={canEditMembers}
              busy={busy}
              onRename={renameGroup}
              onDelete={deleteGroup}
              onSaveMembers={saveMembers}
            />
          )}
        </>
      )}
    </section>
  );
}

export default ManageGroupsTab;
