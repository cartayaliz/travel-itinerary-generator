import { apiFetch } from "./api";

/**
 * Obtiene todos los jefes de operaciones registrados.
 */
export const obtenerJefes = () => apiFetch("/Jefes");
