import { apiFetch } from "./api";
import { hashearPasswordSHA256 } from "../utils/crypto";

/**
 * Obtiene todos los usuarios registrados.
 */
export async function obtenerUsuarios() {
  return apiFetch("/Usuarios");
}

/**
 * Crea un Jefe de Operaciones.
 */
export async function crearJefe({ nombre, userName, password }) {
  const passwordHash = await hashearPasswordSHA256(password);
  return apiFetch("/Jefes", {
    method: "POST",
    body: {
      Nombre: nombre.trim(),
      UserName: userName.trim(),
      Password: passwordHash,
    },
  });
}

/**
 * Crea un Guía Turístico.
 */
export async function crearGuia({ nombre, userName, password, especialidad }) {
  const passwordHash = await hashearPasswordSHA256(password);
  return apiFetch("/Guias", {
    method: "POST",
    body: {
      Nombre: nombre.trim(),
      UserName: userName.trim(),
      Password: passwordHash,
      Especialidad: especialidad.trim(),
    },
  });
}

/**
 * Elimina un usuario por su identificador.
 *
 * @param {number|string} id - Identificador del usuario.
 */
export async function eliminarUsuario(id) {
  return apiFetch(`/Usuarios/${id}`, {
    method: "DELETE",
  });
}