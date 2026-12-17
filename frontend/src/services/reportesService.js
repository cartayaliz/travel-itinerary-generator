// src/services/reporteService.js
import { apiFetch } from "./api";

/**
 * Obtiene el reporte comparativo de modificaciones vs. promedio del grupo.
 * @returns {Promise<Array<{
 *   turistaID: number,
 *   turistaNombre: string,
 *   paqueteNombre: string,
 *   promedioTuristaModificado: number,
 *   promedioGrupo: number
 * }>>}
 */
export const obtenerComparacionModificaciones = () =>
  apiFetch("/reportes/comparacion-modificaciones");

/**
 * Obtiene las actividades con mayor tasa de abandono.
 * @returns {Promise<Array<{
 *   nombreActividad: string,
 *   nombreGuia: string,
 *   nombrePaquete: string,
 *   tasaAbandono: number,
 *   totalVisitas: number,
 *   visitasAbandonadas: number
 * }>>}
 */
export const obtenerAbandonoActividades = () =>
  apiFetch("/reportes/actividades-mayor-abandono");

/**
 * Obtiene la correlación entre nivel de esfuerzo y valoración promedio por paquete.
 * @returns {Promise<Array<{
 *   nombrePaquete: string,
 *   nivelEsfuerzo: string,
 *   promedioValoracion: number,
 *   totalValoraciones: number
 * }>>}
 */
export const obtenerCorrelacionEsfuerzoValoracion = () =>
  apiFetch("/reportes/correlacion-esfuerzo-valoracion");

/**
 * Obtiene el reporte comparativo entre paquetes turísticos con distribuciones
 * de categorías y niveles de esfuerzo.
 * @returns {Promise<Array<{
 *   nombrePaquete: string,
 *   totalItinerarios: number,
 *   totalParadas: number,
 *   distribucionCategorias: Record<string, number>,
 *   distribucionEsfuerzo: Record<string, number>
 * }>>}
 */
export const obtenerComparacionPaquetes = () =>
  apiFetch("/reportes/comparacion-paquetes");

/**
 * Obtiene el reporte de satisfacción y esfuerzo físico por actividad.
 * @returns {Promise<Array<{
 *   nombreActividad: string,
 *   nivelEsfuerzo: string,
 *   promedioValoracion: number,
 *   totalValoraciones: number
 * }>>}
 */
export const obtenerSatisfaccionEsfuerzo = () =>
  apiFetch("/reportes/satisfaccion-esfuerzo");

/**
 * Obtiene los itinerarios validados por el nombre de usuario
 * único del jefe de operaciones.
 * @param {string} userName
 * @returns {Promise<Array<{
 *   itinerarioID: number,
 *   nombreItinerario: string,
 *   fechaCreacion: string,
 *   fechaValidacion: string,
 *   observaciones: string,
 *   estadoValidacion: string
 * }>>}
 * @throws {Error} Si userName es vacío o nulo.
 */
export const obtenerItinerariosValidadosPorJefe = (userName) => {
  if (typeof userName !== "string" || !userName.trim()) {
    throw new Error("El nombre de usuario del jefe de operaciones es obligatorio.");
  }

  return apiFetch(
    `/reportes/jefe/itinerarios-validados?userName=${encodeURIComponent(userName.trim())}`
  );
};

/**
 * Obtiene el reporte de actividades más usadas.
 * @returns {Promise<Array<{
 *   nombreActividad: string,
 *   categoria: string,
 *   nivelEsfuerzo: string,
 *   cantidadUsos: number
 * }>>}
 */
export const obtenerActividadesMasUsadas = () =>
  apiFetch("/reportes/actividades-mas-usadas");

/**
 * Obtiene los itinerarios automáticos generados para un paquete específico.
 * @param {number} paqueteId
 * @returns {Promise<Array<{
 *   itinerarioID: number,
 *   nombreItinerario: string,
 *   fechaCreacion: string,
 *   nombreCreador: string,
 *   cantidadActividades: number | null,
 *   proporcionVisitas: number | null,
 *   proporcionExcursiones: number | null,
 *   proporcionTalleres: number | null,
 *   coberturaCategorias: number | null
 * }>>}
 * @throws {Error} Si `paqueteId` es vacío o nulo.
 */
export const obtenerItinerariosAutomaticosPorPaquete = (paqueteId) => {
  if (paqueteId === undefined || paqueteId === null || paqueteId === "") {
    throw new Error("El identificador del paquete es obligatorio.");
  }
  return apiFetch(`/reportes/paquete/${encodeURIComponent(paqueteId)}/itinerarios-automaticos`);
};

// Obtener todos los paquetes turísticos para el selector del RF-01
export const obtenerPaquetes = () => {
  return apiFetch("/Paquetes");
};
