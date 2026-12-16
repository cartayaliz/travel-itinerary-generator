import { act, renderHook } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { useGuideAuthorizedPackages } from "./useGuideAuthorizedPackages";
import { apiFetch } from "../../services/api";

vi.mock("../../services/api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
});

describe("useGuideAuthorizedPackages", () => {
  it("envía los paquetes y usa el mensaje del backend", async () => {
    apiFetch.mockResolvedValue({ mensaje: "Paquetes asignados" });

    const { result } = renderHook(() => useGuideAuthorizedPackages());
    let ok;

    await act(async () => {
      ok = await result.current.assignPackagesToTourist(
        "turista5",
        [{ paqueteID: 1 }]
      );
    });

    expect(ok).toBe(true);
    expect(apiFetch).toHaveBeenCalledWith(
      "/Turistas/por-username/turista5/paquetes",
      {
        method: "POST",
        body: [{ paqueteID: 1 }],
      }
    );
    expect(result.current.success).toBe("Paquetes asignados");
    expect(result.current.saving).toBe(false);
  });

  it("rechaza usernames vacíos sin llamar al API", async () => {
    const { result } = renderHook(() => useGuideAuthorizedPackages());
    let ok;

    await act(async () => {
      ok = await result.current.assignPackagesToTourist("   ", []);
    });

    expect(ok).toBe(false);
    expect(apiFetch).not.toHaveBeenCalled();
    expect(result.current.error).toBe(
      "El username del turista no es válido."
    );
  });

  it("explica el 403 de autorización", async () => {
    apiFetch.mockRejectedValue(
      Object.assign(new Error("Sin permiso"), { status: 403 })
    );

    const { result } = renderHook(() => useGuideAuthorizedPackages());

    await act(async () => {
      await result.current.assignPackagesToTourist("turista5", []);
    });

    expect(result.current.error).toBe("Sin permiso");
  });

  it("usa el mensaje específico para 403 y 409 sin mensaje", async () => {
    apiFetch.mockRejectedValue({ status: 403 });

    const { result } = renderHook(() => useGuideAuthorizedPackages());

    await act(async () => {
      await result.current.assignPackagesToTourist("turista5", []);
    });

    expect(result.current.error).toBe(
      "No estás autorizado para asignar uno o más de estos paquetes."
    );

    apiFetch.mockRejectedValue({ status: 409 });

    await act(async () => {
      await result.current.assignPackagesToTourist("turista5", []);
    });

    expect(result.current.error).toBe(
      "El turista ya tiene asignado alguno de estos paquetes."
    );
  });

  it("usa el mensaje genérico y limpia los mensajes", async () => {
    apiFetch.mockRejectedValue({});

    const { result } = renderHook(() => useGuideAuthorizedPackages());

    await act(async () => {
      await result.current.assignPackagesToTourist("turista5", []);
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
