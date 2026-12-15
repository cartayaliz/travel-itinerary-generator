import { beforeEach, describe, expect, it, vi } from "vitest";

import { crearPaquete, obtenerTodosLosPaquetes } from "./paqueteService";
import { apiFetch } from "./api";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
});

describe("crearPaquete", () => {
  it("envía el nuevo paquete al backend", async () => {
    apiFetch.mockResolvedValue({ mensaje: "ok" });

    await crearPaquete({ Nombre: "Habana", Destino: "Cuba" });

    expect(apiFetch).toHaveBeenCalledWith("/Paquetes", {
      method: "POST",
      body: { Nombre: "Habana", Destino: "Cuba" },
    });
  });
});

describe("obtenerTodosLosPaquetes", () => {
  it("consulta la lista de paquetes", async () => {
    apiFetch.mockResolvedValue([{ paqueteID: 1 }]);

    await expect(obtenerTodosLosPaquetes()).resolves.toEqual([
      { paqueteID: 1 },
    ]);
    expect(apiFetch).toHaveBeenCalledWith("/Paquetes");
  });
});
