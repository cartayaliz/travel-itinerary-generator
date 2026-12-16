import { apiFetch } from "./api";

function normalizarEnteroOpcional(valor) {
  if (valor === "" || valor == null) return null;
  const parsed = Number(valor);
  return Number.isFinite(parsed) ? Math.trunc(parsed) : null;
}

function normalizarIdPositivo(id, mensajeError) {
  const parsed = Number(id);
  if (!Number.isInteger(parsed) || parsed <= 0) {
    throw new Error(mensajeError);
  }
  return parsed;
}

function construirItinerarioDto(data = {}, origenPorDefecto = 1) {
  const rawGuiaId = data.GuiaID ?? data.guiaID ?? sessionStorage.getItem("usuarioID");
  const guideId = Number(rawGuiaId);

  if (!Number.isInteger(guideId) || guideId <= 0) {
    throw new Error("No se encontró el ID del guía. Inicia sesión nuevamente.");
  }

  const nombre = String(data.Nombre ?? data.nombre ?? "").trim();
  if (!nombre) {
    throw new Error("El nombre del itinerario es obligatorio.");
  }

  return {
    Nombre: nombre,
    Origen: data.Origen ?? data.origen ?? origenPorDefecto,
    GuiaID: guideId,
    CantidadActividades: normalizarEnteroOpcional(
      data.CantidadActividades ?? data.cantidadActividades
    ),
    ProporcionVisitas: normalizarEnteroOpcional(
      data.ProporcionVisitas ?? data.proporcionVisitas
    ),
    ProporcionExcursiones: normalizarEnteroOpcional(
      data.ProporcionExcursiones ?? data.proporcionExcursiones
    ),
    ProporcionTalleres: normalizarEnteroOpcional(
      data.ProporcionTalleres ?? data.proporcionTalleres
    ),
    CoberturaCategorias: normalizarEnteroOpcional(
      data.CoberturaCategorias ?? data.coberturaCategorias
    ),
  };
}
/**
 * Obtiene la lista de itinerarios disponibles para el guía autenticado.
 *
 * @returns {Promise<Array<Object>>} Lista de itinerarios.
 */
export async function obtenerMisItinerarios() {
  return apiFetch("/Itinerarios/mis-itinerarios-guia");
}

/**
 * Crea un nuevo itinerario en el backend normalizando su DTO.
 *
 * @param {Object} data - Datos del itinerario según ItinerarioCreateDto.
 * @returns {Promise<Object>} Respuesta del servidor.
 */
export async function crearItinerario(data) {
  const dto = construirItinerarioDto(data);
  return apiFetch("/Itinerarios", {
    method: "POST",
    body: dto,
  });
}

/**
 * Crea un itinerario manual junto con su parametrización (ItinerarioCreateDto).
 *
 * @param {Object} formData - Valores del formulario de itinerario manual.
 * @param {number|string} [origenManual=1] - Valor del enum OrigenItinerario para creación manual.
 * @returns {Promise<Object>} Respuesta del servidor.
 */
export async function crearItinerarioManual(formData, origenManual = 1) {
  const dto = construirItinerarioDto(
    {
      ...formData,
      Origen: origenManual,
    },
    origenManual
  );

  return apiFetch("/Itinerarios", {
    method: "POST",
    body: dto,
  });
}

function normalizarHoraTimeOnly(hora) {
  if (!hora || String(hora).trim() === "") return null;
  const limpio = String(hora).trim();
  // TimeOnly en .NET acepta "HH:mm" o "HH:mm:ss"
  return limpio.length === 5 ? `${limpio}:00` : limpio;
}

/**
 * Envía los parámetros de generación automática al backend
 * (ItineraryGenerationParametersDto).
 */
