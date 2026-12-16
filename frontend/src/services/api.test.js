import { beforeEach, describe, expect, it, vi } from "vitest";

import { apiFetch } from "./api";
import { cerrarSesion, obtenerTokenActual } from "./sessionService";

vi.mock("./sessionService", () => ({
  cerrarSesion: vi.fn(),
  obtenerTokenActual: vi.fn(),
}));

const BASE = "http://localhost:5064/api";

function jsonResponse(data, { status = 200, ok = true } = {}) {
  return {
    status,
    ok,
    text: async () => JSON.stringify(data),
  };
}

function textResponse(text, { status = 200, ok = true } = {}) {
  return {
    status,
    ok,
    text: async () => text,
  };
}

beforeEach(() => {
  vi.mocked(obtenerTokenActual).mockReset();
  vi.mocked(cerrarSesion).mockReset();
  vi.mocked(obtenerTokenActual).mockReturnValue(null);

  global.fetch = vi.fn();
});

describe("apiFetch", () => {
  it("hace un GET sin body ni token", async () => {
    global.fetch.mockResolvedValue(jsonResponse({ ok: true }));

    await expect(apiFetch("/Itinerarios")).resolves.toEqual({ ok: true });

    expect(global.fetch).toHaveBeenCalledWith(`${BASE}/Itinerarios`, {
      method: "GET",
      headers: { Accept: "application/json" },
      body: undefined,
    });
  });

  it("añade el token cuando existe", async () => {
    vi.mocked(obtenerTokenActual).mockReturnValue("abc123");
    global.fetch.mockResolvedValue(jsonResponse([]));

    await apiFetch("/Itinerarios");

    expect(global.fetch.mock.calls[0][1].headers.Authorization).toBe(
      "Bearer abc123"
    );
  });

  it("omite el token si auth es false", async () => {
    vi.mocked(obtenerTokenActual).mockReturnValue("abc123");
    global.fetch.mockResolvedValue(jsonResponse({}));

    await apiFetch("/login", { method: "POST", body: {}, auth: false });

    expect(obtenerTokenActual).not.toHaveBeenCalled();
    expect(global.fetch.mock.calls[0][1].headers.Authorization).toBeUndefined();
  });

  it("serializa el body y fija el Content-Type", async () => {
    global.fetch.mockResolvedValue(jsonResponse({ id: 1 }));

    await apiFetch("/Itinerarios", {
      method: "POST",
      body: { Nombre: "Ruta" },
    });

    const [, options] = global.fetch.mock.calls[0];
    expect(options.method).toBe("POST");
    expect(options.headers["Content-Type"]).toBe("application/json");
    expect(options.body).toBe(JSON.stringify({ Nombre: "Ruta" }));
  });

  it("antepone la barra si la ruta no la trae", async () => {
    global.fetch.mockResolvedValue(jsonResponse({}));

    await apiFetch("Itinerarios");

    expect(global.fetch).toHaveBeenCalledWith(
      `${BASE}/Itinerarios`,
      expect.any(Object)
    );
  });

  it("devuelve null en 204", async () => {
    global.fetch.mockResolvedValue({
      status: 204,
      ok: true,
      text: async () => "",
    });

    await expect(apiFetch("/Itinerarios/1")).resolves.toBeNull();
  });

  it("devuelve null cuando la respuesta no tiene cuerpo", async () => {
    global.fetch.mockResolvedValue(textResponse(""));

    await expect(apiFetch("/vacio")).resolves.toBeNull();
  });

  it("parsea JSON y devuelve texto plano si no es JSON", async () => {
    global.fetch.mockResolvedValue(jsonResponse([{ id: 1 }]));
    await expect(apiFetch("/lista")).resolves.toEqual([{ id: 1 }]);

    global.fetch.mockResolvedValue(textResponse("texto plano"));
    await expect(apiFetch("/texto")).resolves.toBe("texto plano");
  });

  it("cierra sesión y lanza error en 401 autenticado", async () => {
    global.fetch.mockResolvedValue(
      textResponse("No autorizado", { status: 401, ok: false })
    );

    await expect(apiFetch("/privado")).rejects.toMatchObject({
      message: "No autorizado",
      status: 401,
    });
    expect(cerrarSesion).toHaveBeenCalledTimes(1);
  });

  it("no cierra sesión en 401 cuando auth es false", async () => {
    global.fetch.mockResolvedValue(
      textResponse("Credenciales inválidas", { status: 401, ok: false })
    );

    await expect(
      apiFetch("/login", { method: "POST", body: {}, auth: false })
    ).rejects.toThrow("Credenciales inválidas");
    expect(cerrarSesion).not.toHaveBeenCalled();
  });

  it.each(["message", "mensaje", "detail", "title"])(
    "extrae el mensaje del campo %s",
    async (field) => {
      global.fetch.mockResolvedValue(
        jsonResponse({ [field]: "algo falló" }, { status: 400, ok: false })
      );

      await expect(apiFetch("/x")).rejects.toThrow("algo falló");
    }
  );

  it("usa un mensaje por defecto si el error no trae texto", async () => {
    global.fetch.mockResolvedValue(
      jsonResponse({}, { status: 500, ok: false })
    );

    await expect(apiFetch("/x")).rejects.toMatchObject({
      message: "Error HTTP 500",
      status: 500,
    });
  });

  it("propaga errores de red", async () => {
    global.fetch.mockRejectedValue(new Error("network down"));

    await expect(apiFetch("/x")).rejects.toThrow("network down");
  });
});
