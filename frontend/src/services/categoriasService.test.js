import { beforeEach, describe, expect, it, vi } from "vitest";

import { crearCategoria, obtenerCategorias } from "./categoriasService";
import { apiFetch } from "./api";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
});

describe("crearCategoria", () => {
  it("envía la nueva categoría al backend", async () => {
    apiFetch.mockResolvedValue({ mensaje: "ok" });

    await crearCategoria({ Nombre: "Museos" });

    expect(apiFetch).toHaveBeenCalledWith("/Categorias", {
      method: "POST",
      body: { Nombre: "Museos" },
    });
  });
});

describe("obtenerCategorias", () => {
  it("normaliza los campos y descarta categorías inválidas", async () => {
    apiFetch.mockResolvedValue([
      { categoriaID: 1, nombre: "  Museos  " },
      { CategoriaID: "2", Nombre: "Parques" },
      { categoriaID: 0, nombre: "Sin id" },
      { categoriaID: 3, nombre: "   " },
      { categoriaID: "abc", nombre: "No numérico" },
    ]);

    await expect(obtenerCategorias()).resolves.toEqual([
      { categoriaID: 1, nombre: "Museos" },
      { categoriaID: 2, nombre: "Parques" },
    ]);
  });

  it("rechaza respuestas que no son una lista", async () => {
    apiFetch.mockResolvedValue({ items: [] });

    await expect(obtenerCategorias()).rejects.toThrow(
      "Invalid categories response."
    );
  });

  it("propaga el error del API", async () => {
    apiFetch.mockRejectedValue(new Error("boom"));

    await expect(obtenerCategorias()).rejects.toThrow("boom");
  });
});
