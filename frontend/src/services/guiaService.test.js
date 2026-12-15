import { beforeEach, describe, expect, it, vi } from "vitest";

import {
  autorizarPaquetesAGuia,
  obtenerPaquetesAutorizadosGuia,
  obtenerTodosLosGuias,
} from "./guiaService";
import { apiFetch } from "./api";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
});

describe("obtenerTodosLosGuias", () => {
  it("consulta la lista de guías", async () => {
    apiFetch.mockResolvedValue([{ guiaID: 1 }]);

    await expect(obtenerTodosLosGuias()).resolves.toEqual([{ guiaID: 1 }]);
    expect(apiFetch).toHaveBeenCalledWith("/Guias");
  });
});

describe("autorizarPaquetesAGuia", () => {
  it("envía los paquetes con la forma que espera el backend", async () => {
    apiFetch.mockResolvedValue({ mensaje: "ok" });

    await autorizarPaquetesAGuia(3, ["1", 2]);

    expect(apiFetch).toHaveBeenCalledWith("/Guias/3/paquetes-autorizados", {
      method: "POST",
      body: [{ PaqueteID: 1 }, { PaqueteID: 2 }],
    });
  });
});

describe("obtenerPaquetesAutorizadosGuia", () => {
  it("consulta los paquetes del guía indicado", async () => {
    apiFetch.mockResolvedValue([]);

    await obtenerPaquetesAutorizadosGuia("4");

    expect(apiFetch).toHaveBeenCalledWith("/Guias/4/paquetes-autorizados", {
      method: "GET",
    });
  });

  it.each([0, -1, "abc", null])(
    "rechaza el identificador inválido %s sin llamar al API",
    async (id) => {
      await expect(obtenerPaquetesAutorizadosGuia(id)).rejects.toThrow(
        "El identificador del guía no es válido."
      );
      expect(apiFetch).not.toHaveBeenCalled();
    }
  );
});
