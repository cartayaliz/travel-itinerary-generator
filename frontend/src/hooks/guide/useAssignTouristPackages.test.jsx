import { act, renderHook } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { useAssignTouristPackages } from "./useAssignTouristPackages";
import { apiFetch } from "../../services/api";

vi.mock("../../services/api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
});

describe("useAssignTouristPackages", () => {
  it("asigna paquetes y usa el mensaje del backend", async () => {
    apiFetch.mockResolvedValue({ mensaje: "Listo" });

    const { result } = renderHook(() => useAssignTouristPackages());
    let ok;

    await act(async () => {
      ok = await result.current.assignPackages(7, [{ paqueteID: 2 }]);
    });

    expect(ok).toBe(true);
    expect(apiFetch).toHaveBeenCalledWith("/Turistas/7/paquetes", {
      method: "POST",
      body: [{ paqueteID: 2 }],
    });
    expect(result.current.success).toBe("Listo");
    expect(result.current.saving).toBe(false);
  });

  it("usa un mensaje de éxito por defecto", async () => {
    apiFetch.mockResolvedValue({});

    const { result } = renderHook(() => useAssignTouristPackages());

    await act(async () => {
      await result.current.assignPackages(7, []);
    });

    expect(result.current.success).toBe(
      "Paquetes asignados correctamente al turista."
    );
  });

  it("rechaza identificadores de turista inválidos sin llamar al API", async () => {
    const { result } = renderHook(() => useAssignTouristPackages());
    let ok;

    await act(async () => {
      ok = await result.current.assignPackages(-1, []);
    });

    expect(ok).toBe(false);
    expect(apiFetch).not.toHaveBeenCalled();
    expect(result.current.error).toBe(
      "El identificador del turista no es válido."
    );
  });

  it("mapea los errores 403 y 409", async () => {
    const { result } = renderHook(() => useAssignTouristPackages());

    apiFetch.mockRejectedValue({ status: 403 });

    await act(async () => {
      await result.current.assignPackages(7, []);
    });

    expect(result.current.error).toBe(
      "No estás autorizado para asignar uno o más de estos paquetes."
    );

    apiFetch.mockRejectedValue({ status: 409 });

    await act(async () => {
      await result.current.assignPackages(7, []);
    });

    expect(result.current.error).toBe(
      "El turista ya tiene asignado alguno de estos paquetes."
    );
  });

  it("usa el error genérico y limpia los mensajes", async () => {
    apiFetch.mockRejectedValue({});

    const { result } = renderHook(() => useAssignTouristPackages());

    await act(async () => {
      await result.current.assignPackages(7, []);
    });

    expect(result.current.error).toBe(
      "No se pudieron asignar los paquetes al turista."
    );

    act(() => {
      result.current.clearMessages();
    });

    expect(result.current.error).toBe("");
  });
});
