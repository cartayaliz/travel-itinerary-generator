import { beforeEach, describe, expect, it, vi } from "vitest";

import {
  obtenerAbandonoActividades,
  obtenerActividadesMasUsadas,
  obtenerComparacionModificaciones,
  obtenerComparacionPaquetes,
  obtenerCorrelacionEsfuerzoValoracion,
  obtenerItinerariosAutomaticosPorPaquete,
  obtenerItinerariosValidadosPorJefe,
  obtenerSatisfaccionEsfuerzo,
} from "./reportesService";
import { apiFetch } from "./api";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
  vi.mocked(apiFetch).mockResolvedValue([]);
});

describe("reportesService", () => {
  it.each([
    ["obtenerComparacionModificaciones", obtenerComparacionModificaciones, "/reportes/comparacion-modificaciones"],
    ["obtenerAbandonoActividades", obtenerAbandonoActividades, "/reportes/actividades-mayor-abandono"],
    ["obtenerCorrelacionEsfuerzoValoracion", obtenerCorrelacionEsfuerzoValoracion, "/reportes/correlacion-esfuerzo-valoracion"],
    ["obtenerComparacionPaquetes", obtenerComparacionPaquetes, "/reportes/comparacion-paquetes"],
    ["obtenerSatisfaccionEsfuerzo", obtenerSatisfaccionEsfuerzo, "/reportes/satisfaccion-esfuerzo"],
    ["obtenerActividadesMasUsadas", obtenerActividadesMasUsadas, "/reportes/actividades-mas-usadas"],
  ])("%s consulta %s", async (_name, fn, endpoint) => {
    await fn();

    expect(apiFetch).toHaveBeenCalledWith(endpoint);
  });

  it("consulta los itinerarios validados por jefe", async () => {
    await obtenerItinerariosValidadosPorJefe("jefe1");

    expect(apiFetch).toHaveBeenCalledWith(
      "/reportes/jefe/itinerarios-validados?userName=jefe1"
    );
  });

  it("codifica el nombre de usuario del jefe en la URL", async () => {
    await obtenerItinerariosValidadosPorJefe("a/b");

    expect(apiFetch).toHaveBeenCalledWith(
      "/reportes/jefe/itinerarios-validados?userName=a%2Fb"
    );
  });

  it.each([undefined, null, ""])(
    "exige un nombre de usuario de jefe válido (%s)",
    (userName) => {
      expect(() => obtenerItinerariosValidadosPorJefe(userName)).toThrow(
        "El nombre de usuario del jefe de operaciones es obligatorio."
      );

      expect(apiFetch).not.toHaveBeenCalled();
    }
  );

  it("consulta los itinerarios automáticos de un paquete", async () => {
    await obtenerItinerariosAutomaticosPorPaquete(8);

    expect(apiFetch).toHaveBeenCalledWith(
      "/reportes/paquete/8/itinerarios-automaticos"
    );
  });

  it("codifica el id del paquete en la URL", async () => {
    await obtenerItinerariosAutomaticosPorPaquete("1 2");

    expect(apiFetch).toHaveBeenCalledWith(
      "/reportes/paquete/1%202/itinerarios-automaticos"
    );
  });

  it.each([undefined, null, ""])(
    "exige un id de paquete válido (%s)",
    (id) => {
      expect(() => obtenerItinerariosAutomaticosPorPaquete(id)).toThrow(
        "El identificador del paquete es obligatorio."
      );

      expect(apiFetch).not.toHaveBeenCalled();
    }
  );
});

