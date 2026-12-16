import { useState } from "react";
import Button from "../ui/Button";
import CreatePackageTab from "./Package/CreatePackageTab";
import DeletePackageTab from "./Package/DeletePackageTab";
import AssignPackageTab from "./Package/AssignPackageTab";

/**
 * Subvista unificada de paquetes: crear, eliminar y asignar a itinerarios.
 */
function PackageTab() {
  const [modo, setModo] = useState("create"); // "create" | "delete" | "assign"

  return (
    <section className="jefe-section">
      <div className="section-header">
        <h2>Packages</h2>
      </div>

      <div style={{ display: "flex", gap: "0.75rem", marginBottom: "1.25rem" }}>
        <Button
          type="button"
          texto="Create Package"
          disabled={modo === "create"}
          onClick={() => setModo("create")}
        />
        <Button
          type="button"
          texto="Delete Package"
          disabled={modo === "delete"}
          onClick={() => setModo("delete")}
        />
        <Button
          type="button"
          texto="Assign Package"
          disabled={modo === "assign"}
          onClick={() => setModo("assign")}
        />
      </div>

      {modo === "create" && <CreatePackageTab />}
      {modo === "delete" && <DeletePackageTab />}
      {modo === "assign" && <AssignPackageTab />}
    </section>
  );
}

export default PackageTab;