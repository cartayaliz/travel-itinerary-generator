
import { useState } from "react";
import { useNavigate } from "react-router-dom";

import Button from "../../components/ui/Button";
import Input from "../../components/ui/Input";
import Layout from "../../components/layout/Layout";
import Alerts from "../../components/ui/Alerts";

import {
  loginUsuario,
  obtenerSesionDesdeToken,
} from "../../services/authService";

import { guardarSesion } from "../../services/sessionService";

import "../../styles/auth.css";

const ROUTES_BY_ROLE = {
  guiaturistico: "/guia/dashboard",
  turista: "/turista/dashboard",
  jefeoperaciones: "/jefe/dashboard",
  admin: "/admin/dashboard",
};

/**
 * Permite iniciar sesión y redirige al usuario según su rol.
 */
function Login() {
  const [mensajeError, setMensajeError] = useState("");
  const [usuario, setUsuario] = useState("");
  const [password, setPassword] = useState("");
  const [cargando, setCargando] = useState(false);

  const navigate = useNavigate();

  /**
   * Autentica al usuario y establece su sesión.
   */
  async function handleSubmit(event) {
    event.preventDefault();
    setMensajeError("");

    if (!usuario || !password) {
      setMensajeError("Por favor, llena todos los campos");
      return;
    }

    setCargando(true);

    try {
      const data = await loginUsuario(usuario, password);
      const session = obtenerSesionDesdeToken(data.token);
      const destination = session
        ? ROUTES_BY_ROLE[session.role]
        : null;

      if (!destination) {
        setMensajeError(
          "No se pudo determinar un rol válido para el usuario."
        );
        return;
      }

      guardarSesion(data);
      navigate(destination, { replace: true });
    } catch (error) {
      console.error("Error de autenticación:", error);
      setMensajeError(
        error.message || "No se pudo conectar con el servidor."
      );
    } finally {
      setCargando(false);
    }
  }

  return (
    <Layout>
      <div className="login-container">
        <form className="login-form" onSubmit={handleSubmit}>
          <h2>Iniciar sesión</h2>

          <Alerts mensaje={mensajeError} />

          <Input
            label="Usuario"
            placeholder="Escribe tu usuario"
            value={usuario}
            onChange={(event) => {
              setUsuario(event.target.value);
              setMensajeError("");
            }}
          />

          <Input
            label="Contraseña"
            type="password"
            placeholder="Ingresa tu contraseña"
            value={password}
            onChange={(event) => {
              setPassword(event.target.value);
              setMensajeError("");
            }}
          />

          <Button
            type="submit"
            texto={cargando ? "Entrando..." : "Entrar"}
            disabled={cargando}
          />
        </form>
      </div>
    </Layout>
  );
}

export default Login;
