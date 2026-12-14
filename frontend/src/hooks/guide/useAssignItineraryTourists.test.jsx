import { act, renderHook } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { useAssignItineraryTourists } from "./useAssignItineraryTourists";
import { asignarTuristasAItinerario } from "../../services/itinerarioService";

vi.mock("../../services/itinerarioService", () => ({
  asignarTuristasAItinerario: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(asignarTuristasAItinerario).mockReset();
});

describe("useAssignItineraryTourists", () => {
  it("asigna turistas y usa el mensaje del backend", async () => {
    asignarTuristasAItinerario.mockResolvedValue({
      mensaje: "Asignados 2 turistas",
    });

    const { result } = renderHook(() => useAssignItineraryTourists());
    let ok;

    await act(async () => {
      ok = await result.current.assignTourists(5, [{ turistaID: 1 }]);
    });

    expect(ok).toBe(true);
    expect(asignarTuristasAItinerario).toHaveBeenCalledWith(5, [
      { turistaID: 1 },
    ]);
    expect(result.current.success).toBe("Asignados 2 turistas");
    expect(result.current.error).toBe("");
    expect(result.current.saving).toBe(false);
  });

  it("usa un mensaje de éxito por defecto", async () => {
    asignarTuristasAItinerario.mockResolvedValue({});

    const { result } = renderHook(() => useAssignItineraryTourists());

    await act(async () => {
      await result.current.assignTourists(5, []);
    });

    expect(result.current.success).toBe(
      "Turistas asignados correctamente al itinerario."
    );
  });

  it("explica el conflicto 409", async () => {
    asignarTuristasAItinerario.mockRejectedValue(
      Object.assign(new Error("Ya asignado"), { status: 409 })
    );

    const { result } = renderHook(() => useAssignItineraryTourists());
    let ok;

    await act(async () => {
      ok = await result.current.assignTourists(5, []);
    });

    expect(ok).toBe(false);
    expect(result.current.error).toBe("Ya asignado");
  });

  it("usa mensajes por defecto según el error", async () => {
    asignarTuristasAItinerario.mockRejectedValue({ status: 409 });

    const { result } = renderHook(() => useAssignItineraryTourists());

    await act(async () => {
      await result.current.assignTourists(5, []);
    });

    expect(result.current.error).toBe(
      "Uno o más turistas ya están asignados a este itinerario."
    );
  });

  it("usa el mensaje genérico para otros errores y limpia mensajes", async () => {
    asignarTuristasAItinerario.mockRejectedValue({});

    const { result } = renderHook(() => useAssignItineraryTourists());

    await act(async () => {
      await result.current.assignTourists(5, []);
    });

    expect(result.current.error).toBe(
      "No se pudieron asignar los turistas al itinerario."
    );

    act(() => {
      result.current.clearMessages();
    });

    expect(result.current.error).toBe("");
  });
});
