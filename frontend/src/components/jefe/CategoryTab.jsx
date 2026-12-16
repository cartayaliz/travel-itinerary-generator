import { useState } from "react";
import Button from "../ui/Button";
import CreateCategory from "./Category/CreateCategory";
import DeleteCategory from "./Category/DeleteCategory";
import AssignCategory from "./Category/AssignCategory";

/**
 * Subvista unificada de categorías: crear, eliminar y asignar a paquetes.
 */
function CategoryTab() {
  const [modo, setModo] = useState("create"); // "create" | "delete" | "assign"

  return (
    <section className="jefe-section">
      <div className="section-header">
        <h2>Categories</h2>
      </div>

      <div style={{ display: "flex", gap: "0.75rem", marginBottom: "1.25rem" }}>
        <Button
          type="button"
          texto="Create Category"
          disabled={modo === "create"}
          onClick={() => setModo("create")}
        />
        <Button
          type="button"
          texto="Delete Category"
          disabled={modo === "delete"}
          onClick={() => setModo("delete")}
        />
        <Button
          type="button"
          texto="Assign Category"
          disabled={modo === "assign"}
          onClick={() => setModo("assign")}
        />
      </div>

      {modo === "create" && <CreateCategory />}
      {modo === "delete" && <DeleteCategory />}
      {modo === "assign" && <AssignCategory />}
    </section>
  );
}

export default CategoryTab;