import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";

import {
  ESTADO_VALIDACION,
  obtenerItinerariosParaValidar,
  validarItinerarioComoJefe,
} from "./validacionesService";
import { apiFetch } from "./api";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
  vi.useFakeTimers();
  vi.setSystemTime(new Date("2026-03-05T10:00:00Z"));
});

afterEach(() => {
  vi.useRealTimers();
});

describe("ESTADO_VALIDACION", () => {
  it("coincide con los valores del backend", () => {
    expect(ESTADO_VALIDACION).toEqual({
      Aprobado: 1,
      Rechazado: 2,
      RequiereAjustes: 3,
    });
  });
});

describe("obtenerItinerariosParaValidar", () => {
  it("consulta el endpoint y normaliza los campos del backend", async () => {
    apiFetch.mockResolvedValue([
      {
        itinerarioID: 7,
        nombre: "Ruta Norte",
        GuiaID: "4",
        NombreGuia: "Ana",
        estado: "EnRevision",
        Observaciones: "ok",
        FechaCreacion: "2026-01-01",
        fueEditadoPorGuia: true,
      },
    ]);

    const result = await obtenerItinerariosParaValidar();

    expect(apiFetch).toHaveBeenCalledWith("/Validaciones/itinerarios-para-validar");
    expect(result).toEqual([
      {
        id: 7,
        name: "Ruta Norte",
        guiaID: 4,
        guide: "Ana",
        status: "EnRevision",
        observaciones: "ok",
        fechaCreacion: "2026-01-01",
        fueEditadoPorGuia: true,
      },
    ]);
  });

  it("usa valores por defecto y el nombre del guía cuando faltan datos", async () => {
    apiFetch.mockResolvedValue([
      {
        ItinerarioID: 8,
        Nombre: "Ruta Sur",
        GuiaID: 5,
        Estado: "Aprobado",
      },
    ]);

    const result = await obtenerItinerariosParaValidar();

    expect(result).toEqual([
      {
        id: 8,
        name: "Ruta Sur",
        guiaID: 5,
        guide: "Guía #5",
        status: "Aprobado",
        observaciones: "",
        fechaCreacion: undefined,
        fueEditadoPorGuia: false,
      },
    ]);
  });

  it("rechaza respuestas que no son una lista", async () => {
    apiFetch.mockResolvedValue({ itinerarios: [] });

    await expect(obtenerItinerariosParaValidar()).rejects.toThrow(
      "La respuesta del servidor no es válida."
    );
  });
});

describe("validarItinerarioComoJefe", () => {
  it("envía la validación con argumentos posicionales y limpia observaciones", async () => {
    apiFetch.mockResolvedValue({ validado: true });

    const result = await validarItinerarioComoJefe(
      12,
      ESTADO_VALIDACION.Aprobado,
      "  todo bien  "
    );

    expect(apiFetch).toHaveBeenCalledWith("/Validaciones/validar", {
      method: "POST",
      body: {
        Estado: 1,
        FechaValidacion: "2026-03-05T10:00:00.000Z",
        Observaciones: "todo bien",
        ItinerarioID: 12,
      },
    });
    expect(result).toEqual({ validado: true });
  });

  it("usa la observación por defecto y convierte el id a número", async () => {
    apiFetch.mockResolvedValue({});

    await validarItinerarioComoJefe(
      "15",
      ESTADO_VALIDACION.RequiereAjustes,
      "   "
    );

    expect(apiFetch).toHaveBeenCalledWith("/Validaciones/validar", {
      method: "POST",
      body: {
        Estado: 3,
        FechaValidacion: "2026-03-05T10:00:00.000Z",
        Observaciones:
          "Validado desde el panel de Jefe de Operaciones.",
        ItinerarioID: 15,
      },
    });
  });

  it("propaga el error del API", async () => {
    apiFetch.mockRejectedValue(new Error("boom"));

    await expect(
      validarItinerarioComoJefe(1, ESTADO_VALIDACION.Rechazado)
    ).rejects.toThrow("boom");
  });
});
