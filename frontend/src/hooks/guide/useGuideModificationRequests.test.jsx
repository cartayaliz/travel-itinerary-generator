import { act, renderHook, waitFor } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { useGuideModificationRequests } from "./useGuideModificationRequests";
import {
  obtenerSolicitudesModificacionGuia,
  responderSolicitudModificacion,
} from "../../services/modificacionesService";

vi.mock("../../services/modificacionesService", () => ({
  obtenerSolicitudesModificacionGuia: vi.fn(),
  responderSolicitudModificacion: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(obtenerSolicitudesModificacionGuia).mockReset();
  vi.mocked(responderSolicitudModificacion).mockReset();
});

describe("useGuideModificationRequests", () => {
  it("carga una lista directa", async () => {
    obtenerSolicitudesModificacionGuia.mockResolvedValue([
      { modificacionID: 1 },
    ]);

    const { result } = renderHook(() => useGuideModificationRequests());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.requests).toEqual([{ modificacionID: 1 }]);
    expect(result.current.error).toBe("");
  });

  it("normaliza respuestas con items o data", async () => {
    obtenerSolicitudesModificacionGuia.mockResolvedValue({
      items: [{ modificacionID: 2 }],
    });

    const { result } = renderHook(() => useGuideModificationRequests());
    await waitFor(() => expect(result.current.loading).toBe(false));
    expect(result.current.requests).toEqual([{ modificacionID: 2 }]);

    obtenerSolicitudesModificacionGuia.mockResolvedValue({
      data: [{ modificacionID: 3 }],
    });

    await act(async () => {
      await result.current.refresh();
    });
    expect(result.current.requests).toEqual([{ modificacionID: 3 }]);
  });

  it("usa una lista vacía para respuestas desconocidas", async () => {
    obtenerSolicitudesModificacionGuia.mockResolvedValue("texto");

    const { result } = renderHook(() => useGuideModificationRequests());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.requests).toEqual([]);
  });

  it("expone el error de carga", async () => {
    obtenerSolicitudesModificacionGuia.mockRejectedValue(new Error("boom"));

    const { result } = renderHook(() => useGuideModificationRequests());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("boom");
  });

  it("responde una solicitud y refresca la lista", async () => {
    obtenerSolicitudesModificacionGuia
      .mockResolvedValueOnce([{ modificacionID: 1, estado: "Pendiente" }])
      .mockResolvedValueOnce([{ modificacionID: 1, estado: "Aprobada" }]);
    responderSolicitudModificacion.mockResolvedValue({});

    const { result } = renderHook(() => useGuideModificationRequests());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.respondToRequest(1, "Aprobada");
    });

    expect(ok).toBe(true);
    expect(responderSolicitudModificacion).toHaveBeenCalledWith(1, "Aprobada");
    expect(obtenerSolicitudesModificacionGuia).toHaveBeenCalledTimes(2);
    expect(result.current.requests).toEqual([
      { modificacionID: 1, estado: "Aprobada" },
    ]);
    expect(result.current.respondingId).toBeNull();
  });

  it("expone el error al responder", async () => {
    obtenerSolicitudesModificacionGuia.mockResolvedValue([]);
    responderSolicitudModificacion.mockRejectedValue(new Error("no")); 

    const { result } = renderHook(() => useGuideModificationRequests());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.respondToRequest(1, "Rechazada");
    });

    expect(ok).toBe(false);
    expect(result.current.error).toBe("no");
    expect(result.current.respondingId).toBeNull();
  });

  it("expone el error de refresh", async () => {
    obtenerSolicitudesModificacionGuia
      .mockResolvedValueOnce([])
      .mockRejectedValueOnce(new Error("sin conexión"));

    const { result } = renderHook(() => useGuideModificationRequests());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.refresh();
    });

    expect(ok).toBe(false);
    expect(result.current.error).toBe("sin conexión");
  });
});
