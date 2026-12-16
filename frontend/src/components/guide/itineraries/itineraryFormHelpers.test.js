import { describe, expect, it } from "vitest";

import {
  getStopId,
  getStopName,
  normalizeTimeOnly,
  parseOptionalEffort,
  parseOptionalInt,
  validateAndBuildAutoPayload,
  validateAndBuildManualPayload,
} from "./itineraryFormHelpers";

describe("itineraryFormHelpers stop helpers", () => {
  it("reads the stop id from any supported casing", () => {
    expect(getStopId({ paradaID: 1 })).toBe(1);
    expect(getStopId({ ParadaID: 2 })).toBe(2);
    expect(getStopId({ id: 3 })).toBe(3);
  });

  it("reads the stop name with a fallback", () => {
    expect(getStopName({ paradaID: 5, nombre: "Plaza" })).toBe("Plaza");
    expect(getStopName({ paradaID: 5, Nombre: "Parque" })).toBe("Parque");
    expect(getStopName({ paradaID: 5, titulo: "Museo" })).toBe("Museo");
    expect(getStopName({ paradaID: 5 })).toBe("Stop #5");
  });
});

describe("itineraryFormHelpers numeric helpers", () => {
  it("parses optional effort levels", () => {
    expect(parseOptionalEffort("")).toBeNull();
    expect(parseOptionalEffort(null)).toBeNull();
    expect(parseOptionalEffort("2")).toBe(2);
    expect(parseOptionalEffort("Alto")).toBe("Alto");
  });

  it("parses optional integers", () => {
    expect(parseOptionalInt("")).toBeNull();
    expect(parseOptionalInt("  ")).toBeNull();
    expect(parseOptionalInt("5")).toBe(5);
    expect(Number.isNaN(parseOptionalInt("2.5"))).toBe(true);
  });

  it("normalizes HH:MM times", () => {
    expect(normalizeTimeOnly("")).toBeNull();
    expect(normalizeTimeOnly("  ")).toBeNull();
    expect(normalizeTimeOnly("09:00")).toBe("09:00:00");
    expect(normalizeTimeOnly("09:00:00")).toBe("09:00:00");
  });
});

describe("validateAndBuildAutoPayload", () => {
  const validState = {
    totalCount: "4",
    selectedPackageIds: [8],
    allowedActivityTypes: [1, 2],
    minCategoryCoverage: "50",
    maxEffortLevel: "2",
    startTime: "09:00",
    closingTime: "18:00",
  };

  it("rejects a missing or non-positive total", () => {
    expect(
      validateAndBuildAutoPayload({ ...validState, totalCount: "" })
    ).toEqual({
      error: "Enter a valid total number of activities greater than 0.",
    });

    expect(
      validateAndBuildAutoPayload({ ...validState, totalCount: "0" })
    ).toEqual({
      error: "Enter a valid total number of activities greater than 0.",
    });

    expect(
      validateAndBuildAutoPayload({ ...validState, totalCount: "2.5" })
    ).toEqual({
      error: "Enter a valid total number of activities greater than 0.",
    });
  });

  it("requires at least one package", () => {
    expect(
      validateAndBuildAutoPayload({
        ...validState,
        selectedPackageIds: [],
      })
    ).toEqual({
      error: "Select at least one package.",
    });
  });

  it("rejects invalid package IDs", () => {
    expect(
      validateAndBuildAutoPayload({
        ...validState,
        selectedPackageIds: [8, 0],
      })
    ).toEqual({
      error: "The selected packages contain invalid IDs.",
    });
  });

  it("requires at least one activity type", () => {
    expect(
      validateAndBuildAutoPayload({
        ...validState,
        allowedActivityTypes: [],
      })
    ).toEqual({
      error: "Select at least one allowed activity type.",
    });
  });

  it("validates the category coverage range", () => {
    expect(
      validateAndBuildAutoPayload({
        ...validState,
        minCategoryCoverage: "101",
      })
    ).toEqual({
      error: "Minimum category coverage must be between 0 and 100.",
    });

    expect(
      validateAndBuildAutoPayload({
        ...validState,
        minCategoryCoverage: "-1",
      })
    ).toEqual({
      error: "Minimum category coverage must be between 0 and 100.",
    });

    expect(
      validateAndBuildAutoPayload({
        ...validState,
        minCategoryCoverage: "abc",
      })
    ).toEqual({
      error: "Minimum category coverage must be between 0 and 100.",
    });
  });

  it("builds the auto payload", () => {
    expect(validateAndBuildAutoPayload(validState)).toEqual({
      payload: {
        mode: "auto",
        cantidadTotal: 4,
        tiposActividadPermitidos: [1, 2],
        nivelEsfuerzoMaximo: 2,
        coberturaCategoriasMinima: 50,
        horaInicio: "09:00:00",
        horarioCierre: "18:00:00",
        PaquetesID: [8],
      },
    });
  });

  it("supports no effort limit", () => {
    const result = validateAndBuildAutoPayload({
      ...validState,
      maxEffortLevel: "",
    });

    expect(result.payload.nivelEsfuerzoMaximo).toBeNull();
  });
});

describe("validateAndBuildManualPayload", () => {
  const validState = {
    name: "  Ruta Centro  ",
    activitiesCount: "3",
    visitsProportion: "1",
    excursionsProportion: "1",
    workshopsProportion: "1",
    categoryCoverage: "75",
    selectedStops: [{ paradaID: 1 }, { paradaID: 2 }],
  };

  it("requires the name and activity count", () => {
    expect(
      validateAndBuildManualPayload({ ...validState, name: "  " })
    ).toEqual({
      error: "Please fill all fields.",
    });

    expect(
      validateAndBuildManualPayload({
        ...validState,
        activitiesCount: "",
      })
    ).toEqual({
      error: "Please fill all fields.",
    });
  });

  it("requires a positive integer activity count", () => {
    expect(
      validateAndBuildManualPayload({
        ...validState,
        activitiesCount: "0",
      })
    ).toEqual({
      error: "Enter a valid number of activities.",
    });

    expect(
      validateAndBuildManualPayload({
        ...validState,
        activitiesCount: "1.5",
      })
    ).toEqual({
      error: "Enter a valid number of activities.",
    });
  });

  it("requires whole-number parameters", () => {
    expect(
      validateAndBuildManualPayload({
        ...validState,
        visitsProportion: "1.5",
      })
    ).toEqual({
      error: "All numeric parameters must be whole numbers.",
    });
  });

  it("rejects negative proportions", () => {
    expect(
      validateAndBuildManualPayload({
        ...validState,
        excursionsProportion: "-1",
      })
    ).toEqual({
      error: "Activity proportions cannot be negative.",
    });
  });

  it("validates the category coverage range", () => {
    expect(
      validateAndBuildManualPayload({
        ...validState,
        categoryCoverage: "150",
      })
    ).toEqual({
      error: "Category coverage must be between 0 and 100.",
    });
  });

  it("builds the manual payload with ordered stops", () => {
    expect(validateAndBuildManualPayload(validState)).toEqual({
      payload: {
        mode: "manual",
        nombre: "Ruta Centro",
        cantidadActividades: 3,
        proporcionVisitas: 1,
        proporcionExcursiones: 1,
        proporcionTalleres: 1,
        coberturaCategorias: 75,
        selectedStops: [
          { paradaID: 1, orden: 1 },
          { paradaID: 2, orden: 2 },
        ],
      },
    });
  });
});
