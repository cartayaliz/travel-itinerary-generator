import { act, renderHook, waitFor } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { useModificationRequest } from "./useModificationRequest";
import {
  obtenerMisItinerarios,
  obtenerMisSolicitudes,
  solicitarModificacion,
} from "../../services/turistaService";

vi.mock("../../services/turistaService", () => ({
  obtenerMisItinerarios: vi.fn(),
  obtenerMisSolicitudes: vi.fn(),
  solicitarModificacion: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(obtenerMisItinerarios).mockReset();
  vi.mocked(obtenerMisSolicitudes).mockReset();
  vi.mocked(solicitarModificacion).mockReset();

  vi.mocked(obtenerMisItinerarios).mockResolvedValue([{ itinerarioID: 1 }]);
  vi.mocked(obtenerMisSolicitudes).mockResolvedValue([{ modificacionID: 1 }]);
});

describe("useModificationRequest", () => {
  it("carga itinerarios y solicitudes", async () => {
    const { result } = renderHook(() => useModificationRequest());

    expect(result.current.loading).toBe(true);
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.itineraries).toEqual([{ itinerarioID: 1 }]);
    expect(result.current.requests).toEqual([{ modificacionID: 1 }]);
    expect(result.current.error).toBe("");
  });

  it("normaliza respuestas que no son listas", async () => {
    vi.mocked(obtenerMisItinerarios).mockResolvedValue({ items: [] });
    vi.mocked(obtenerMisSolicitudes).mockResolvedValue(null);

    const { result } = renderHook(() => useModificationRequest());
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.itineraries).toEqual([]);
    expect(result.current.requests).toEqual([]);
  });

  it("expone el error de carga y su fallback", async () => {
    vi.mocked(obtenerMisItinerarios).mockRejectedValue(new Error("boom"));

    const { result } = renderHook(() => useModificationRequest());
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("boom");

    vi.mocked(obtenerMisItinerarios).mockRejectedValue({});
    const second = renderHook(() => useModificationRequest());
    await waitFor(() => expect(second.result.current.loading).toBe(false));

    expect(second.result.current.error).toBe("Could not load your requests.");
  });

  it("valida el itinerario y el motivo antes de enviar", async () => {
    const { result } = renderHook(() => useModificationRequest());
    await waitFor(() => expect(result.current.loading).toBe(false));

    await act(async () => {
      await result.current.submitRequest();
    });
    expect(result.current.error).toBe(
      "Please select the itinerary you want to change."
    );

    act(() => {
      result.current.changeItinerary("5");
    });
    expect(result.current.error).toBe("");

    await act(async () => {
      await result.current.submitRequest();
    });
    expect(result.current.error).toBe(
      "Please explain why you want to change this itinerary."
    );
    expect(solicitarModificacion).not.toHaveBeenCalled();
  });

  it("envía la solicitud, limpia el formulario y recarga", async () => {
    vi.mocked(solicitarModificacion).mockResolvedValue({});
    const { result } = renderHook(() => useModificationRequest());
    await waitFor(() => expect(result.current.loading).toBe(false));

    act(() => {
      result.current.changeItinerary("5");
      result.current.changeReason("  Quiero cambiar la fecha  ");
    });

    await act(async () => {
      await result.current.submitRequest();
    });

    expect(solicitarModificacion).toHaveBeenCalledWith({
      itinerarioID: 5,
      motivo: "Quiero cambiar la fecha",
    });
    expect(result.current.itineraryID).toBe("");
    expect(result.current.reason).toBe("");
    expect(result.current.success).toBe(
      "Your request has been sent to your guide."
    );
    expect(result.current.submitting).toBe(false);
    expect(obtenerMisItinerarios).toHaveBeenCalledTimes(2);
  });

  it("avisa si la solicitud se envía pero no se puede refrescar", async () => {
    vi.mocked(solicitarModificacion).mockResolvedValue({});
    vi.mocked(obtenerMisItinerarios)
      .mockResolvedValueOnce([{ itinerarioID: 1 }])
      .mockRejectedValueOnce(new Error("refresh"));

    const { result } = renderHook(() => useModificationRequest());
    await waitFor(() => expect(result.current.loading).toBe(false));

    act(() => {
      result.current.changeItinerary("5");
      result.current.changeReason("Motivo");
    });

    await act(async () => {
      await result.current.submitRequest();
    });

    expect(result.current.success).toBe(
      "Your request was sent, but the history could not be refreshed."
    );
  });

  it("expone el error al enviar y su fallback", async () => {
    vi.mocked(solicitarModificacion).mockRejectedValue(new Error("no se pudo"));
    const { result } = renderHook(() => useModificationRequest());
    await waitFor(() => expect(result.current.loading).toBe(false));

    act(() => {
      result.current.changeItinerary("5");
      result.current.changeReason("Motivo");
    });

    await act(async () => {
      await result.current.submitRequest();
    });
    expect(result.current.error).toBe("no se pudo");

    vi.mocked(solicitarModificacion).mockRejectedValue({});
    await act(async () => {
      await result.current.submitRequest();
    });
    expect(result.current.error).toBe("Could not send the request.");
  });

  it("limpia mensajes al cambiar de motivo", async () => {
    const { result } = renderHook(() => useModificationRequest());
    await waitFor(() => expect(result.current.loading).toBe(false));

    await act(async () => {
      await result.current.submitRequest();
    });
    expect(result.current.error).not.toBe("");

    act(() => {
      result.current.changeReason("algo");
    });
    expect(result.current.error).toBe("");
  });
});
