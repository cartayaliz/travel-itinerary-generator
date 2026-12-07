
import { apiFetch } from "./api";
import { hashearPasswordSHA256 } from "../utils/crypto";

const ROLE_CLAIM =
  "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";

/**
 * Decodifica el payload de un JWT.
 * Esto permite consultar sus claims, pero no verifica su firma.
 */
function decodificarToken(token) {
  const segmento = token?.split(".")[1];

  if (!segmento) {
    throw new Error("Invalid token.");
  }

  const base64 = segmento
    .replace(/-/g, "+")
    .replace(/_/g, "/")
    .padEnd(Math.ceil(segmento.length / 4) * 4, "=");

  const binary = atob(base64);
  const bytes = Uint8Array.from(
    binary,
    (character) => character.charCodeAt(0)
  );

  return JSON.parse(new TextDecoder().decode(bytes));
}

/**
 * Obtiene el rol del usuario a partir de su token JWT.
 *
 * @param {string} token Token recibido del backend.
 * @returns {string|null} Rol normalizado o null si no es válido.
 */
export function obtenerRolDesdeToken(token) {
  try {
    const payload = decodificarToken(token);
    const claim = payload.role ?? payload[ROLE_CLAIM];
    const role = Array.isArray(claim) ? claim[0] : claim;

    return typeof role === "string" ? role.toLowerCase() : null;
  } catch {
    return null;
  }
}

/**
 * Recupera la sesión almacenada y comprueba su expiración.
 *
 * La validación definitiva del token corresponde al backend.
 *
 * @returns {{token: string, role: string}|null} Sesión vigente.
 */
export function obtenerSesionActual() {
  const token = localStorage.getItem("token");

  if (!token) return null;

  try {
    const payload = decodificarToken(token);
    const role = obtenerRolDesdeToken(token);
    const exp = Number(payload.exp);

    if (!role || !Number.isFinite(exp) || exp <= Date.now() / 1000) {
      cerrarSesion();
      return null;
    }

    return { token, role };
  } catch {
    cerrarSesion();
    return null;
  }
}

/**
 * Elimina todos los datos locales de la sesión.
 */
export function cerrarSesion() {
  ["token", "usuarioID", "nombre", "userName"].forEach((key) => {
    localStorage.removeItem(key);
  });
}

/**
 * Autentica un usuario en el backend.
 */
export async function loginUsuario(userName, password) {
  const passwordCifrada = await hashearPasswordSHA256(password);

  return apiFetch("/auth/login", {
    method: "POST",
    auth: false,
    body: {
      UserName: userName,
      Password: passwordCifrada,
    },
  });
}

/**
 * Registra un nuevo turista en el sistema.
 */
export async function registrarTurista({
  userName,
  nombre,
  edad,
  password,
}) {
  const passwordCifrada = await hashearPasswordSHA256(password);

  return apiFetch("/turistas", {
    method: "POST",
    auth: false,
    body: {
      UserName: userName,
      Nombre: nombre,
      Edad: Number(edad),
      Password: passwordCifrada,
    },
  });
}
