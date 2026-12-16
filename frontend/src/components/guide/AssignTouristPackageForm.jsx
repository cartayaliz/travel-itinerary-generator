import { useState } from "react";
import Input from "../ui/Input";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import { useGuideAuthorizedPackages } from "../../hooks/guide/useGuideAuthorizedPackages";

function AssignTouristPackageForm({ onAssigned }) {
  const [touristId, setTouristId] = useState("");
  const [packageIdsInput, setPackageIdsInput] = useState("");
  const [validationError, setValidationError] = useState("");
  type
  const {
    saving,
    error,
    success,
    assignPackagesToTourist,
    clearMessages,
  } = useGuideAuthorizedPackages();

  function parsePackageNames(rawValue) {
    const tokens = rawValue
      .split(",")
      .map((item) => item.trim())
      .filter(Boolean);

    if (tokens.length === 0) {
      return { valid: false, names: [], message: "Ingresa al menos un nombre de paquete." };
    }

    const names = [];
    for (const token of tokens) {
      if (!names.includes(token)) {
        names.push(token);
      }
    }

    return { valid: true, names, message: "" };
  }

  async function handleSubmit(event) {
    event.preventDefault();
    if (saving) return;

    setValidationError("");
    clearMessages();

    const touristUserName = touristId.trim();
    if (!touristUserName) {
      setValidationError("Ingresa el username del turista.");
      return;
    }

    const parsedPackages = parsePackageNames(packageIdsInput);
    if (!parsedPackages.valid) {
      setValidationError(parsedPackages.message);
      return;
    }

    const payload = parsedPackages.names.map((nombre) => ({
      Nombre: nombre,
    }));

    const ok = await assignPackagesToTourist(touristUserName, payload);

    if (ok) {
      setPackageIdsInput("");
      if (typeof onAssigned === "function") {
        onAssigned({ touristUserName, packageNames: parsedPackages.names });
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
         label="Tourist username"
          placeholder="ana"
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