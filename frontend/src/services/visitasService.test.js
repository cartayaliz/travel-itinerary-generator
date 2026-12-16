import { beforeEach, describe, expect, it, vi } from "vitest";

import {
  obtenerVisitasGuia,
  registrarVisita,
} from "./visitasService";
import { apiFetch } from "./api";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
});

describe("obtenerVisitasGuia", () => {
  it("consulta las visitas del guía", async () => {
    apiFetch.mockResolvedValue([{ visitaID: 1 }]);

    await expect(obtenerVisitasGuia()).resolves.toEqual([{ visitaID: 1 }]);
    expect(apiFetch).toHaveBeenCalledWith("/Visitas/mis-itinerarios-guia");
  });

  it("usa una lista vacía cuando el backend responde null", async () => {
    apiFetch.mockResolvedValue(null);

    await expect(obtenerVisitasGuia()).resolves.toEqual([]);
  });
});

describe("registrarVisita", () => {
  it("envía la visita con estado completado", async () => {
    apiFetch.mockResolvedValue({ mensaje: "ok" });

    await registrarVisita({ itinerarioID: 1, userName: "turista2", paradaID: 3 });

    expect(apiFetch).toHaveBeenCalledWith("/Visitas/registrar", {
      method: "POST",
      body: {
        itinerarioID: 1,
        userName: "turista2",
        paradaID: 3,
        estado: 1,
      },
    });
  });
});
