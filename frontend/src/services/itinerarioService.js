export class ApiError extends Error {
  constructor(status, message) {
    super(message);
    this.name = "ApiError";
    this.status = status;
  }
}

export class ItineraryApiService {
  /**
   * @param {string} baseUrl
   */
  constructor(baseUrl) {
    this.baseUrl = baseUrl.replace(/\/+$/, "https://localhost:5064");
  }

  /**
   * Cancela una parada del itinerario y solicita su reemplazo automático.
   * @param {Object} params
   * @param {number} params.itinerarioId
   * @param {number} params.paradaCanceladaId
   * @param {number} [params.maxDistanciaKm=15.0]
   * @param {number} [params.maxAlternativas=5]
   * @param {AbortSignal} [signal]
   * @returns {Promise<Object>} Respuesta con paradaCanceladaId, nuevaParadaId, itinerario y paradas
   */
  async cancelarParada({
    itinerarioId,
    paradaCanceladaId,
    maxDistanciaKm = 15.0,
    maxAlternativas = 5,
  }, signal) {
    const response = await fetch(`${this.baseUrl}/api/itinerarios/cancelar-parada`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        itinerarioId,
        paradaCanceladaId,
        maxDistanciaKm,
        maxAlternativas,
      }),
      signal,
    });

    if (!response.ok) {
      let errorMessage = `Error ${response.status} al cancelar la parada.`;
      try {
        const errorData = await response.json();
        if (errorData?.message) {
          errorMessage = errorData.message;
        }
      } catch {
        // Mantiene el mensaje genérico si el cuerpo no es JSON
      }
      throw new ApiError(response.status, errorMessage);
    }

    return await response.json();
  }
}