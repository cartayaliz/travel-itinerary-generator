import { renderHook, waitFor } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { useGuideItineraryDetail } from "./useGuideItineraryDetail";
import {
  obtenerItinerarioPorId,
  obtenerParadasDeItinerario,
} from "../../services/itinerarioService";

vi.mock("../../services/itinerarioService", () => ({
  obtenerItinerarioPorId: vi.fn(),
  obtenerParadasDeItinerario: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(obtenerItinerarioPorId).mockReset();
  vi.mocked(obtenerParadasDeItinerario).mockReset();
});

describe("useGuideItineraryDetail", () => {
  it("carga el detalle y las paradas del itinerario", async () => {
    const detail = { itinerarioID: 5, nombre: "Ruta Norte" };
    const stops = [{ paradaID: 1 }];
    obtenerItinerarioPorId.mockResolvedValue(detail);
    obtenerParadasDeItinerario.mockResolvedValue(stops);

    const { result } = renderHook(() => useGuideItineraryDetail(5));

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(obtenerItinerarioPorId).toHaveBeenCalledWith(5);
    expect(obtenerParadasDeItinerario).toHaveBeenCalledWith(5);
    expect(result.current.itinerary).toEqual(detail);
    expect(result.current.stops).toEqual(stops);
    expect(result.current.error).toBe("");
  });

  it("rechaza identificadores inválidos sin llamar al API", async () => {
    const { result } = renderHook(() => useGuideItineraryDetail("abc"));

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("Invalid itinerary identifier.");
    expect(obtenerItinerarioPorId).not.toHaveBeenCalled();
    expect(obtenerParadasDeItinerario).not.toHaveBeenCalled();
  });

  it("muestra error cuando el itinerario no existe", async () => {
    obtenerItinerarioPorId.mockResolvedValue(null);
    obtenerParadasDeItinerario.mockResolvedValue([]);

    const { result } = renderHook(() => useGuideItineraryDetail(5));

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("Itinerary not found.");
    expect(result.current.itinerary).toBeNull();
  });

  it("muestra error si las paradas no son una lista", async () => {
    obtenerItinerarioPorId.mockResolvedValue({ itinerarioID: 5 });
    obtenerParadasDeItinerario.mockResolvedValue(null);

    const { result } = renderHook(() => useGuideItineraryDetail(5));

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("Invalid itinerary stops response.");
    expect(result.current.stops).toEqual([]);
  });

  it("propaga el error del servicio", async () => {
    obtenerItinerarioPorId.mockRejectedValue(new Error("boom"));
    obtenerParadasDeItinerario.mockResolvedValue([]);

    const { result } = renderHook(() => useGuideItineraryDetail(5));

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("boom");
  });
});
