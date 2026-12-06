
import { apiFetch } from "./api";
import { hashearPasswordSHA256 } from "../utils/crypto";

/**
 * Obtiene el rol del usuario a partir de las propiedades del token JWT.
 *
 * @param {string} token - Token JWT recibido durante el inicio de sesión.
 * @returns {string|null} Rol normalizado en minúsculas, o null si no se encuentra.
 */
export function obtenerRolDesdeToken(token) {
  try {
    const payloadBase64 = token.split(".")[1];
    const payloadJson = JSON.parse(atob(payloadBase64));

    const rol =
      payloadJson.role ||
      payloadJson[
      "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
      ];

    return rol ? rol.toLowerCase() : null;
  } catch (error) {
    console.error("No se pudo decodificar el token:", error);
    return null;
  }
}

/**
 * Autentica un usuario en el backend utilizando su contraseña cifrada.
 *
 * @param {string} userName - Nombre de usuario.
 * @param {string} password - Contraseña sin cifrar.
 * @returns {Promise<Object>} Datos de autenticación, incluyendo el token JWT.
 * @throws {Error} Si las credenciales son incorrectas o falla la petición.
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
 *
 * @param {Object} datos - Información necesaria para registrar al turista.
 * @param {string} datos.userName - Nombre de usuario.
 * @param {string} datos.nombre - Nombre completo del turista.
 * @param {number|string} datos.edad - Edad del turista.
 * @param {string} datos.password - Contraseña sin cifrar.
 * @returns {Promise<Object>} Respuesta del backend tras el registro.
 * @throws {Error} Si falla el cifrado o la petición de registro.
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
