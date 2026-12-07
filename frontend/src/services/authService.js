
import { apiFetch } from "./api";
import { hashearPasswordSHA256 } from "../utils/crypto";

const ROLE_CLAIM =
  "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";

/**
 * Decodifica el payload de un JWT.
 *
 * Permite consultar sus claims, pero no verifica su firma.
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
 * Extrae el rol del payload del JWT.
 */
function extraerRol(payload) {
  const claim = payload.role ?? payload[ROLE_CLAIM];
  const role = Array.isArray(claim) ? claim[0] : claim;

  return typeof role === "string" ? role.toLowerCase() : null;
}

/**
 * Obtiene el rol de un token JWT.
 *
 * @param {string} token Token recibido del backend.
 * @returns {string|null} Rol normalizado o null si no es válido.
 */
export function obtenerRolDesdeToken(token) {
  try {
    return extraerRol(decodificarToken(token));
  } catch {
    return null;
  }
}

/**
 * Construye los datos de sesión a partir de un JWT.
 *
 * Comprueba su formato, rol y fecha de expiración.
 * La verificación de autenticidad del token corresponde al backend.
 *
 * @param {string|null} token Token almacenado.
 * @returns {{token: string, role: string, expiresAt: number}|null}
 */
export function obtenerSesionDesdeToken(token) {
  if (!token) return null;

  try {
    const payload = decodificarToken(token);
    const role = extraerRol(payload);
    const expiresAt = Number(payload.exp) * 1000;

    if (
      !role
      || !Number.isFinite(expiresAt)
      || expiresAt <= Date.now()
    ) {
      return null;
    }

    return {
      token,
      role,
      expiresAt,
    };
  } catch {
    return null;
  }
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
