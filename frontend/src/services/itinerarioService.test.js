import { beforeEach, describe, expect, it, vi } from "vitest";

import {
  asignarPaquetesAItinerario,
  asignarParadasAItinerario,
  asignarTuristasAItinerario,
  cancelarParadaDeItinerario,
  crearItinerario,
  crearItinerarioManual,
  desasignarTuristasDeItinerario,
  eliminarItinerario,
  generarItinerarioAutomatico,
  obtenerItinerarioPorId,
  obtenerMisItinerarios,
  obtenerParadasDeItinerario,
  obtenerTodosLosItinerarios,
} from "./itinerarioService";
import { apiFetch } from "./api";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
  vi.mocked(apiFetch).mockResolvedValue({});
  sessionStorage.clear();
});

describe("obtenerMisItinerarios / obtenerTodosLosItinerarios", () => {
  it("consulta los endpoints esperados", async () => {
    await obtenerMisItinerarios();
    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/mis-itinerarios-guia");

    await obtenerTodosLosItinerarios();
    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios");
  });
});

describe("crearItinerario / crearItinerarioManual", () => {
  it("normaliza el DTO y usa el guía de la sesión", async () => {
    sessionStorage.setItem("usuarioID", "7");

    await crearItinerario({
      nombre: "  Ruta Norte  ",
      cantidadActividades: "3",
      proporcionVisitas: "2.9",
      proporcionExcursiones: "",
      coberturaCategorias: null,
    });

    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios", {
      method: "POST",
      body: {
        Nombre: "Ruta Norte",
        Origen: 1,
        GuiaID: 7,
        CantidadActividades: 3,
        ProporcionVisitas: 2,
        ProporcionExcursiones: null,
        ProporcionTalleres: null,
        CoberturaCategorias: null,
      },
    });
  });

  it("prioriza GuiaID y Origen explícitos", async () => {
    await crearItinerario({
      Nombre: "Ruta",
      GuiaID: 5,
      Origen: 2,
    });

    expect(apiFetch.mock.calls[0][1].body).toMatchObject({
      Nombre: "Ruta",
      GuiaID: 5,
      Origen: 2,
    });
  });

  it("exige un guía válido", async () => {
    await expect(crearItinerario({ Nombre: "Ruta" })).rejects.toThrow(
      "No se encontró el ID del guía. Inicia sesión nuevamente."
    );
    expect(apiFetch).not.toHaveBeenCalled();
  });

  it("exige el nombre del itinerario", async () => {
    await expect(
      crearItinerario({ Nombre: "   ", GuiaID: 3 })
    ).rejects.toThrow("El nombre del itinerario es obligatorio.");
  });

  it("crearItinerarioManual fuerza el origen manual", async () => {
    await crearItinerarioManual({ nombre: "Manual", GuiaID: 4 }, 2);

    expect(apiFetch.mock.calls[0][1].body).toMatchObject({
      Nombre: "Manual",
      GuiaID: 4,
      Origen: 2,
    });
  });
});

describe("generarItinerarioAutomatico", () => {
  it("normaliza horas y parámetros", async () => {
    await generarItinerarioAutomatico({
      GuiaID: 3,
      PaquetesID: [4],
      cantidadTotal: "5",
      NivelEsfuerzoMaximo: "2",
      tiposActividadPermitidos: ["Visita"],
      coberturaCategoriasMinima: "50",
      horaInicio: "09:00",
      HorarioCierre: "18:30:00",
    });

    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/generar-automatico", {
      method: "POST",
      body: {
        CantidadTotal: 5,
        NivelEsfuerzoMaximo: 2,
        TiposActividadPermitidos: ["Visita"],
        CoberturaCategoriasMinima: 50,
        GuiaID: 3,
        PaquetesID: [4],
        HoraInicio: "09:00:00",
        HorarioCierre: "18:30:00",
      },
    });
  });

  it("deja las horas nulas y el esfuerzo vacío como null", async () => {
    sessionStorage.setItem("usuarioID", "9");

    await generarItinerarioAutomatico({
      CantidadTotal: 2,
      PaquetesID: [6],
      NivelEsfuerzoMaximo: "",
      HoraInicio: "",
    });

    expect(apiFetch.mock.calls[0][1].body).toMatchObject({
      GuiaID: 9,
      PaquetesID: [6],
      NivelEsfuerzoMaximo: null,
      HoraInicio: null,
      HorarioCierre: null,
      TiposActividadPermitidos: [],
      CoberturaCategoriasMinima: 0,
    });
  });

  it("exige un guía válido", async () => {
    await expect(
      generarItinerarioAutomatico({ CantidadTotal: 1 })
    ).rejects.toThrow("No se encontró el ID del guía. Inicia sesión nuevamente.");
    expect(apiFetch).not.toHaveBeenCalled();
  });
});

