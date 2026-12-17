import { beforeEach, describe, expect, it, vi } from "vitest";

import {
  crearParada,
  eliminarParada,
  getParadas,
} from "./paradasService";
import { apiFetch } from "./api";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
});

describe("paradasService", () => {
  it("obtiene todas las paradas", async () => {
    apiFetch.mockResolvedValue([{ paradaID: 1 }]);

    await expect(getParadas()).resolves.toEqual([{ paradaID: 1 }]);
    expect(apiFetch).toHaveBeenCalledWith("/Paradas");
  });

  it("crea una parada con el cuerpo recibido", async () => {
    const dto = { Nombre: "Museo", Latitud: 1, Longitud: 2 };
    apiFetch.mockResolvedValue({ mensaje: "ok" });

    await crearParada(dto);

    expect(apiFetch).toHaveBeenCalledWith("/Paradas", {
      method: "POST",
      body: dto,
    });
  });

  it("elimina una parada por su identificador", async () => {
    apiFetch.mockResolvedValue(null);

    await eliminarParada(9);

    expect(apiFetch).toHaveBeenCalledWith("/Paradas/9", {
      method: "DELETE",
    });
  });
});
