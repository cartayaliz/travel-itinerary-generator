import { useEffect, useState } from "react";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import { useGuideAuthorizedPackages } from "../../hooks/guide/useGuideAuthorizedPackages";
import { obtenerTuristas } from "../../services/turistaService";
import { obtenerTodosLosPaquetes } from "../../services/paqueteService";

/**
 * Permite asignar paquetes turísticos a un turista.
 *
 * El turista se elige de un listado (nombre o username) y los paquetes de
 * una lista marcable: la UI nunca pide ni muestra IDs.
 */
function AssignTouristPackageForm({ onAssigned }) {
  const [tourists, setTourists] = useState([]);
  const [packages, setPackages] = useState([]);
  const [touristUserName, setTouristUserName] = useState("");
  const [selectedPackageIds, setSelectedPackageIds] = useState([]);
  const [loadError, setLoadError] = useState("");
  const [validationError, setValidationError] = useState("");

  const {
    saving,
    error,
    success,
    assignPackagesToTourist,
    clearMessages,
  } = useGuideAuthorizedPackages();

  useEffect(() => {
    let cancelado = false;

    async function cargar() {
      const [resTuristas, resPaquetes] = await Promise.allSettled([
        obtenerTuristas(),
        obtenerTodosLosPaquetes(),
      ]);

      if (cancelado) return;

      if (resTuristas.status === "fulfilled") {
        setTourists(resTuristas.value);
      } else {
        setLoadError(
          resTuristas.reason?.message ||
            "No se pudo cargar la lista de turistas."
        );
      }

      if (resPaquetes.status === "fulfilled") {
        setPackages(resPaquetes.value);
      } else {
        setLoadError(
          resPaquetes.reason?.message ||
            "No se pudo cargar la lista de paquetes."
        );
      }
    }

    cargar();
    return () => {
      cancelado = true;
    };
  }, []);

  function etiquetaTurista(turista) {
    const id = turista.usuarioID ?? turista.UsuarioID;
    const nombre = turista.nombre ?? turista.Nombre ?? `Tourist #${id}`;
    const userName = turista.userName ?? turista.UserName;
    return userName ? `${nombre} (${userName})` : nombre;
  }

  function togglePackage(id) {
    setValidationError("");
    setSelectedPackageIds((prev) =>
      prev.includes(id)
        ? prev.filter((item) => item !== id)
        : [...prev, id]
    );
  }

  async function handleSubmit(event) {
    event.preventDefault();
    if (saving) return;

    setValidationError("");
    clearMessages();

    if (!touristUserName || touristUserName.trim() === "") {
      setValidationError("Selecciona un turista.");
      return;
    }

    if (selectedPackageIds.length === 0) {
      setValidationError("Selecciona al menos un paquete.");
      return;
    }

    const payload = selectedPackageIds.map((paqueteID) => ({
      PaqueteID: paqueteID,
    }));

    const ok = await assignPackagesToTourist(touristUserName.trim(), payload);

    if (ok) {
      setTouristUserName("");
      setSelectedPackageIds([]);
      if (typeof onAssigned === "function") {
        onAssigned({
          touristUserName: touristUserName.trim(),
          packageIds: selectedPackageIds,
        });
      }
    }
  }

  return (
    <div className="form-container">
      <h3>Assign Packages to Tourist</h3>

      <Alerts mensaje={loadError || validationError || error} />
      {success && <Alerts mensaje={success} tipo="exito" />}

      <form onSubmit={handleSubmit}>
        <div className="form-group" style={{ marginBottom: "0.75rem" }}>
          <label htmlFor="assign-package-tourist">Tourist</label>
          <select
            id="assign-package-tourist"
            value={touristUserName}
            onChange={(event) => {
              setTouristUserName(event.target.value);
              setValidationError("");
            }}
            required
          >
            <option value="">Select a tourist</option>
            {tourists.map((turista) => {
              const userName = turista.userName ?? turista.UserName;
              if (!userName) return null;
              return (
                <option key={`pkg-tourist-${userName}`} value={userName}>
                  {etiquetaTurista(turista)}
                </option>
              );
            })}
          </select>
        </div>

        <div className="form-group" style={{ marginBottom: "0.75rem" }}>
          <label>Packages</label>
          <div
            style={{
              maxHeight: "180px",
              overflowY: "auto",
              overflowX: "hidden",
              border: "1px solid #ccc",
              borderRadius: "6px",
              padding: "0.5rem",
            }}
          >
            {packages.length === 0 && (
              <p style={{ margin: 0, opacity: 0.7 }}>
                {loadError ? "—" : "No packages found."}
              </p>
            )}
            {packages.map((paquete) => {
              const id = paquete.paqueteID ?? paquete.PaqueteID;
              const nombre = paquete.nombre ?? paquete.Nombre ?? `Package #${id}`;
              const destino = paquete.destino ?? paquete.Destino;
              return (
                <label
                  key={`package-${id}`}
                  style={{
                    display: "flex",
                    alignItems: "center",
                    gap: "0.5rem",
                    padding: "0.35rem 0.25rem",
                    cursor: "pointer",
                    fontWeight: "normal",
                  }}
                >
                  <input
                    type="checkbox"
                    checked={selectedPackageIds.includes(id)}
                    onChange={() => togglePackage(id)}
                    style={{
                      width: "16px",
                      height: "16px",
                      minWidth: "16px",
                      margin: 0,
                      padding: 0,
                      cursor: "pointer",
                    }}
                  />
                  <span>
                    {nombre}
                    {destino ? ` — ${destino}` : ""}
                  </span>
                </label>
              );
            })}
          </div>
          <small>{selectedPackageIds.length} seleccionado(s)</small>
        </div>

        <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
          <Button
            texto={saving ? "Assigning..." : "Assign Packages"}
            type="submit"
            disabled={saving}
          />
        </div>
      </form>
    </div>
  );
}

export default AssignTouristPackageForm;