export async function generarItinerarioAutomatico(params) {
  const rawGuiaId =
    params.GuiaID ??
    params.guiaID ??
    sessionStorage.getItem("usuarioID");

  const guideId = Number(rawGuiaId);

  if (!Number.isInteger(guideId) || guideId <= 0) {
    throw new Error("No se encontró el ID del guía. Inicia sesión nuevamente.");
  }

  // Normalizar los paquetes seleccionados.
  const paquetesRaw =
    params.PaquetesID ??
    params.paquetesID ??
    params.paquetesId ??
    [];

  if (!Array.isArray(paquetesRaw) || paquetesRaw.length === 0) {
    throw new Error("Debes seleccionar al menos un paquete.");
  }

  const paquetesID = [...new Set(paquetesRaw.map(Number))];

  if (paquetesID.some(id => !Number.isInteger(id) || id <= 0)) {
    throw new Error("La lista de paquetes contiene identificadores inválidos.");
  }

  const dto = {
    CantidadTotal: Number(
      params.CantidadTotal ?? params.cantidadTotal
    ),
    NivelEsfuerzoMaximo:
      params.NivelEsfuerzoMaximo === "" ||
      params.NivelEsfuerzoMaximo == null
        ? null
        : Number.isInteger(Number(params.NivelEsfuerzoMaximo))
          ? Number(params.NivelEsfuerzoMaximo)
          : params.NivelEsfuerzoMaximo,

    TiposActividadPermitidos:
      params.TiposActividadPermitidos ??
      params.tiposActividadPermitidos ??
      [],

    CoberturaCategoriasMinima: Number(
      params.CoberturaCategoriasMinima ??
      params.coberturaCategoriasMinima ??
      0
    ),

    GuiaID: guideId,

    HoraInicio: normalizarHoraTimeOnly(
      params.HoraInicio ?? params.horaInicio
    ),

    HorarioCierre: normalizarHoraTimeOnly(
      params.HorarioCierre ?? params.horarioCierre
    ),

    PaquetesID: paquetesID,
  };

  return apiFetch("/Itinerarios/generar-automatico", {
    method: "POST",
    body: dto,
  });
}

/**
 * Obtiene los detalles de un itinerario específico mediante su identificador.
 *
 * @param {number} id - Identificador del itinerario.
 * @returns {Promise<Object>} Datos del itinerario solicitado.
 */
export async function obtenerItinerarioPorId(id) {
  const itinerarioId = normalizarIdPositivo(
    id,
    "El identificador del itinerario no es válido."
  );
  return apiFetch(`/Itinerarios/${itinerarioId}`);
}

/**
 * Obtiene todos los itinerarios visibles para el usuario autenticado.
 *
 * @returns {Promise<Array<Object>>} Lista de itinerarios.
 */
export async function obtenerTodosLosItinerarios() {
  return apiFetch("/Itinerarios");
}

/**
 * Obtiene las paradas de un itinerario, respetando su orden.
 *
 * @param {number} id - Identificador del itinerario.
 * @returns {Promise<Array<Object>>} Lista de paradas.
 */
export async function obtenerParadasDeItinerario(id) {
  const itinerarioId = normalizarIdPositivo(
    id,
    "El identificador del itinerario no es válido."
  );
  return apiFetch(`/Itinerarios/${itinerarioId}/paradas`);
}

/**
 * Asigna paradas existentes del catálogo a un itinerario (Itinerario_Parada).
 *
 * @param {number} itinerarioId - Identificador del itinerario.
 * @param {Array<Object>} paradasDto - Lista de AsignarParadaAItinerarioDto.
 * @returns {Promise<Object>} Respuesta del servidor.
 */
export async function asignarParadasAItinerario(itinerarioId, paradasDto) {
  const id = normalizarIdPositivo(
    itinerarioId,
    "El identificador del itinerario no es válido."
  );

  if (!Array.isArray(paradasDto) || paradasDto.length === 0) {
    throw new Error("Debes seleccionar al menos una parada para asignar.");
  }

  return apiFetch(`/Itinerarios/${id}/paradas`, {
    method: "POST",
    body: paradasDto,
  });
}

/**
 * Asigna uno o varios turistas a un itinerario existente.
 *
 * @param {number} itinerarioId - Identificador del itinerario.
 * @param {Array<Object>} turistasDto - Lista de AsignarTuristaAItinerarioDto.
 * @param {{grupoId?: number, nombreGrupo?: string}} [grupo] - Grupo de destino
 *   opcional. Si se omite, se conserva la pertenencia actual de cada turista.
 * @returns {Promise<{mensaje: string}>}
 */
