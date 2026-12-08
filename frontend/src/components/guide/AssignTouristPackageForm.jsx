import { useState } from "react";
import Input from "../ui/Input";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import { useGuideAuthorizedPackages } from "../../hooks/guide/useGuideAuthorizedPackages";

function AssignTouristPackageForm({ onAssigned }) {
  const [touristId, setTouristId] = useState("");
  const [packageIdsInput, setPackageIdsInput] = useState("");
  const [validationError, setValidationError] = useState("");

  const {
    saving,
    error,
    success,
    assignPackagesToTourist,
    clearMessages,
  } = useGuideAuthorizedPackages();

  function parsePackageIds(rawValue) {
    const tokens = rawValue
      .split(",")
      .map((item) => item.trim())
      .filter(Boolean);

    if (tokens.length === 0) {
      return { valid: false, ids: [], message: "Ingresa al menos un ID de paquete." };
    }

    const ids = [];
    for (const token of tokens) {
      const parsed = Number(token);
      if (!Number.isInteger(parsed) || parsed <= 0) {
        return {
          valid: false,
          ids: [],
          message: `El ID de paquete "${token}" no es válido.`,
        };
      }
      if (!ids.includes(parsed)) {
        ids.push(parsed);
      }
    }

    return { valid: true, ids, message: "" };
  }

  async function handleSubmit(event) {
    event.preventDefault();
    if (saving) return;

    setValidationError("");
    clearMessages();

    const parsedTouristId = Number(touristId);
    if (!Number.isInteger(parsedTouristId) || parsedTouristId <= 0) {
      setValidationError("Ingresa un ID de turista válido.");
      return;
    }

    const parsedPackages = parsePackageIds(packageIdsInput);
    if (!parsedPackages.valid) {
      setValidationError(parsedPackages.message);
      return;
    }

    const payload = parsedPackages.ids.map((paqueteID) => ({
      PaqueteID: paqueteID,
    }));

    const ok = await assignPackagesToTourist(parsedTouristId, payload);

    if (ok) {
      setPackageIdsInput("");
      if (typeof onAssigned === "function") {
        onAssigned({ touristId: parsedTouristId, packageIds: parsedPackages.ids });
      }
    }
  }

  return (
    <div className="form-container">
      <h3>Assign Packages to Tourist</h3>

      <Alerts mensaje={validationError || error} />
      {success && <Alerts mensaje={success} tipo="exito" />}

      <form onSubmit={handleSubmit}>
        <Input
          label="Tourist ID"
          type="number"
          placeholder="15"
          value={touristId}
          onChange={(event) => {
            setTouristId(event.target.value);
            setValidationError("");
          }}
          required
        />

        <Input
          label="Package IDs (comma-separated)"
          placeholder="1, 2"
          value={packageIdsInput}
          onChange={(event) => {
            setPackageIdsInput(event.target.value);
            setValidationError("");
          }}
          required
        />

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