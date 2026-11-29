// src/services/itinerariosApi.js
import { apiFetch } from "./api";

// --- CRUD ---
export const getItinerarios = () =>
    apiFetch("/Itinerarios");

export const getItinerario = (id) =>
    apiFetch(`/Itinerarios/${id}`);

// body: ItinerarioCreateDto
export const crearItinerario = (dto) =>
    apiFetch("/Itinerarios", { method: "POST", body: dto });

// body: ItinerarioCreateDto
export const actualizarItinerario = (id, dto) =>
    apiFetch(`/Itinerarios/${id}`, { method: "PUT", body: dto });

export const eliminarItinerario = (id) =>
    apiFetch(`/Itinerarios/${id}`, { method: "DELETE" });

// --- Asignaciones (body = LISTA, siempre array) ---
// body: [{ ParadaID, Orden }, ...]
export const asignarParadas = (id, lista) =>
    apiFetch(`/Itinerarios/${id}/paradas`, { method: "POST", body: lista });

// body: [{ PaqueteID }, ...]
export const asignarPaquetes = (id, lista) =>
    apiFetch(`/Itinerarios/${id}/paquetes`, { method: "POST", body: lista });

// body: [{ TuristaID, FechaAsignacion }, ...]
export const asignarTuristas = (id, lista) =>
    apiFetch(`/Itinerarios/${id}/turistas`, { method: "POST", body: lista });

// body: ItineraryGenerationParametersDto → devuelve ItinerarioResponseDto
export const generarItinerarioAutomatico = (parametros) =>
    apiFetch("/Itinerarios/generar-automatico", { method: "POST", body: parametros });