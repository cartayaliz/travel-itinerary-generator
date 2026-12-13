// src/services/validacionesService.js
import { apiFetch } from "./api";

// Coincide con Turist.Domain.Enums.EstadoValidacion
export const ESTADO_VALIDACION = {
  Aprobado: 1,
  Rechazado: 2,
  RequiereAjustes: 3,
};
/**
 * Obtiene los itinerarios preparados por el backend para su validación.
 */
export async function obtenerItinerariosParaValidar() {
  const response = await apiFetch(
    "/Validaciones/itinerarios-para-validar"
  );

  if (!Array.isArray(response)) {
    throw new Error("La respuesta del servidor no es válida.");
  }

  return response.map((itinerario) => {
    const guiaID = Number(
      itinerario.guiaID ?? itinerario.GuiaID
    );

    return {
      id: itinerario.itinerarioID ?? itinerario.ItinerarioID,
      name: itinerario.nombre ?? itinerario.Nombre,
      guiaID,
      guide:
        itinerario.nombreGuia
        ?? itinerario.NombreGuia
        ?? `Guía #${guiaID}`,
      status: itinerario.estado ?? itinerario.Estado,
      observaciones:
        itinerario.observaciones
        ?? itinerario.Observaciones
        ?? "",
      fechaCreacion:
        itinerario.fechaCreacion
        ?? itinerario.FechaCreacion,
      fueEditadoPorGuia: 
        itinerario.fueEditadoPorGuia 
        ?? itinerario.FueEditadoPorGuia ?? false,
      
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