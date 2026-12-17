import { act, renderHook, waitFor } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { useGuideItineraries } from "./useGuideItineraries";
import {
  obtenerItinerarioPorId,
  obtenerParadasDeItinerario,
  asignarParadasAItinerario,
} from "../../services/itinerarioService";
import { consultarItinerarios } from "./guideItineraryUtils";
import { createGuideItineraryRequest } from "./createGuideItinerary";
import { updateGuideItineraryRequest } from "./updateGuideItinerary";

vi.mock("../../services/itinerarioService", () => ({
  obtenerItinerarioPorId: vi.fn(),
  obtenerParadasDeItinerario: vi.fn(),
  asignarParadasAItinerario: vi.fn(),
}));

vi.mock("./guideItineraryUtils", async (importOriginal) => {
  const actual = await importOriginal();
  return {
    ...actual,
    consultarItinerarios: vi.fn(),
  };
});

vi.mock("./createGuideItinerary", () => ({
  createGuideItineraryRequest: vi.fn(),
}));

vi.mock("./updateGuideItinerary", () => ({
  updateGuideItineraryRequest: vi.fn(),
}));

beforeEach(() => {
  vi.resetAllMocks();
  consultarItinerarios.mockResolvedValue([]);
  createGuideItineraryRequest.mockResolvedValue(undefined);
  updateGuideItineraryRequest.mockResolvedValue({
    itinerarioId: 5,
    hasStopsUpdate: false,
  });
  obtenerItinerarioPorId.mockResolvedValue(null);
  obtenerParadasDeItinerario.mockResolvedValue([]);
  asignarParadasAItinerario.mockResolvedValue({});
});

