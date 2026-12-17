import { act, renderHook, waitFor } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { useGuideItineraryStops } from "./useGuideItineraryStops";
import { obtenerParadasDeItinerario } from "../../services/itinerarioService";
import {
  obtenerVisitasGuia,
  registrarVisita,
} from "../../services/visitasService";

vi.mock("../../services/itinerarioService", () => ({
  obtenerParadasDeItinerario: vi.fn(),
}));

vi.mock("../../services/visitasService", () => ({
  obtenerVisitasGuia: vi.fn(),
  registrarVisita: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(obtenerParadasDeItinerario).mockReset();
  vi.mocked(obtenerVisitasGuia).mockReset();
  vi.mocked(registrarVisita).mockReset();
});

describe("useGuideItineraryStops", () => {
  it("no consulta nada si el itinerario no es válido", async () => {
    const { result } = renderHook(() => useGuideItineraryStops(null));

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(obtenerParadasDeItinerario).not.toHaveBeenCalled();
    expect(obtenerVisitasGuia).not.toHaveBeenCalled();
    expect(result.current.stops).toEqual([]);
    expect(result.current.visits).toEqual([]);
  });

  it("carga paradas y visitas del itinerario", async () => {
    obtenerParadasDeItinerario.mockResolvedValue([{ paradaID: 1 }]);
    obtenerVisitasGuia.mockResolvedValue([{ visitaID: 4 }]);

    const { result } = renderHook(() => useGuideItineraryStops(5));

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(obtenerParadasDeItinerario).toHaveBeenCalledWith(5);
    expect(result.current.stops).toEqual([{ paradaID: 1 }]);
    expect(result.current.visits).toEqual([{ visitaID: 4 }]);
    expect(result.current.error).toBe("");
  });

  it("usa listas vacías si el backend devuelve algo distinto de un array", async () => {
    obtenerParadasDeItinerario.mockResolvedValue(null);
    obtenerVisitasGuia.mockResolvedValue({ items: [] });

    const { result } = renderHook(() => useGuideItineraryStops(5));

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.stops).toEqual([]);
    expect(result.current.visits).toEqual([]);
  });

  it("expone el error de carga", async () => {
    obtenerParadasDeItinerario.mockRejectedValue(new Error("boom"));
    obtenerVisitasGuia.mockResolvedValue([]);

    const { result } = renderHook(() => useGuideItineraryStops(5));

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("boom");
    expect(result.current.stops).toEqual([]);
  });

  it("registra una visita y refresca las visitas", async () => {
    obtenerParadasDeItinerario.mockResolvedValue([]);
    obtenerVisitasGuia
      .mockResolvedValueOnce([])
      .mockResolvedValueOnce([{ visitaID: 9 }]);
    registrarVisita.mockResolvedValue({});

    const { result } = renderHook(() => useGuideItineraryStops(5));
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.markStopAsVisited(2, "turista7");
    });

    expect(ok).toBe(true);
    expect(registrarVisita).toHaveBeenCalledWith({
      itinerarioID: 5,
      userName: "turista7",
      paradaID: 2,
    });
    expect(result.current.visits).toEqual([{ visitaID: 9 }]);
    expect(result.current.success).toBe("Parada marcada como visitada.");
    expect(result.current.savingStopId).toBeNull();
  });

  it("valida los identificadores antes de registrar", async () => {
    obtenerParadasDeItinerario.mockResolvedValue([]);
    obtenerVisitasGuia.mockResolvedValue([]);

    const { result } = renderHook(() => useGuideItineraryStops(5));
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.markStopAsVisited(0, "turista7");
    });

    expect(ok).toBe(false);
    expect(result.current.error).toBe(
      "La parada no tiene un identificador válido."
    );
    expect(registrarVisita).not.toHaveBeenCalled();

    await act(async () => {
      ok = await result.current.markStopAsVisited(2, "");
    });

    expect(ok).toBe(false);
    expect(result.current.error).toBe("Indica el nombre de usuario del turista.");
    expect(registrarVisita).not.toHaveBeenCalled();
  });

  it("exige un itinerario válido para registrar la visita", async () => {
    const { result } = renderHook(() => useGuideItineraryStops(null));

    let ok;
    await act(async () => {
      ok = await result.current.markStopAsVisited(2, "turista7");
    });

    expect(ok).toBe(false);
    expect(result.current.error).toBe("Selecciona un itinerario válido.");
    expect(registrarVisita).not.toHaveBeenCalled();
  });

  it("expone el error al registrar la visita", async () => {
    obtenerParadasDeItinerario.mockResolvedValue([]);
    obtenerVisitasGuia.mockResolvedValue([]);
    registrarVisita.mockRejectedValue(new Error("no se pudo"));

    const { result } = renderHook(() => useGuideItineraryStops(5));
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.markStopAsVisited(2, "turista7");
    });

    expect(ok).toBe(false);
    expect(result.current.error).toBe("no se pudo");
    expect(result.current.savingStopId).toBeNull();
  });
});