describe("obtenerItinerarioPorId / obtenerParadasDeItinerario", () => {
  it("consulta el itinerario y sus paradas", async () => {
    await obtenerItinerarioPorId(5);
    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/5");

    await obtenerParadasDeItinerario(5);
    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/5/paradas");
  });

  it.each([0, -1, "abc", null, undefined])(
    "rechaza el id inválido (%s) al pedir el itinerario",
    async (id) => {
      await expect(obtenerItinerarioPorId(id)).rejects.toThrow(
        "El identificador del itinerario no es válido."
      );
    }
  );

  it("rechaza el id inválido al pedir paradas", async () => {
    await expect(obtenerParadasDeItinerario(0)).rejects.toThrow(
      "El identificador del itinerario no es válido."
    );
  });
});

describe("asignarParadasAItinerario", () => {
  it("envía las paradas seleccionadas", async () => {
    const paradas = [{ paradaID: 1 }];

    await asignarParadasAItinerario(5, paradas);

    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/5/paradas", {
      method: "POST",
      body: paradas,
    });
  });

  it("exige al menos una parada", async () => {
    await expect(asignarParadasAItinerario(5, [])).rejects.toThrow(
      "Debes seleccionar al menos una parada para asignar."
    );
    expect(apiFetch).not.toHaveBeenCalled();
  });

  it("rechaza el id inválido", async () => {
    await expect(asignarParadasAItinerario(0, [{}])).rejects.toThrow(
      "El identificador del itinerario no es válido."
    );
  });
});

describe("asignarPaquetesAItinerario", () => {
  it("envía los paquetes seleccionados", async () => {
    const paquetes = [{ PaqueteID: 2 }];

    await asignarPaquetesAItinerario(5, paquetes);

    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/5/paquetes", {
      method: "POST",
      body: paquetes,
    });
  });

  it("exige al menos un paquete", async () => {
    await expect(asignarPaquetesAItinerario(5, [])).rejects.toThrow(
      "Debes seleccionar al menos un paquete para asignar."
    );
    expect(apiFetch).not.toHaveBeenCalled();
  });

  it.each([0, -1, "abc", null, undefined])(
    "rechaza el id de itinerario inválido (%s)",
    async (id) => {
      await expect(
        asignarPaquetesAItinerario(id, [{ PaqueteID: 1 }])
      ).rejects.toThrow("El identificador del itinerario no es válido.");
      expect(apiFetch).not.toHaveBeenCalled();
    }
  );
});

describe("asignarTuristasAItinerario", () => {
  it("envía los turistas", async () => {
    const turistas = [{ nombre: "Ana" }];

    await asignarTuristasAItinerario(5, turistas);

    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/5/turistas", {
      method: "POST",
      body: turistas,
    });
  });

  it("exige al menos un turista", async () => {
    await expect(asignarTuristasAItinerario(5, [])).rejects.toThrow(
      "Debes ingresar al menos un turista para asignar."
    );
  });

  it("rechaza el id inválido", async () => {
    await expect(asignarTuristasAItinerario(-2, [{}])).rejects.toThrow(
      "El identificador del itinerario no es válido."
    );
  });
});

describe("desasignarTuristasDeItinerario", () => {
  it("envía los ids de turistas a eliminar", async () => {
    await desasignarTuristasDeItinerario(5, [8, 9]);

    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/5/turistas", {
      method: "DELETE",
      body: [8, 9],
    });
  });

  it("exige al menos un turista", async () => {
    await expect(desasignarTuristasDeItinerario(5, [])).rejects.toThrow(
      "Debes indicar al menos un ID de turista para desasignar."
    );
  });

  it("rechaza el id de itinerario inválido", async () => {
    await expect(desasignarTuristasDeItinerario(0, [1])).rejects.toThrow(
      "El identificador del itinerario no es válido."
    );
  });
});

describe("eliminarItinerario", () => {
  it("envía un DELETE al itinerario", async () => {
    await eliminarItinerario(9);

    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/9", {
      method: "DELETE",
    });
  });

  it("rechaza ids inválidos", async () => {
    await expect(eliminarItinerario(0)).rejects.toThrow(
      "El identificador del itinerario no es válido."
    );
  });
});

describe("cancelarParadaDeItinerario", () => {
  it("envía el cuerpo tal cual", async () => {
    const payload = { itinerarioID: 1, paradaID: 2 };

    await cancelarParadaDeItinerario(payload);

    expect(apiFetch).toHaveBeenCalledWith("/Itinerarios/cancelar-parada", {
      method: "POST",
      body: payload,
    });
  });
});
