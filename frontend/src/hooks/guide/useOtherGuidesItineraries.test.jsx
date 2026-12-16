import { renderHook, waitFor } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { useOtherGuidesItineraries } from "./useOtherGuidesItineraries";
import { obtenerTodosLosItinerarios } from "../../services/itinerarioService";

vi.mock("../../services/itinerarioService", () => ({
  obtenerTodosLosItinerarios: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(obtenerTodosLosItinerarios).mockReset();
});

describe("useOtherGuidesItineraries", () => {
  it("excluye los itinerarios del guía autenticado", async () => {
    sessionStorage.setItem("usuarioID", "3");
    obtenerTodosLosItinerarios.mockResolvedValue([
      { itinerarioID: 1, guiaID: 2 },
      { itinerarioID: 2, GuiaID: "3" },
      { itinerarioID: 3, guiaID: 4 },
    ]);

    const { result } = renderHook(() => useOtherGuidesItineraries());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.itineraries).toEqual([
      { itinerarioID: 1, guiaID: 2 },
      { itinerarioID: 3, guiaID: 4 },
    ]);
    expect(result.current.error).toBe("");
  });

  it("falla si no hay guía en la sesión", async () => {
    const { result } = renderHook(() => useOtherGuidesItineraries());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("Could not identify the current guide.");
    expect(obtenerTodosLosItinerarios).not.toHaveBeenCalled();
  });

  it("rechaza una respuesta que no es una lista", async () => {
    sessionStorage.setItem("usuarioID", "3");
    obtenerTodosLosItinerarios.mockResolvedValue({ items: [] });

    const { result } = renderHook(() => useOtherGuidesItineraries());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("Invalid itineraries response.");
  });

  it("propaga el error del servicio", async () => {
    sessionStorage.setItem("usuarioID", "3");
    obtenerTodosLosItinerarios.mockRejectedValue(new Error("boom"));

    const { result } = renderHook(() => useOtherGuidesItineraries());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("boom");
    expect(result.current.itineraries).toEqual([]);
  });
});
