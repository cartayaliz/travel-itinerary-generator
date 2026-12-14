import { beforeEach, describe, expect, it, vi } from "vitest";

import { obtenerTodosLosPaquetes } from "./paqueteService";
import { apiFetch } from "./api";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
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
