import { useState } from "react";
import Button from "../ui/Button";
import CreateUserTab from "./CreateUserTab";
import DeleteUserTab from "./DeleteUserTab";

/**
 * Subvista unificada de usuarios que alterna entre crear y eliminar.
 */
function UserTab() {
  const [modo, setModo] = useState("create"); // "create" | "delete"

  return (
    <section className="guide-section">
      <div className="section-header">
        <h2>Users</h2>
      </div>

      <div style={{ display: "flex", gap: "0.75rem", marginBottom: "1.25rem" }}>
        <Button
          type="button"
          texto="Create User"
          disabled={modo === "create"}
          onClick={() => setModo("create")}
        />
        <Button
          type="button"
          texto="Delete User"
          disabled={modo === "delete"}
          onClick={() => setModo("delete")}
        />
      </div>

      {modo === "create" && <CreateUserTab />}
      {modo === "delete" && <DeleteUserTab />}
    </section>
  );
}

export default UserTab;