describe("useGuideItineraries", () => {
  it("carga los itinerarios al montar", async () => {
    consultarItinerarios.mockResolvedValue([{ itinerarioID: 1 }]);

    const { result } = renderHook(() => useGuideItineraries());

    expect(result.current.loading).toBe(true);
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.itineraries).toEqual([{ itinerarioID: 1 }]);
    expect(result.current.error).toBe("");
  });

  it("expone el error de la carga inicial", async () => {
    consultarItinerarios.mockRejectedValue(new Error("boom"));

    const { result } = renderHook(() => useGuideItineraries());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("boom");
    expect(result.current.itineraries).toEqual([]);
  });

  it("crea un itinerario manual y refresca la lista", async () => {
    sessionStorage.setItem("usuarioID", "3");
    consultarItinerarios
      .mockResolvedValueOnce([])
      .mockResolvedValueOnce([{ itinerarioID: 1 }]);

    const { result } = renderHook(() => useGuideItineraries());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.createItinerary({ mode: "manual", nombre: "Ruta" });
    });

    expect(ok).toBe(true);
    expect(createGuideItineraryRequest).toHaveBeenCalledWith(
      { mode: "manual", nombre: "Ruta" },
      3
    );
    expect(result.current.success).toBe("Itinerary created successfully!");
    expect(result.current.itineraries).toEqual([{ itinerarioID: 1 }]);
    expect(result.current.saving).toBe(false);
  });

  it("genera un itinerario automático y lo anuncia", async () => {
    sessionStorage.setItem("usuarioID", "3");

    const { result } = renderHook(() => useGuideItineraries());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.createItinerary({ mode: "auto" });
    });

    expect(ok).toBe(true);
    expect(result.current.success).toBe(
      "Itinerary generated automatically!"
    );
  });

  it("falla si no hay guía en la sesión", async () => {
    const { result } = renderHook(() => useGuideItineraries());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.createItinerary({ mode: "manual" });
    });

    expect(ok).toBe(false);
    expect(createGuideItineraryRequest).not.toHaveBeenCalled();
    expect(result.current.error).toBe("No se encontró el ID del guía.");
  });

  it("expone el error al crear y su fallback", async () => {
    sessionStorage.setItem("usuarioID", "3");
    createGuideItineraryRequest.mockRejectedValue({});

    const { result } = renderHook(() => useGuideItineraries());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.createItinerary({ mode: "manual" });
    });

    expect(ok).toBe(false);
    expect(result.current.error).toBe("No se pudo guardar el itinerario.");
  });

  it("avisa cuando el itinerario se crea pero no se puede refrescar", async () => {
    sessionStorage.setItem("usuarioID", "3");
    consultarItinerarios
      .mockResolvedValueOnce([])
      .mockRejectedValueOnce(new Error("refresh"));

    const { result } = renderHook(() => useGuideItineraries());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.createItinerary({ mode: "manual" });
    });

    expect(ok).toBe(true);
    expect(result.current.success).toBe(
      "Itinerary created, but the list could not be refreshed."
    );
  });

  it("carga el detalle y las paradas asignadas", async () => {
    const detail = { itinerarioID: 5, nombre: "Ruta" };
    obtenerItinerarioPorId.mockResolvedValue(detail);
    obtenerParadasDeItinerario.mockResolvedValue([{ paradaID: 1 }]);

    const { result } = renderHook(() => useGuideItineraries());
    await waitFor(() => expect(result.current.loading).toBe(false));

    await act(async () => {
      await result.current.viewItineraryDetails(5);
    });

    expect(result.current.selectedItinerary).toEqual(detail);
    expect(result.current.assignedStops).toEqual([{ paradaID: 1 }]);
    expect(result.current.detailLoading).toBe(false);
  });

  it("expone el error al cargar el detalle", async () => {
    obtenerItinerarioPorId.mockRejectedValue(new Error("detalle"));

    const { result } = renderHook(() => useGuideItineraries());
    await waitFor(() => expect(result.current.loading).toBe(false));

    await act(async () => {
      await result.current.viewItineraryDetails(5);
    });

    expect(result.current.error).toBe("detalle");
    expect(result.current.selectedItinerary).toBeNull();
  });

  it("ignora el detalle sin id y permite cerrarlo", async () => {
    const { result } = renderHook(() => useGuideItineraries());
    await waitFor(() => expect(result.current.loading).toBe(false));

    await act(async () => {
      await result.current.viewItineraryDetails(0);
    });
    expect(obtenerItinerarioPorId).not.toHaveBeenCalled();

    act(() => {
      result.current.closeItineraryDetails();
    });
    expect(result.current.selectedItinerary).toBeNull();
    expect(result.current.assignedStops).toEqual([]);
  });

  it("actualiza el itinerario y recarga sus paradas si está abierto", async () => {
    const detail = { itinerarioID: 5, nombre: "Ruta" };
    obtenerItinerarioPorId.mockResolvedValue(detail);
    obtenerParadasDeItinerario
      .mockResolvedValueOnce([{ paradaID: 1 }])
      .mockResolvedValueOnce([{ paradaID: 2 }]);
    updateGuideItineraryRequest.mockResolvedValue({
      itinerarioId: 5,
      hasStopsUpdate: true,
    });

    const { result } = renderHook(() => useGuideItineraries());
    await waitFor(() => expect(result.current.loading).toBe(false));

    await act(async () => {
      await result.current.viewItineraryDetails(5);
    });

    let ok;
    await act(async () => {
      ok = await result.current.updateItinerary(
        { itinerarioID: 5 },
        { selectedStops: [{ paradaID: 2 }] }
      );
    });

    expect(ok).toBe(true);
    expect(obtenerParadasDeItinerario).toHaveBeenCalledTimes(2);
    expect(result.current.assignedStops).toEqual([{ paradaID: 2 }]);
    expect(result.current.success).toBe("Itinerary updated successfully!");
  });

  it("expone el error al actualizar", async () => {
    updateGuideItineraryRequest.mockRejectedValue(new Error("update"));

    const { result } = renderHook(() => useGuideItineraries());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.updateItinerary({ itinerarioID: 5 }, {});
    });

    expect(ok).toBe(false);
    expect(result.current.error).toBe("update");
  });

  it("asigna paradas y actualiza el detalle", async () => {
    obtenerParadasDeItinerario.mockResolvedValue([{ paradaID: 2 }]);

    const { result } = renderHook(() => useGuideItineraries());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.assignStopsToItinerary(5, [
        { ParadaID: 2, Orden: 1 },
      ]);
    });

    expect(ok).toBe(true);
    expect(asignarParadasAItinerario).toHaveBeenCalledWith(5, [
      { ParadaID: 2, Orden: 1 },
    ]);
    expect(result.current.assignedStops).toEqual([{ paradaID: 2 }]);
    expect(result.current.success).toBe(
      "Stops assigned to itinerary successfully!"
    );
  });

  it("expone el error al asignar paradas", async () => {
    asignarParadasAItinerario.mockRejectedValue(new Error("paradas"));

    const { result } = renderHook(() => useGuideItineraries());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.assignStopsToItinerary(5, []);
    });

    expect(ok).toBe(false);
    expect(result.current.error).toBe("paradas");
  });
});
