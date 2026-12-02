// src/services/validacionesService.js
import { apiFetch } from "./api";

// Coincide con Turist.Domain.Enums.EstadoValidacion
export const ESTADO_VALIDACION = {
  Aprobado: 1,
  Rechazado: 2,
  RequiereAjustes: 3,
};

function normalizarEstado(estado) {
  if (estado === 1 || estado === "Aprobado" || estado === "Approved") {
    return "Aprobado";
  }
  if (estado === 2 || estado === "Rechazado" || estado === "Rejected") {
    return "Rechazado";
  }
  if (estado === 3 || estado === "RequiereAjustes") {
    return "RequiereAjustes";
  }
  return "EnRevision";
}

/**
 * Obtiene los itinerarios combinados con su última validación y nombre del guía.
 */
export async function obtenerItinerariosParaValidar() {
  const [itinerarios, validaciones, usuarios] = await Promise.all([
    apiFetch("/Itinerarios"),
    apiFetch("/Validaciones").catch(() => []),
    apiFetch("/Usuarios").catch(() => []),
  ]);

  const nombresPorUsuario = new Map();
  for (const u of usuarios || []) {
    const id = u.usuarioID ?? u.UsuarioID;
    const nombre = u.nombre ?? u.Nombre;
    if (id != null && nombre) {
      nombresPorUsuario.set(Number(id), nombre);
    }
  }

  // Agrupar validaciones por ItinerarioID y tomar la más reciente
  const ultimaValidacionPorItinerario = new Map();
  for (const v of validaciones || []) {
    const itId = Number(v.itinerarioID ?? v.ItinerarioID);
    const fechaNueva = new Date(v.fechaValidacion ?? v.FechaValidacion ?? 0).getTime();
    const actual = ultimaValidacionPorItinerario.get(itId);
    const fechaActual = actual
      ? new Date(actual.fechaValidacion ?? actual.FechaValidacion ?? 0).getTime()
      : -1;

    if (!actual || fechaNueva >= fechaActual) {
      ultimaValidacionPorItinerario.set(itId, v);
    }
  }

  return (itinerarios || []).map((it) => {
    const itinerarioID = Number(it.itinerarioID ?? it.ItinerarioID);
    const guiaID = Number(it.guiaID ?? it.GuiaID);
    const ultimaVal = ultimaValidacionPorItinerario.get(itinerarioID);
    const estadoRaw = ultimaVal ? (ultimaVal.estado ?? ultimaVal.Estado) : null;
    const estado = ultimaVal ? normalizarEstado(estadoRaw) : "EnRevision";

    return {
      id: itinerarioID,
      name: it.nombre ?? it.Nombre ?? `Itinerario #${itinerarioID}`,
      guide: nombresPorUsuario.get(guiaID) || `Guía #${guiaID}`,
      guiaID,
      status: estado,
      observaciones: ultimaVal ? (ultimaVal.observaciones ?? ultimaVal.Observaciones ?? "") : "",
      fechaCreacion: it.fechaCreacion ?? it.FechaCreacion,
    };
  });
}

/**
 * Registra la validación de un itinerario por parte del Jefe de Operaciones.
 * @param {number} jefeId
 * @param {{ itinerarioId: number, estado: number, observaciones?: string }} payload
 */
export async function validarItinerarioComoJefe(jefeId, { itinerarioId, estado, observaciones = "" }) {
  if (!jefeId) {
    throw new Error("No se encontró el ID del Jefe de Operaciones en la sesión.");
  }

  return await apiFetch(`/Validaciones/jefes/${jefeId}/validar`, {
    method: "POST",
    body: {
      Estado: estado,
      FechaValidacion: new Date().toISOString(),
      Observaciones: observaciones.trim() || "Validado desde el panel de Jefe de Operaciones.",
      ItinerarioID: Number(itinerarioId),
    },
  });
}