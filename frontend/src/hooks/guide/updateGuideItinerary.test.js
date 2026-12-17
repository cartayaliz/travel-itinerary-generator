import { beforeEach, describe, expect, it, vi } from "vitest";

import {
  buildItineraryUpdateDto,
  updateGuideItineraryRequest,
} from "./updateGuideItinerary";
import {
  actualizarItinerario,
  reemplazarParadasItinerario,
} from "../../services/guideItineraryEditService";

vi.mock("../../services/guideItineraryEditService", () => ({
  actualizarItinerario: vi.fn(),
  reemplazarParadasItinerario: vi.fn(),
}));

const baseItinerary = {
  itinerarioID: 5,
  nombre: "Ruta Norte",
  guiaID: 3,
  origen: 2,
  cantidadActividades: 4,
  proporcionVisitas: 1,
  proporcionExcursiones: 2,
  proporcionTalleres: 3,
  coberturaCategorias: 80,
};

beforeEach(() => {
  vi.mocked(actualizarItinerario).mockReset();
  vi.mocked(reemplazarParadasItinerario).mockReset();
});

describe("buildItineraryUpdateDto", () => {
  it("construye el DTO completo", () => {
    expect(buildItineraryUpdateDto(baseItinerary)).toEqual({
      Nombre: "Ruta Norte",
      Origen: 2,
      GuiaID: 3,
      CantidadActividades: 4,
      ProporcionVisitas: 1,
      ProporcionExcursiones: 2,
      ProporcionTalleres: 3,
      CoberturaCategorias: 80,
    });
  });

  it("aplica los cambios y normaliza campos vacíos a null", () => {
    const dto = buildItineraryUpdateDto(baseItinerary, {
      nombre: "  Ruta Sur  ",
      cantidadActividades: "6",
      proporcionVisitas: "",
      proporcionExcursiones: null,
      coberturaCategorias: "0",
    });

    expect(dto).toMatchObject({
      Nombre: "Ruta Sur",
      CantidadActividades: 6,
      ProporcionVisitas: null,
      ProporcionExcursiones: null,
      CoberturaCategorias: 0,
    });
  });

  it("usa los campos PascalCase y el guía de la sesión", () => {
    sessionStorage.setItem("usuarioID", "9");

    const dto = buildItineraryUpdateDto({
      Nombre: "Ruta Pascal",
      CantidadActividades: "2",
      CoberturaCategorias: "50",
    });

    expect(dto).toEqual({
      Nombre: "Ruta Pascal",
      Origen: 1,
      GuiaID: 9,
      CantidadActividades: 2,
      ProporcionVisitas: null,
      ProporcionExcursiones: null,
      ProporcionTalleres: null,
      CoberturaCategorias: 50,
    });
  });

  it("exige un nombre", () => {
    expect(() =>
      buildItineraryUpdateDto({ ...baseItinerary, nombre: "   " })
    ).toThrow("El nombre del itinerario es obligatorio.");
  });

  it("exige un guía válido", () => {
    expect(() =>
      buildItineraryUpdateDto({ ...baseItinerary, guiaID: undefined })
    ).toThrow("No se encontró el ID del guía.");
  });

  it("valida la cantidad de actividades", () => {
    expect(() =>
      buildItineraryUpdateDto({ ...baseItinerary, cantidadActividades: 0 })
    ).toThrow("CantidadActividades debe ser mayor que 0.");
    expect(() =>
      buildItineraryUpdateDto({ ...baseItinerary, cantidadActividades: "2.5" })
    ).toThrow("CantidadActividades debe ser un número entero.");
  });

  it("rechaza proporciones negativas", () => {
    expect(() =>
      buildItineraryUpdateDto({ ...baseItinerary, proporcionVisitas: -1 })
    ).toThrow("Las proporciones no pueden ser negativas.");
  });

  it("limita la cobertura de categorías a 0..100", () => {
    expect(() =>
      buildItineraryUpdateDto({ ...baseItinerary, coberturaCategorias: 101 })
    ).toThrow("CoberturaCategorias debe estar entre 0 y 100.");
    expect(() =>
      buildItineraryUpdateDto({
        ...baseItinerary,
        cambios: {},
        coberturaCategorias: -1,
      })
    ).toThrow("CoberturaCategorias debe estar entre 0 y 100.");
  });
});

describe("updateGuideItineraryRequest", () => {
  it("exige un id de itinerario", async () => {
    await expect(
      updateGuideItineraryRequest({ nombre: "Ruta" }, {})
    ).rejects.toThrow("No se encontró el ID del itinerario.");

    expect(actualizarItinerario).not.toHaveBeenCalled();
  });

  it("actualiza y reemplaza las paradas en orden", async () => {
    actualizarItinerario.mockResolvedValue(null);
    reemplazarParadasItinerario.mockResolvedValue({});

    const result = await updateGuideItineraryRequest(baseItinerary, {
      nombre: "Ruta Sur",
      selectedStops: [{ paradaID: 1 }, { ParadaID: 2 }],
    });

    expect(actualizarItinerario).toHaveBeenCalledWith(
      5,
      expect.objectContaining({ Nombre: "Ruta Sur", GuiaID: 3 })
    );
    expect(reemplazarParadasItinerario).toHaveBeenCalledWith(5, [
      { ParadaID: 1, Orden: 1 },
      { ParadaID: 2, Orden: 2 },
    ]);
    expect(result).toEqual({ itinerarioId: 5, hasStopsUpdate: true });
  });

  it("acepta changes.stops como alias", async () => {
    actualizarItinerario.mockResolvedValue(null);
    reemplazarParadasItinerario.mockResolvedValue({});

    await updateGuideItineraryRequest(baseItinerary, {
      stops: [{ id: 4 }],
    });

    expect(reemplazarParadasItinerario).toHaveBeenCalledWith(5, [
      { ParadaID: 4, Orden: 1 },
    ]);
  });

  it("permite vaciar las paradas con una lista vacía", async () => {
    actualizarItinerario.mockResolvedValue(null);
    reemplazarParadasItinerario.mockResolvedValue({});

    const result = await updateGuideItineraryRequest(baseItinerary, {
      selectedStops: [],
    });

    expect(reemplazarParadasItinerario).toHaveBeenCalledWith(5, []);
    expect(result.hasStopsUpdate).toBe(true);
  });

  it("no toca las paradas si no se envían", async () => {
    actualizarItinerario.mockResolvedValue(null);

    const result = await updateGuideItineraryRequest(baseItinerary, {
      nombre: "Ruta Sur",
    });

    expect(reemplazarParadasItinerario).not.toHaveBeenCalled();
    expect(result).toEqual({ itinerarioId: 5, hasStopsUpdate: false });
  });

  it("propaga el error al actualizar", async () => {
    actualizarItinerario.mockRejectedValue(new Error("boom"));

    await expect(
      updateGuideItineraryRequest(baseItinerary, {})
    ).rejects.toThrow("boom");
    expect(reemplazarParadasItinerario).not.toHaveBeenCalled();
  });
});
