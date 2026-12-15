import { beforeEach, describe, expect, it, vi } from "vitest";

import {
  actualizarItinerario,
  reemplazarParadasItinerario,
} from "./guideItineraryEditService";
import { apiFetch } from "./api";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
});

describe("actualizarItinerario", () => {
  it("actualiza el itinerario con el dto recibido", async () => {
    const dto = { Nombre: "Ruta Sur" };
    apiFetch.mockResolvedValue(null);

    await actualizarItinerario("5", dto);

    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/5", {
      method: "PUT",
      body: dto,
    });
  });

  it("rechaza identificadores inválidos sin llamar al API", async () => {
    await expect(actualizarItinerario(0, {})).rejects.toThrow(
      "El identificador del itinerario no es válido."
    );
    expect(apiFetch).not.toHaveBeenCalled();
  });
});

describe("reemplazarParadasItinerario", () => {
  it("reemplaza las paradas conservando el orden enviado", async () => {
    const paradas = [
      { ParadaID: 1, Orden: 1 },
      { ParadaID: 2, Orden: 2 },
    ];
    apiFetch.mockResolvedValue({ mensaje: "ok" });

    await reemplazarParadasItinerario(5, paradas);

    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/5/paradas", {
      method: "POST",
      body: paradas,
    });
  });

  it("permite enviar una lista vacía para quitar todas las paradas", async () => {
    apiFetch.mockResolvedValue({ mensaje: "ok" });

    await reemplazarParadasItinerario(5, []);

    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/5/paradas", {
      method: "POST",
      body: [],
    });
  });

  it("rechaza una lista que no es un arreglo", async () => {
    await expect(reemplazarParadasItinerario(5, null)).rejects.toThrow(
      "La lista de paradas no es válida."
    );
    expect(apiFetch).not.toHaveBeenCalled();
  });

  it("rechaza identificadores inválidos sin llamar al API", async () => {
    await expect(reemplazarParadasItinerario("abc", [])).rejects.toThrow(
      "El identificador del itinerario no es válido."
    );
    expect(apiFetch).not.toHaveBeenCalled();
  });
});
