import { beforeEach, describe, expect, it, vi } from "vitest";
import { apiFetch } from "./api";
import {
  obtenerTodosLosPaquetes,
  crearPaquete,
  eliminarPaquete,
  asignarCategoriasAPaquete,
} from "./paqueteService";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
});

describe("crearPaquete", () => {
  it("envía el nuevo paquete al backend", async () => {
    apiFetch.mockResolvedValue({ mensaje: "ok" });

    await crearPaquete({ Nombre: "Habana", Destino: "Cuba" });

    expect(apiFetch).toHaveBeenCalledWith("/Paquetes", {
      method: "POST",
      body: { Nombre: "Habana", Destino: "Cuba" },
    });
  });
});

describe("obtenerTodosLosPaquetes", () => {
  it("consulta la lista de paquetes", async () => {
    apiFetch.mockResolvedValue([{ paqueteID: 1 }]);

    await expect(obtenerTodosLosPaquetes()).resolves.toEqual([
      { paqueteID: 1 },
    ]);
    expect(apiFetch).toHaveBeenCalledWith("/Paquetes");
  });
});

describe("eliminarPaquete", () => {
  it("envía un DELETE al paquete", async () => {
    apiFetch.mockResolvedValue({});

    await eliminarPaquete(4);

    expect(apiFetch).toHaveBeenCalledWith("/Paquetes/4", {
      method: "DELETE",
    });
  });
});

describe("asignarCategoriasAPaquete", () => {
  it("envía las categorías seleccionadas al paquete", async () => {
    const categorias = [{ CategoriaID: 1 }, { CategoriaID: 3 }];

    await asignarCategoriasAPaquete(2, categorias);

    expect(apiFetch).toHaveBeenCalledWith("/Paquetes/2/categorias", {
      method: "POST",
      body: categorias,
    });
  });

  it("exige al menos una categoría", async () => {
    await expect(asignarCategoriasAPaquete(2, [])).rejects.toThrow(
      "Debes seleccionar al menos una categoría para asignar."
    );
    expect(apiFetch).not.toHaveBeenCalled();
  });

  it.each([0, -1, "abc", null, undefined])(
    "rechaza el id de paquete inválido (%s)",
    async (id) => {
      await expect(
        asignarCategoriasAPaquete(id, [{ CategoriaID: 1 }])
      ).rejects.toThrow("El identificador del paquete no es válido.");
      expect(apiFetch).not.toHaveBeenCalled();
    }
  );
});