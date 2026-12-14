import { beforeEach, describe, expect, it, vi } from "vitest";

import { obtenerCategorias } from "./categoriasService";
import { apiFetch } from "./api";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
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
