import { act, renderHook, waitFor } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { useTouristReviews } from "./useTouristReviews";
import {
  esVisitaCompletada,
  obtenerMisItinerarios,
  obtenerMisValoraciones,
  obtenerMisVisitas,
  valorarVisita,
} from "../../services/turistaService";

vi.mock("../../services/turistaService", () => ({
  obtenerMisVisitas: vi.fn(),
  obtenerMisValoraciones: vi.fn(),
  obtenerMisItinerarios: vi.fn(),
  esVisitaCompletada: vi.fn(),
  valorarVisita: vi.fn(),
}));

const ITINERARIES = [
  {
    itinerarioID: 1,
    paradas: [
      { parada: { paradaID: 10, nombre: "Museo" } },
      { parada: { paradaID: 11 } },
    ],
  },
];

beforeEach(() => {
  vi.mocked(obtenerMisVisitas).mockReset();
  vi.mocked(obtenerMisValoraciones).mockReset();
  vi.mocked(obtenerMisItinerarios).mockReset();
  vi.mocked(esVisitaCompletada).mockReset();
  vi.mocked(valorarVisita).mockReset();

  vi.mocked(obtenerMisVisitas).mockResolvedValue([
    { visitaID: 1, paradaID: 10, fecha: "2026-01-01T00:00:00" },
    { visitaID: 2, paradaID: 11, fecha: "2026-02-01T00:00:00" },
    { visitaID: 3, paradaID: 10, fecha: "2026-03-01T00:00:00" },
  ]);
  vi.mocked(obtenerMisValoraciones).mockResolvedValue([
    { valoracionID: 1, visitaID: 1 },
  ]);
  vi.mocked(obtenerMisItinerarios).mockResolvedValue(ITINERARIES);
  vi.mocked(esVisitaCompletada).mockImplementation(
    (visit) => visit.visitaID !== 3
  );
});

describe("useTouristReviews", () => {
  it("carga solo visitas completadas y arma las opciones", async () => {
    const { result } = renderHook(() => useTouristReviews());

    expect(result.current.loading).toBe(true);
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.visits).toHaveLength(2);
    expect(result.current.reviews).toEqual([{ valoracionID: 1, visitaID: 1 }]);

    const options = result.current.visitOptions;
    expect(options[0]).toEqual({ value: "", label: "-- Select a visit --" });
    expect(options[1].value).toBe("1");
    expect(options[1].label).toContain("Museo");
    expect(options[1].label).toContain("(already reviewed, will be updated)");
    expect(options[2].label).toContain("Stop #11");
  });

  it("usa Stop #id cuando falta el nombre de la parada", async () => {
    vi.mocked(obtenerMisItinerarios).mockResolvedValue([]);

    const { result } = renderHook(() => useTouristReviews());
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.visitOptions[1].label).toContain("Stop #10");
  });

  it("normaliza respuestas que no son listas", async () => {
    vi.mocked(obtenerMisVisitas).mockResolvedValue(null);
    vi.mocked(obtenerMisValoraciones).mockResolvedValue({ items: [] });
    vi.mocked(obtenerMisItinerarios).mockResolvedValue(null);

    const { result } = renderHook(() => useTouristReviews());
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.visits).toEqual([]);
    expect(result.current.reviews).toEqual([]);
    expect(result.current.visitOptions).toHaveLength(1);
  });

  it("expone el error de carga y su fallback", async () => {
    vi.mocked(obtenerMisVisitas).mockRejectedValue(new Error("boom"));

    const { result } = renderHook(() => useTouristReviews());
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("boom");

    vi.mocked(obtenerMisVisitas).mockRejectedValue({});
    const second = renderHook(() => useTouristReviews());
    await waitFor(() => expect(second.result.current.loading).toBe(false));

    expect(second.result.current.error).toBe("Could not load your reviews.");
  });

  it("valida la visita, el comentario y la puntuación", async () => {
    const { result } = renderHook(() => useTouristReviews());
    await waitFor(() => expect(result.current.loading).toBe(false));

    await act(async () => {
      await result.current.submitReview();
    });
    expect(result.current.error).toBe("Please select the visit you want to review.");

    act(() => {
      result.current.changeVisit("1");
    });
    expect(result.current.error).toBe("");

    await act(async () => {
      await result.current.submitReview();
    });
    expect(result.current.error).toBe(
      "Please write a comment before submitting."
    );

    act(() => {
      result.current.changeComment("Buenísimo");
      result.current.changeRating("9");
    });

    await act(async () => {
      await result.current.submitReview();
    });
    expect(result.current.error).toBe("Please select a valid rating.");
    expect(valorarVisita).not.toHaveBeenCalled();
  });

  it("envía la valoración, limpia el formulario y recarga", async () => {
    vi.mocked(valorarVisita).mockResolvedValue({});

    const { result } = renderHook(() => useTouristReviews());
    await waitFor(() => expect(result.current.loading).toBe(false));

    act(() => {
      result.current.changeVisit("2");
      result.current.changeRating("4");
      result.current.changeComment("  Muy bueno  ");
    });

    await act(async () => {
      await result.current.submitReview();
    });

    expect(valorarVisita).toHaveBeenCalledWith({
      visitaID: 2,
      puntuacion: 4,
      comentario: "Muy bueno",
    });
    expect(result.current.visitID).toBe("");
    expect(result.current.rating).toBe("5");
    expect(result.current.comment).toBe("");
    expect(result.current.success).toBe(
      "Thank you! Your review has been submitted."
    );
    expect(result.current.submitting).toBe(false);
    expect(obtenerMisVisitas).toHaveBeenCalledTimes(2);
  });

  it("avisa si la valoración se envía pero no se puede refrescar", async () => {
    vi.mocked(valorarVisita).mockResolvedValue({});
    vi.mocked(obtenerMisVisitas)
      .mockResolvedValueOnce([{ visitaID: 1, paradaID: 10 }])
      .mockRejectedValueOnce(new Error("refresh"));

    const { result } = renderHook(() => useTouristReviews());
    await waitFor(() => expect(result.current.loading).toBe(false));

    act(() => {
      result.current.changeVisit("1");
      result.current.changeComment("Ok");
    });

    await act(async () => {
      await result.current.submitReview();
    });

    expect(result.current.success).toBe(
      "Your review was submitted, but the history could not be refreshed."
    );
  });

  it("expone el error al enviar y su fallback", async () => {
    vi.mocked(valorarVisita).mockRejectedValue(new Error("no se pudo"));

    const { result } = renderHook(() => useTouristReviews());
    await waitFor(() => expect(result.current.loading).toBe(false));

    act(() => {
      result.current.changeVisit("1");
      result.current.changeComment("Ok");
    });

    await act(async () => {
      await result.current.submitReview();
    });
    expect(result.current.error).toBe("no se pudo");

    vi.mocked(valorarVisita).mockRejectedValue({});
    await act(async () => {
      await result.current.submitReview();
    });
    expect(result.current.error).toBe("Could not submit your review.");
  });

  it("limpia los mensajes al cambiar de selección", async () => {
    const { result } = renderHook(() => useTouristReviews());
    await waitFor(() => expect(result.current.loading).toBe(false));

    await act(async () => {
      await result.current.submitReview();
    });
    expect(result.current.error).not.toBe("");

    act(() => {
      result.current.changeRating("3");
    });
    expect(result.current.error).toBe("");
  });
});