export async function asignarTuristasAItinerario(
  itinerarioId,
  turistasDto,
  grupo = {}
) {
  const id = normalizarIdPositivo(
    itinerarioId,
    "El identificador del itinerario no es válido."
  );

  if (!Array.isArray(turistasDto) || turistasDto.length === 0) {
    throw new Error("Debes ingresar al menos un turista para asignar.");
  }

  const params = new URLSearchParams();
  if (grupo.grupoId) params.set("grupoId", String(grupo.grupoId));
  if (grupo.nombreGrupo) params.set("nombreGrupo", grupo.nombreGrupo);
  const query = params.toString();
  return apiFetch(`/Itinerarios/${id}/turistas${query ? `?${query}` : ""}`, {
    method: "POST",
    body: turistasDto,

  });
}

/**
 * Elimina la asignación de los turistas indicados de un itinerario.
 *
 * @param {number} itinerarioId - Identificador del itinerario.
 * @param {Array<number>} turistaIds - Lista de IDs de turistas a desapasignar.
 * @returns {Promise<{mensaje: string}>}
 */
export async function desasignarTuristasDeItinerario(itinerarioId, turistaIds) {
  const id = normalizarIdPositivo(
    itinerarioId,
    "El identificador del itinerario no es válido."
  );

  if (!Array.isArray(turistaIds) || turistaIds.length === 0) {
    throw new Error("Debes indicar al menos un ID de turista para desasignar.");
  }

  return apiFetch(`/Itinerarios/${id}/turistas`, {
    method: "DELETE",
    body: turistaIds,
  });
}

/**
 * Desasigna uno o varios turistas de un itinerario usando sus usernames
 *
 * @param {number} itinerarioId - Identificador del itinerario
 * @param {Array<string>} userNames - Usernames de los turistas a desasignar
 * @returns {Promise<{mensaje: string}>}
 */
export async function desasignarTuristasPorUserName(itinerarioId, userNames) {
  const id = normalizarIdPositivo(
    itinerarioId,
    "El identificador del itinerario no es válido."
  );

  if (!Array.isArray(userNames) || userNames.length === 0) {
    throw new Error("Debes ingresar al menos un turista para desasignar.");
  }

  return apiFetch(`/Itinerarios/${id}/turistas-por-username`, {
    method: "DELETE",
    body: userNames,
  });
}

/**
 * Obtiene los turistas asignados a un itinerario con sus datos (incluyendo username).
 *
 * @param {number} itinerarioId - Identificador del itinerario.
 * @returns {Promise<Array<Object>>} Lista de turistas asignados.
 */
export async function obtenerTuristasAsignados(itinerarioId) {
  const id = normalizarIdPositivo(
    itinerarioId,
    "El identificador del itinerario no es válido."
  );

  return apiFetch(`/Itinerarios/${id}/turistas`);
}

/**
 * Cancela una parada de un itinerario y busca una alternativa en el grafo.
 */
export async function cancelarParadaDeItinerario(data) {
  return apiFetch("/Itinerarios/cancelar-parada", {
    method: "POST",
    body: data,
  });
}

/**
 * Elimina un itinerario por su ID.
 *
 * @param {number} id - Identificador del itinerario.
 * @returns {Promise<Object>} Respuesta del servidor.
 */
export async function eliminarItinerario(id) {
  const itinerarioId = normalizarIdPositivo(
    id,
    "El identificador del itinerario no es válido."
  );

  return apiFetch(`/Itinerarios/${itinerarioId}`, {
    method: "DELETE",
  });
}

/**
 * Asigna uno o varios paquetes turísticos a un itinerario existente.
 *
 * @param {number} itinerarioId - Identificador del itinerario.
 * @param {Array<Object>} paquetesDto - Lista de AsignarPaqueteAItinerarioDto ({ PaqueteID }).
 * @returns {Promise<{mensaje: string}>}
 */
export async function asignarPaquetesAItinerario(itinerarioId, paquetesDto) {
  const id = normalizarIdPositivo(
    itinerarioId,
    "El identificador del itinerario no es válido."
  );

  if (!Array.isArray(paquetesDto) || paquetesDto.length === 0) {
    throw new Error("Debes seleccionar al menos un paquete para asignar.");
  }

  return apiFetch(`/Itinerarios/${id}/paquetes`, {
    method: "POST",
    body: paquetesDto,
  });
}
