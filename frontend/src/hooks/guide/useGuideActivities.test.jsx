import { act, renderHook, waitFor } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { TIPO_PARADA, useGuideActivities } from "./useGuideActivities";
import {
  crearParada,
  eliminarParada,
  getParadas,
} from "../../services/paradasService";

vi.mock("./useActivityCategories", () => ({
  useActivityCategories: () => ({
    categories: [{ categoriaID: 1, nombre: "Museos" }],
    loading: false,
    error: "",
  }),
}));

vi.mock("../../services/paradasService", () => ({
  crearParada: vi.fn(),
  eliminarParada: vi.fn(),
  getParadas: vi.fn(),
}));

beforeEach(() => {
  vi.resetAllMocks();
  getParadas.mockResolvedValue([]);
});

describe("useGuideActivities", () => {
  it("filtra las paradas del guía y las ordena por hora", async () => {
    sessionStorage.setItem("usuarioID", "3");
    getParadas.mockResolvedValue([
      { paradaID: 1, guiaID: 3, tipoParada: 2, horaInicio: "10:00" },
      { paradaID: 2, GuiaID: "3", TipoParada: "1", HoraInicio: "09:00" },
      { paradaID: 3, guiaID: 4, tipoParada: 2, horaInicio: "08:00" },
      { paradaID: 4, guiaID: 3, tipoParada: 9, horaInicio: "07:00" },
    ]);

    const { result } = renderHook(() => useGuideActivities());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.activities.map((item) => item.paradaID)).toEqual([
      2, 1,
    ]);
    expect(result.current.categories).toEqual([
      { categoriaID: 1, nombre: "Museos" },
    ]);
  });

  it("rechaza respuestas que no son una lista", async () => {
    sessionStorage.setItem("usuarioID", "3");
    getParadas.mockResolvedValue({ items: [] });

    const { result } = renderHook(() => useGuideActivities());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("La respuesta del servidor no es válida.");
  });

  it("exige un guía autenticado", async () => {
    const { result } = renderHook(() => useGuideActivities());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe(
      "No se encontró el ID del guía. Inicia sesión nuevamente."
    );
    expect(getParadas).not.toHaveBeenCalled();
  });

  it("expone el error de carga de paradas", async () => {
    sessionStorage.setItem("usuarioID", "3");
    getParadas.mockRejectedValue(new Error("boom"));

    const { result } = renderHook(() => useGuideActivities());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("boom");
  });

  it("crea una actividad normalizando el payload", async () => {
    sessionStorage.setItem("usuarioID", "3");
    crearParada.mockResolvedValue({});

    const { result } = renderHook(() => useGuideActivities());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.createActivity({
        nombre: "Kayak",
        latitud: "-12.5",
        longitud: "77.1",
        categoriaId: "2",
        tipoActividad: " 1 ",
        nivelEsfuerzo: " Alto ",
        horaInicio: "09:30",
        duracionMinutos: "45",
      });
    });

    expect(ok).toBe(true);
    expect(crearParada).toHaveBeenCalledWith({
      Nombre: "Kayak",
      Latitud: -12.5,
      Longitud: 77.1,
      CategoriaID: 2,
      TipoParada: TIPO_PARADA.ACTIVIDAD,
      HorarioApertura: null,
      HorarioCierre: null,
      TipoActividad: "1",
      NivelEsfuerzo: "Alto",
      HoraInicio: "09:30:00",
      DuracionMinutos: 45,
      GuiaID: 3,
    });
    expect(result.current.success).toBe("Activity created successfully!");
  });

  it("crea una atracción normalizando los horarios", async () => {
    sessionStorage.setItem("usuarioID", "3");
    crearParada.mockResolvedValue({});

    const { result } = renderHook(() => useGuideActivities());
    await waitFor(() => expect(result.current.loading).toBe(false));

    await act(async () => {
      await result.current.createAttraction({
        nombre: "Museo",
        latitud: 1,
        longitud: 2,
        categoriaId: 1,
        horarioApertura: "08:00",
        horarioCierre: "18:00:00",
      });
    });

    expect(crearParada).toHaveBeenCalledWith({
      Nombre: "Museo",
      Latitud: 1,
      Longitud: 2,
      CategoriaID: 1,
      TipoParada: TIPO_PARADA.ATRACCION,
      HorarioApertura: "08:00:00",
      HorarioCierre: "18:00:00",
      TipoActividad: null,
      NivelEsfuerzo: null,
      HoraInicio: null,
      DuracionMinutos: null,
      GuiaID: 3,
    });
    expect(result.current.success).toBe("Attraction created successfully!");
  });

  it("avisa si crea la parada pero no puede refrescar la lista", async () => {
    sessionStorage.setItem("usuarioID", "3");
    crearParada.mockResolvedValue({});
    getParadas
      .mockResolvedValueOnce([])
      .mockRejectedValueOnce(new Error("refresh"));

    const { result } = renderHook(() => useGuideActivities());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.createActivity({ nombre: "Kayak" });
    });

    expect(ok).toBe(true);
    expect(result.current.success).toBe(
      "Activity created, but the list could not be refreshed."
    );
  });

  it("usa el mensaje de error por defecto al crear", async () => {
    sessionStorage.setItem("usuarioID", "3");
    crearParada.mockRejectedValue({});

    const { result } = renderHook(() => useGuideActivities());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.createActivity({ nombre: "Kayak" });
    });

    expect(ok).toBe(false);
    expect(result.current.error).toBe("Could not create activity.");
  });

  it("elimina una parada y refresca la lista", async () => {
    sessionStorage.setItem("usuarioID", "3");
    eliminarParada.mockResolvedValue({});

    const { result } = renderHook(() => useGuideActivities());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.deleteActivity(5);
    });

    expect(ok).toBe(true);
    expect(eliminarParada).toHaveBeenCalledWith(5);
    expect(result.current.success).toBe("Item deleted successfully!");
    expect(result.current.deletingId).toBeNull();
  });

  it("avisa si elimina pero no puede refrescar", async () => {
    sessionStorage.setItem("usuarioID", "3");
    eliminarParada.mockResolvedValue({});
    getParadas
      .mockResolvedValueOnce([])
      .mockRejectedValueOnce(new Error("refresh"));

    const { result } = renderHook(() => useGuideActivities());
    await waitFor(() => expect(result.current.loading).toBe(false));

    await act(async () => {
      await result.current.deleteActivity(5);
    });

    expect(result.current.success).toBe(
      "Item deleted, but the list could not be refreshed."
    );
  });

  it("expone el error al eliminar", async () => {
    sessionStorage.setItem("usuarioID", "3");
    eliminarParada.mockRejectedValue(new Error("no se pudo"));

    const { result } = renderHook(() => useGuideActivities());
    await waitFor(() => expect(result.current.loading).toBe(false));

    let ok;
    await act(async () => {
      ok = await result.current.deleteActivity(5);
    });

    expect(ok).toBe(false);
    expect(result.current.error).toBe("no se pudo");
    expect(result.current.deletingId).toBeNull();
  });
});
