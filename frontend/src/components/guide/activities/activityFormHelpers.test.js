import { describe, expect, it } from "vitest";

import {
  parseMinutes,
  validateAndBuildStopPayload,
} from "./activityFormHelpers";

const CATEGORIES = [{ categoriaID: 1 }, { categoriaID: 2 }];

const ATTRACTION_FORM = {
  nombre: "Catedral",
  latitud: "10",
  longitud: "20",
  categoriaId: "1",
  horarioApertura: "09:00",
  horarioCierre: "18:00",
};

const ACTIVITY_FORM = {
  nombre: "Tour nocturno",
  latitud: "-10.5",
  longitud: "20.25",
  categoriaId: "2",
  tipoActividad: "Visita",
  nivelEsfuerzo: "Bajo",
  horaInicio: "09:00",
  horaFin: "11:30",
};

function build(form, overrides = {}) {
  return validateAndBuildStopPayload({
    form,
    isAttraction: false,
    stopType: 2,
    categories: CATEGORIES,
    categoriesLoading: false,
    categoriesError: "",
    ...overrides,
  });
}

describe("activityFormHelpers.parseMinutes", () => {
  it("converts a HH:MM time into minutes", () => {
    expect(parseMinutes("09:30")).toBe(570);
    expect(parseMinutes("00:00")).toBe(0);
  });
});

describe("validateAndBuildStopPayload categories", () => {
  it("rejects while categories are loading", () => {
    expect(build(ATTRACTION_FORM, { categoriesLoading: true })).toEqual({
      error: "Categories are not available. Please try again later.",
    });
  });

  it("rejects when categories failed", () => {
    expect(build(ATTRACTION_FORM, { categoriesError: "boom" })).toEqual({
      error: "Categories are not available. Please try again later.",
    });
  });

  it("rejects when there are no categories", () => {
    expect(build(ATTRACTION_FORM, { categories: [] })).toEqual({
      error: "Categories are not available. Please try again later.",
    });
  });
});

describe("validateAndBuildStopPayload common validation", () => {
  it("requires an attraction name", () => {
    expect(build({ ...ATTRACTION_FORM, nombre: "  " }, { isAttraction: true })).toEqual({
      error: "Please enter an attraction name.",
    });
  });

  it("requires an activity name", () => {
    expect(build({ ...ACTIVITY_FORM, nombre: "" })).toEqual({
      error: "Please enter an activity name.",
    });
  });

  it("requires both coordinates", () => {
    expect(build({ ...ACTIVITY_FORM, latitud: "" })).toEqual({
      error: "Please enter both geographic coordinates.",
    });
    expect(build({ ...ACTIVITY_FORM, longitud: "   " })).toEqual({
      error: "Please enter both geographic coordinates.",
    });
  });

  it.each([
    ["latitud no numérica", { latitud: "abc" }],
    ["latitud fuera de rango", { latitud: "91" }],
    ["longitud fuera de rango", { longitud: "-181" }],
  ])("rejects invalid coordinates (%s)", (_label, overrides) => {
    expect(build({ ...ACTIVITY_FORM, ...overrides })).toEqual({
      error: "Please enter valid geographic coordinates.",
    });
  });

  it("requires a known category", () => {
    expect(build({ ...ACTIVITY_FORM, categoriaId: "99" })).toEqual({
      error: "Please select a valid category.",
    });
  });
});

describe("validateAndBuildStopPayload attractions", () => {
  it("requires opening and closing times", () => {
    expect(
      build({ ...ATTRACTION_FORM, horarioCierre: "" }, { isAttraction: true })
    ).toEqual({ error: "Please select both opening and closing times." });
  });

  it("requires the closing time to be later", () => {
    expect(
      build(
        { ...ATTRACTION_FORM, horarioCierre: "09:00" },
        { isAttraction: true }
      )
    ).toEqual({ error: "Closing time must be later than opening time." });
  });

  it("builds the attraction payload", () => {
    const result = build(
      { ...ATTRACTION_FORM, nombre: "  Catedral  " },
      { isAttraction: true, stopType: 1 }
    );

    expect(result).toEqual({
      payload: {
        nombre: "Catedral",
        latitud: 10,
        longitud: 20,
        categoriaId: 1,
        tipoParada: 1,
        horarioApertura: "09:00",
        horarioCierre: "18:00",
      },
    });
  });
});

describe("validateAndBuildStopPayload activities", () => {
  it("requires an activity type", () => {
    expect(build({ ...ACTIVITY_FORM, tipoActividad: " " })).toEqual({
      error: "Please select an activity type.",
    });
  });

  it("requires an effort level", () => {
    expect(build({ ...ACTIVITY_FORM, nivelEsfuerzo: "" })).toEqual({
      error: "Please select an effort level.",
    });
  });

  it("requires both start and end times", () => {
    expect(build({ ...ACTIVITY_FORM, horaInicio: "" })).toEqual({
      error: "Please select both start and end times.",
    });
  });

  it("requires the end time to be later", () => {
    expect(build({ ...ACTIVITY_FORM, horaFin: "09:00" })).toEqual({
      error: "End time must be later than start time.",
    });
  });

  it("builds the activity payload with a computed duration", () => {
    const result = build(ACTIVITY_FORM);

    expect(result).toEqual({
      payload: {
        nombre: "Tour nocturno",
        latitud: -10.5,
        longitud: 20.25,
        categoriaId: 2,
        tipoParada: 2,
        tipoActividad: "Visita",
        nivelEsfuerzo: "Bajo",
        horaInicio: "09:00",
        duracionMinutos: 150,
      },
    });
  });
});
