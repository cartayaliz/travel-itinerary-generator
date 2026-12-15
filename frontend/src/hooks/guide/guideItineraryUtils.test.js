import { beforeEach, describe, expect, it, vi } from "vitest";

import {
  consultarItinerarios,
  construirParadasDto,
  extractItineraryId,
  getCurrentValue,
  hasOwn,
  normalizarEnteroOpcionalEstricto,
  normalizarParametroEntero,
  readChange,
  resolveCreatedItineraryId,
} from "./guideItineraryUtils";
import { obtenerMisItinerarios } from "../../services/itinerarioService";

vi.mock("../../services/itinerarioService", () => ({
  obtenerMisItinerarios: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(obtenerMisItinerarios).mockReset();
});

describe("consultarItinerarios", () => {
  it("returns the itinerary list", async () => {
    const itineraries = [{ itinerarioID: 1 }];
    obtenerMisItinerarios.mockResolvedValue(itineraries);

    await expect(consultarItinerarios()).resolves.toEqual(itineraries);
  });

  it("rejects a non-array response", async () => {
    obtenerMisItinerarios.mockResolvedValue(null);

    await expect(consultarItinerarios()).rejects.toThrow(
      "La respuesta del servidor no es válida."
    );
  });

  it("propagates service failures", async () => {
    obtenerMisItinerarios.mockRejectedValue(new Error("boom"));

    await expect(consultarItinerarios()).rejects.toThrow("boom");
  });
});

describe("normalizarParametroEntero", () => {
  it("returns null for empty values", () => {
    expect(normalizarParametroEntero("")).toBeNull();
    expect(normalizarParametroEntero(null)).toBeNull();
    expect(normalizarParametroEntero(undefined)).toBeNull();
  });

  it("returns integers", () => {
    expect(normalizarParametroEntero("7")).toBe(7);
    expect(normalizarParametroEntero(7)).toBe(7);
  });

  it("returns null for non-integers", () => {
    expect(normalizarParametroEntero("7.5")).toBeNull();
    expect(normalizarParametroEntero("abc")).toBeNull();
  });
});

describe("extractItineraryId", () => {
  it("reads supported id fields", () => {
    expect(extractItineraryId({ itinerarioID: 1 })).toBe(1);
    expect(extractItineraryId({ ItinerarioID: 2 })).toBe(2);
    expect(extractItineraryId({ itinerarioId: 3 })).toBe(3);
    expect(extractItineraryId({ ItinerarioId: 4 })).toBe(4);
    expect(extractItineraryId({ id: 5 })).toBe(5);
    expect(extractItineraryId({ Id: 6 })).toBe(6);
  });

  it("rejects missing, non-numeric or non-positive ids", () => {
    expect(extractItineraryId({})).toBeNull();
    expect(extractItineraryId(null)).toBeNull();
    expect(extractItineraryId({ id: "abc" })).toBeNull();
    expect(extractItineraryId({ id: 0 })).toBeNull();
    expect(extractItineraryId({ id: -3 })).toBeNull();
  });
});

describe("object helpers", () => {
  it("hasOwn checks own properties", () => {
    expect(hasOwn({ a: 1 }, "a")).toBe(true);
    expect(hasOwn({ a: 1 }, "b")).toBe(false);
    expect(hasOwn(null, "a")).toBe(false);
  });

  it("getCurrentValue returns the first non-empty value", () => {
    expect(getCurrentValue({ a: null, b: "", c: 3 }, ["a", "b", "c"])).toBe(3);
    expect(getCurrentValue(null, ["a"], "fallback")).toBe("fallback");
  });

  it("readChange prefers a defined changed value", () => {
    expect(readChange({ amount: 2 }, "amount", 1)).toBe(2);
    expect(readChange({ amount: undefined }, "amount", 1)).toBe(1);
    expect(readChange({}, "amount", 1)).toBe(1);
  });
});

describe("normalizarEnteroOpcionalEstricto", () => {
  it("returns null for empty values", () => {
    expect(normalizarEnteroOpcionalEstricto("", "Campo")).toBeNull();
    expect(normalizarEnteroOpcionalEstricto(null, "Campo")).toBeNull();
  });

  it("returns integers", () => {
    expect(normalizarEnteroOpcionalEstricto("4", "Campo")).toBe(4);
  });

  it("throws for non-integers", () => {
    expect(() => normalizarEnteroOpcionalEstricto("1.5", "Duración")).toThrow(
      "Duración debe ser un número entero."
    );
  });
});

describe("construirParadasDto", () => {
  it("maps stops to the DTO with a one-based order", () => {
    expect(construirParadasDto([{ paradaID: 5 }, { ParadaID: 9 }])).toEqual([
      { ParadaID: 5, Orden: 1 },
      { ParadaID: 9, Orden: 2 },
    ]);
  });

  it("accepts alternative id fields", () => {
    expect(construirParadasDto([{ paradaId: 3 }, { id: 4 }])).toEqual([
      { ParadaID: 3, Orden: 1 },
      { ParadaID: 4, Orden: 2 },
    ]);
  });

  it("rejects stops without a valid id", () => {
    expect(() => construirParadasDto([{ nombre: "Sin id" }])).toThrow(
      "Una de las paradas no tiene un identificador válido."
    );
    expect(() => construirParadasDto([{ paradaID: "x" }])).toThrow(
      "Una de las paradas no tiene un identificador válido."
    );
  });

  it("rejects duplicated stops", () => {
    expect(() => construirParadasDto([{ paradaID: 1 }, { paradaID: 1 }])).toThrow(
      "No se puede repetir la misma parada en el itinerario."
    );
  });
});

describe("resolveCreatedItineraryId", () => {
  it("returns the id directly from the created itinerary", async () => {
    await expect(
      resolveCreatedItineraryId({ itinerarioID: 42 }, "Ruta", 1)
    ).resolves.toBe(42);
    expect(obtenerMisItinerarios).not.toHaveBeenCalled();
  });

  it("reads the id from a nested data payload", async () => {
    await expect(
      resolveCreatedItineraryId({ data: { id: 7 } }, "Ruta", 1)
    ).resolves.toBe(7);
  });

  it("falls back to finding the itinerary by name and guide", async () => {
    obtenerMisItinerarios.mockResolvedValue([
      { itinerarioID: 1, nombre: "Ruta Centro", guiaID: 1 },
      { itinerarioID: 3, nombre: "Ruta Centro", guiaID: 1 },
      { itinerarioID: 2, nombre: "Ruta Centro", guiaID: 2 },
    ]);

    await expect(
      resolveCreatedItineraryId({}, "ruta centro", 1)
    ).resolves.toBe(3);
  });

  it("returns null when no itinerary matches", async () => {
    obtenerMisItinerarios.mockResolvedValue([
      { itinerarioID: 1, nombre: "Otra", guiaID: 1 },
    ]);

    await expect(resolveCreatedItineraryId({}, "Ruta Centro", 1)).resolves.toBeNull();
  });
});
