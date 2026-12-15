import { beforeEach, describe, expect, it, vi } from "vitest";

import {
  obtenerSolicitudesModificacionGuia,
  responderSolicitudModificacion,
} from "./modificacionesService";
import { apiFetch } from "./api";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
});

describe("obtenerSolicitudesModificacionGuia", () => {
  it("devuelve la lista del backend", async () => {
    apiFetch.mockResolvedValue([{ modificacionID: 1 }]);

    await expect(obtenerSolicitudesModificacionGuia()).resolves.toEqual([
      { modificacionID: 1 },
    ]);
    expect(apiFetch).toHaveBeenCalledWith("/Modificaciones/mis-solicitudes-guia");
  });

  it("usa una lista vacía cuando el backend responde null", async () => {
    apiFetch.mockResolvedValue(null);

    await expect(obtenerSolicitudesModificacionGuia()).resolves.toEqual([]);
  });
});

describe("responderSolicitudModificacion", () => {
  it("envía el estado al endpoint correcto", async () => {
    apiFetch.mockResolvedValue(null);

    await responderSolicitudModificacion("7", 2);

    expect(apiFetch).toHaveBeenCalledWith("/Modificaciones/7/responder", {
      method: "PUT",
      body: { estado: 2 },
    });
  });

  it.each([0, -1, "abc"])(
    "rechaza el identificador inválido %s sin llamar al API",
    async (id) => {
      await expect(responderSolicitudModificacion(id, 2)).rejects.toThrow(
        "El identificador de la solicitud no es válido."
      );
      expect(apiFetch).not.toHaveBeenCalled();
    }
  );

  it.each([1, 0, "2", null])(
    "rechaza el estado inválido %s sin llamar al API",
    async (estado) => {
      await expect(responderSolicitudModificacion(7, estado)).rejects.toThrow(
        "El estado debe ser Aprobada o Rechazada."
      );
      expect(apiFetch).not.toHaveBeenCalled();
    }
  );
});
