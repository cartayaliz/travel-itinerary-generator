
import { useState } from "react";

function Input({
  label,
  type = "text",
  placeholder,
  value,
  onChange,
  required = false,
  minLength,
  step,
}) {
  const [mostrarPassword, setMostrarPassword] = useState(false);

  const tipoInput = (
    type === "password" && mostrarPassword ? "text" : type
  );

  return (
    <div className="form-group">
      <label>{label}</label>

      <div style={{ position: "relative" }}>
        <input
          type={tipoInput}
          placeholder={placeholder}
          value={value}
          onChange={onChange}
          required={required}
          minLength={minLength}
          step={step}
          style={{ width: "100%", paddingRight: "40px" }}
        />

        {type === "password" && (
          <button
            type="button"
            onClick={() => setMostrarPassword(!mostrarPassword)}
            style={{
              position: "absolute",
              right: "10px",
              top: "50%",
              transform: "translateY(-50%)",
              background: "none",
              border: "none",
              cursor: "pointer",
              fontSize: "1.2rem",
            }}
          >
            👁️
          </button>
        )}
      </div>
    </div>
  );
}

export default Input;
