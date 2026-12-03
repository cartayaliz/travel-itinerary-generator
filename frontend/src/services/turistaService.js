const API_URL = "http://localhost:5064/api";

/**
 * Cabeceras con el token JWT guardado en el login (localStorage "token")
 * El backend saca el TuristaID del token, por eso nunca lo enviamos nosotros
 * @returns {Record<string, string>}
 */
function crearCabeceras() {
  const token = localStorage.getItem("token");
  return {
    "Content-Type": "application/json",
    ...(token ? { Authorization: `Bearer ${token}` } : {}),
  };
}

/**
 * Hace la petición y devuelve el JSON. Si falla, lanza un Error con el mensaje
 * del backend o uno genérico.
 * @param {string} ruta - p. ej. "/Visitas/mis-visitas"
 * @param {RequestInit} [opciones]
 */
async function peticion(ruta, opciones = {}) {
  const response = await fetch(`${API_URL}${ruta}`, {
    ...opciones,
    headers: crearCabeceras(),
  });

  if (response.status === 401 || response.status === 403) {
    throw new Error("Tu sesión ha expirado o no tienes permiso. Vuelve a iniciar sesión.");
  }

  const texto = await response.text();
  let data = null;
  if (texto) {
    try {
      data = JSON.parse(texto);
    } catch {
      data = texto;
    }
  }

  if (!response.ok) {
    const mensaje =
      (data && typeof data === "object" && data.mensaje) ||
      (typeof data === "string" && data) ||
      `Error ${response.status}`;
    throw new Error(mensaje);
  }

  return data;
}

/**
 * Estado de visita: el backend envía el enum como número (Completada = 1)
 * salvo que se configure como texto aceptamos las dos formas.
 * @param {{ estado: number | string }} visita
 */
export function esVisitaCompletada(visita) {
  return visita.estado === 1 || String(visita.estado).toLowerCase() === "completada";
}

/**
 * y aqui itinerarios asignados al turista autenticado (sin paradas por ahora pq me queda implemetar)
 * @returns {Promise<Array<{ itinerarioID: number, nombre: string, fechaCreacion: string, guiaID: number }>>}
 */
export async function obtenerMisItinerarios() {
  return (await peticion("/Itinerarios/mis-itinerarios")) ?? [];
}

/**
 * las visitas del turista autenticado
 * @returns {Promise<Array<{ visitaID: number, fecha: string, estado: number | string, itinerarioID: number, paradaID: number }>>}
 */
export async function obtenerMisVisitas() {
  return (await peticion("/Visitas/mis-visitas")) ?? [];
}

/**
 * las valoraciones del turista autenticado
 * @returns {Promise<Array<{ valoracionID: number, comentario: string, fecha: string, puntuacion: number, itinerarioID: number | null, visitaID: number | null }>>}
 */
export async function obtenerMisValoraciones() {
  return (await peticion("/Valoraciones/mis-valoraciones")) ?? [];
}

/**
 * Crea o actualiza la valoración de una visita
 * @param {{ visitaID: number, puntuacion: number, comentario: string }} datos
 */
export async function valorarVisita({ visitaID, puntuacion, comentario }) {
  return peticion("/Valoraciones/valorar", {
    method: "POST",
    body: JSON.stringify({ visitaID, itinerarioID: null, puntuacion, comentario }),
  });
}

/**
 * Solicitudes de modificación del turista autenticado
 * @returns {Promise<Array<{ modificacionID: number, fechaSolicitud: string, fechaRespuesta: string | null, estado: number | string, resultado: string | null, itinerarioID: number, guiaID: number | null }>>}
 */
export async function obtenerMisSolicitudes() {
  return (await peticion("/Modificaciones/mis-solicitudes")) ?? [];
}

/**
 * Envía una solicitud de modificación de un itinerario

 * @param {{ itinerarioID: number, motivo: string }} datos
 */
export async function solicitarModificacion({ itinerarioID, motivo }) {
  return peticion("/Modificaciones/solicitar", {
    method: "POST",
    body: JSON.stringify({ itinerarioID, motivo, guiaID: null }),
  });
}
