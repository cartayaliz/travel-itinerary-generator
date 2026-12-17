import { beforeEach, describe, expect, it, vi } from "vitest";

import { createGuideItineraryRequest } from "./createGuideItinerary";
import {
  asignarParadasAItinerario,
  crearItinerario,
  generarItinerarioAutomatico,
} from "../../services/itinerarioService";
import { resolveCreatedItineraryId } from "./guideItineraryUtils";

vi.mock("../../services/itinerarioService", () => ({
  asignarParadasAItinerario: vi.fn(),
  crearItinerario: vi.fn(),
  generarItinerarioAutomatico: vi.fn(),
}));

vi.mock("./guideItineraryUtils", async (importOriginal) => {
  const actual = await importOriginal();
  return {
    ...actual,
    resolveCreatedItineraryId: vi.fn(),
  };
});

beforeEach(() => {
  vi.mocked(asignarParadasAItinerario).mockReset();
  vi.mocked(crearItinerario).mockReset();
  vi.mocked(generarItinerarioAutomatico).mockReset();
  vi.mocked(resolveCreatedItineraryId).mockReset();
});

describe("createGuideItineraryRequest", () => {
  it("normaliza los parámetros de la generación automática", async () => {
    generarItinerarioAutomatico.mockResolvedValue({});

    await createGuideItineraryRequest(
      {
        mode: "auto",
        cantidadTotal: "5",
        selectedPackageIds: [8],
        nivelEsfuerzoMaximo: "Alto",
        tiposActividadPermitidos: [1, 2],
        coberturaCategoriasMinima: "2",
        horaInicio: "09:00",
        horarioCierre: "17:00",
      },
      3
    );

    expect(generarItinerarioAutomatico).toHaveBeenCalledWith({
      CantidadTotal: 5,
      NivelEsfuerzoMaximo: "Alto",
      TiposActividadPermitidos: [1, 2],
      CoberturaCategoriasMinima: 2,
      GuiaID: 3,
      PaquetesID: [8],
      HoraInicio: "09:00",
      HorarioCierre: "17:00",
    });
    expect(crearItinerario).not.toHaveBeenCalled();
    expect(asignarParadasAItinerario).not.toHaveBeenCalled();
  });

  it("usa valores por defecto en la generación automática", async () => {
    generarItinerarioAutomatico.mockResolvedValue({});

    await createGuideItineraryRequest(
      { mode: "auto", cantidadActividades: 4 },
      9
    );

    expect(generarItinerarioAutomatico).toHaveBeenCalledWith({
      CantidadTotal: 4,
      NivelEsfuerzoMaximo: null,
      TiposActividadPermitidos: [],
      CoberturaCategoriasMinima: 0,
      GuiaID: 9,
      PaquetesID: [],
      HoraInicio: null,
      HorarioCierre: null,
    });
  });

  it("crea un itinerario manual sin paradas", async () => {
    crearItinerario.mockResolvedValue({ itinerarioID: 42 });

    await createGuideItineraryRequest(
      {
        mode: "manual",
        nombre: "Ruta Norte",
        cantidadActividades: "3",
        proporcionVisitas: "1",
        proporcionExcursiones: "2",
        proporcionTalleres: "0",
        coberturaCategorias: "100",
      },
      7
    );

    expect(crearItinerario).toHaveBeenCalledWith({
      nombre: "Ruta Norte",
      origen: 1,
      guiaID: 7,
      cantidadActividades: 3,
      proporcionVisitas: 1,
      proporcionExcursiones: 2,
      proporcionTalleres: 0,
      coberturaCategorias: 100,
    });
    expect(resolveCreatedItineraryId).not.toHaveBeenCalled();
    expect(asignarParadasAItinerario).not.toHaveBeenCalled();
  });

  it("asigna las paradas seleccionadas en orden", async () => {
    crearItinerario.mockResolvedValue({});
    resolveCreatedItineraryId.mockResolvedValue(42);
    asignarParadasAItinerario.mockResolvedValue({});

    await createGuideItineraryRequest(
      {
        mode: "manual",
        nombre: "Ruta Norte",
        selectedStops: [
          { paradaID: 5 },
          { ParadaID: 9 },
          { id: 3 },
        ],
      },
      7
    );

    expect(resolveCreatedItineraryId).toHaveBeenCalledWith({}, "Ruta Norte", 7);
    expect(asignarParadasAItinerario).toHaveBeenCalledWith(42, [
      { ParadaID: 5, Orden: 1 },
      { ParadaID: 9, Orden: 2 },
      { ParadaID: 3, Orden: 3 },
    ]);
  });

  it("falla si no se obtiene un id para asignar las paradas", async () => {
    crearItinerario.mockResolvedValue({});
    resolveCreatedItineraryId.mockResolvedValue(null);

    await expect(
      createGuideItineraryRequest(
        {
          mode: "manual",
          nombre: "Ruta Norte",
          selectedStops: [{ paradaID: 5 }],
        },
        7
      )
    ).rejects.toThrow(
      "El itinerario se creó, pero no se recibió un ID válido para asignar las paradas."
    );

    expect(asignarParadasAItinerario).not.toHaveBeenCalled();
  });

  it("no busca el id si la lista de paradas está vacía", async () => {
    crearItinerario.mockResolvedValue({});

    await createGuideItineraryRequest(
      {
        mode: "manual",
        nombre: "Ruta Norte",
        selectedStops: [],
      },
      7
    );

    expect(resolveCreatedItineraryId).not.toHaveBeenCalled();
    expect(asignarParadasAItinerario).not.toHaveBeenCalled();
  });

  it("propaga el error al crear el itinerario", async () => {
    crearItinerario.mockRejectedValue(new Error("boom"));

    await expect(
      createGuideItineraryRequest({ mode: "manual", nombre: "Ruta" }, 7)
    ).rejects.toThrow("boom");
  });
});
