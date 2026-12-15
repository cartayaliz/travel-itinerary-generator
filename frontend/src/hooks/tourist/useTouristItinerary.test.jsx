import { renderHook, waitFor } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { useTouristItinerary } from "./useTouristItinerary";
import {
  esVisitaCompletada,
  obtenerMisItinerarios,
  obtenerMisVisitas,
} from "../../services/turistaService";

vi.mock("../../services/turistaService", () => ({
  obtenerMisItinerarios: vi.fn(),
  obtenerMisVisitas: vi.fn(),
  esVisitaCompletada: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(obtenerMisItinerarios).mockReset();
  vi.mocked(obtenerMisVisitas).mockReset();
  vi.mocked(esVisitaCompletada).mockReset();

  vi.mocked(obtenerMisItinerarios).mockResolvedValue([{ itinerarioID: 1 }]);
  vi.mocked(obtenerMisVisitas).mockResolvedValue([]);
  vi.mocked(esVisitaCompletada).mockReturnValue(true);
});

describe("useTouristItinerary", () => {
  it("carga itinerarios y visitas y apaga el loading", async () => {
    const { result } = renderHook(() => useTouristItinerary());

    expect(result.current.loading).toBe(true);
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.itineraries).toEqual([{ itinerarioID: 1 }]);
    expect(result.current.error).toBe("");
  });

  it("normaliza respuestas que no son listas", async () => {
    vi.mocked(obtenerMisItinerarios).mockResolvedValue({ items: [] });
    vi.mocked(obtenerMisVisitas).mockResolvedValue(null);

    const { result } = renderHook(() => useTouristItinerary());
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.itineraries).toEqual([]);
  });

  it("expone el error de carga y su fallback", async () => {
    vi.mocked(obtenerMisItinerarios).mockRejectedValue(new Error("boom"));

    const { result } = renderHook(() => useTouristItinerary());
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("boom");

    vi.mocked(obtenerMisItinerarios).mockRejectedValue({});
    const second = renderHook(() => useTouristItinerary());
    await waitFor(() => expect(second.result.current.loading).toBe(false));

    expect(second.result.current.error).toBe("Could not load your itinerary.");
  });

  it("indexa el estado de las visitas completadas y abandonadas", async () => {
    vi.mocked(obtenerMisVisitas).mockResolvedValue([
      { itinerarioID: 1, paradaID: 10 },
      { itinerarioID: 1, paradaID: 11 },
      { itinerarioID: 2, paradaID: 10 },
    ]);

    vi.mocked(esVisitaCompletada)
      .mockReturnValueOnce(true)
      .mockReturnValueOnce(false)
      .mockReturnValueOnce(true);

    const { result } = renderHook(() => useTouristItinerary());
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.getVisitStatus(1, 10)).toBe("Completed");
    expect(result.current.getVisitStatus(1, 11)).toBe("Abandoned");
    expect(result.current.getVisitStatus(2, 10)).toBe("Completed");
    expect(result.current.getVisitStatus(9, 9)).toBeNull();
  });

  it("conserva la primera visita cuando hay duplicados", async () => {
    vi.mocked(obtenerMisVisitas).mockResolvedValue([
      { itinerarioID: 1, paradaID: 10 },
      { itinerarioID: 1, paradaID: 10 },
    ]);
    vi.mocked(esVisitaCompletada).mockReturnValue(false);

    const { result } = renderHook(() => useTouristItinerary());
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.getVisitStatus(1, 10)).toBe("Abandoned");
  });
});
