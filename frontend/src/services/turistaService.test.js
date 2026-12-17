import { beforeEach, describe, expect, it, vi } from "vitest";

import {
  esVisitaCompletada,
  obtenerMisItinerarios,
  obtenerMisSolicitudes,
  obtenerMisValoraciones,
  obtenerMisVisitas,
  solicitarModificacion,
  valorarVisita,
} from "./turistaService";
import { apiFetch } from "./api";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
});

describe("esVisitaCompletada", () => {
  it.each([
    [{ estado: 1 }, true],
    [{ estado: "Completada" }, true],
    [{ estado: "completada" }, true],
    [{ estado: 2 }, false],
    [{ estado: "Abandonada" }, false],
    [{}, false],
  ])("interpreta %o como %s", (visita, expected) => {
    expect(esVisitaCompletada(visita)).toBe(expected);
  });
});

describe("obtenerMisItinerarios", () => {
  it("consulta los itinerarios del turista", async () => {
    apiFetch.mockResolvedValue([{ itinerarioID: 1 }]);

    await expect(obtenerMisItinerarios()).resolves.toEqual([
      { itinerarioID: 1 },
    ]);
    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/mis-itinerarios", {});
  });

  it("devuelve lista vacía cuando el backend responde null", async () => {
    apiFetch.mockResolvedValue(null);

    await expect(obtenerMisItinerarios()).resolves.toEqual([]);
  });
});

describe("obtenerMisVisitas", () => {
  it("consulta las visitas y normaliza null", async () => {
    apiFetch.mockResolvedValue([{ visitaID: 1 }]);

    await expect(obtenerMisVisitas()).resolves.toEqual([{ visitaID: 1 }]);
    expect(apiFetch).toHaveBeenCalledWith("/Visitas/mis-visitas", {});

    apiFetch.mockResolvedValue(null);
    await expect(obtenerMisVisitas()).resolves.toEqual([]);
  });
});

describe("obtenerMisValoraciones", () => {
  it("consulta las valoraciones y normaliza null", async () => {
    apiFetch.mockResolvedValue([{ valoracionID: 1 }]);

    await expect(obtenerMisValoraciones()).resolves.toEqual([
      { valoracionID: 1 },
    ]);
    expect(apiFetch).toHaveBeenCalledWith("/Valoraciones/mis-valoraciones", {});

    apiFetch.mockResolvedValue(null);
    await expect(obtenerMisValoraciones()).resolves.toEqual([]);
  });
});

describe("valorarVisita", () => {
  it("envía la valoración con el body esperado", async () => {
    apiFetch.mockResolvedValue({ mensaje: "ok" });

    await valorarVisita({
      visitaID: 3,
      puntuacion: 5,
      comentario: "Excelente",
    });

    expect(apiFetch).toHaveBeenCalledWith("/Valoraciones/valorar", {
      method: "POST",
      body: {
        visitaID: 3,
        itinerarioID: null,
        puntuacion: 5,
        comentario: "Excelente",
      },
    });
  });
});

describe("obtenerMisSolicitudes", () => {
  it("consulta las solicitudes y normaliza null", async () => {
    apiFetch.mockResolvedValue([{ modificacionID: 1 }]);

    await expect(obtenerMisSolicitudes()).resolves.toEqual([
      { modificacionID: 1 },
    ]);
    expect(apiFetch).toHaveBeenCalledWith("/Modificaciones/mis-solicitudes", {});

    apiFetch.mockResolvedValue(null);
    await expect(obtenerMisSolicitudes()).resolves.toEqual([]);
  });
});

describe("solicitarModificacion", () => {
  it("envía la solicitud con el body esperado", async () => {
    apiFetch.mockResolvedValue({ mensaje: "ok" });

    await solicitarModificacion({ itinerarioID: 5, motivo: "Cambio" });

    expect(apiFetch).toHaveBeenCalledWith("/Modificaciones/solicitar", {
      method: "POST",
      body: {
        itinerarioID: 5,
        motivo: "Cambio",
        guiaID: null,
      },
    });
  });
});

describe("mapeo de errores", () => {
  it("explica el 401", async () => {
    apiFetch.mockRejectedValue(
      Object.assign(new Error("original"), { status: 401 })
    );

    await expect(obtenerMisVisitas()).rejects.toThrow(
      "Tu sesión ha expirado. Inicia sesión nuevamente."
    );
  });

  it("explica el 403", async () => {
    apiFetch.mockRejectedValue(
      Object.assign(new Error("original"), { status: 403 })
    );

    await expect(obtenerMisVisitas()).rejects.toThrow(
      "No tienes permisos para realizar esta acción."
    );
  });

  it("deja pasar otros errores sin cambios", async () => {
    apiFetch.mockRejectedValue(
      Object.assign(new Error("fallo de red"), { status: 500 })
    );

    await expect(obtenerMisVisitas()).rejects.toThrow("fallo de red");
  });
});
