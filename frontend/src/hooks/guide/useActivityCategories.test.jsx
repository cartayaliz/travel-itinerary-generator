import { renderHook, waitFor } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import { useActivityCategories } from "./useActivityCategories";
import { obtenerCategorias } from "../../services/categoriasService";

vi.mock("../../services/categoriasService", () => ({
  obtenerCategorias: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(obtenerCategorias).mockReset();
});

describe("useActivityCategories", () => {
  it("carga las categorías", async () => {
    const categories = [{ categoriaID: 1, nombre: "Museos" }];
    obtenerCategorias.mockResolvedValue(categories);

    const { result } = renderHook(() => useActivityCategories());

    expect(result.current.loading).toBe(true);
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.categories).toEqual(categories);
    expect(result.current.error).toBe("");
  });

  it("expone el error del servicio", async () => {
    obtenerCategorias.mockRejectedValue(new Error("boom"));

    const { result } = renderHook(() => useActivityCategories());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("boom");
    expect(result.current.categories).toEqual([]);
  });

  it("usa un mensaje por defecto si el error no tiene mensaje", async () => {
    obtenerCategorias.mockRejectedValue({});

    const { result } = renderHook(() => useActivityCategories());

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("Could not load categories.");
  });
});
