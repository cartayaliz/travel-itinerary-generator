import { beforeEach, describe, expect, it, vi } from "vitest";

import {
  loginUsuario,
  obtenerRolDesdeToken,
  obtenerSesionDesdeToken,
  registrarTurista,
} from "./authService";
import { apiFetch } from "./api";
import { hashearPasswordSHA256 } from "../utils/crypto";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

vi.mock("../utils/crypto", () => ({
  hashearPasswordSHA256: vi.fn(),
}));

const ROLE_CLAIM =
  "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";

function encode(payload) {
  const json = JSON.stringify(payload);
  const base64 = btoa(json)
    .replace(/\+/g, "-")
    .replace(/\//g, "_")
    .replace(/=+$/, "");
  return `header.${base64}.signature`;
}

beforeEach(() => {
  vi.mocked(apiFetch).mockReset();
  vi.mocked(hashearPasswordSHA256).mockReset();
  vi.mocked(hashearPasswordSHA256).mockResolvedValue("hashed");
});

describe("obtenerRolDesdeToken", () => {
  it("reads the role claim", () => {
    expect(obtenerRolDesdeToken(encode({ role: "Turista" }))).toBe("turista");
  });

  it("reads the .NET role claim", () => {
    expect(obtenerRolDesdeToken(encode({ [ROLE_CLAIM]: "ADMIN" }))).toBe("admin");
  });

  it("uses the first role when the claim is an array", () => {
    expect(obtenerRolDesdeToken(encode({ role: ["guiaTuristico", "turista"] }))).toBe(
      "guiaturistico"
    );
  });

  it("returns null when there is no role", () => {
    expect(obtenerRolDesdeToken(encode({ sub: "1" }))).toBeNull();
  });

  it.each([null, "", "not-a-jwt", "header.not-base64!.signature"])(
    "returns null for invalid token %p",
    (token) => {
      expect(obtenerRolDesdeToken(token)).toBeNull();
    }
  );
});

describe("obtenerSesionDesdeToken", () => {
  it("builds a session from a valid token", () => {
    const exp = Math.floor(Date.now() / 1000) + 3_600;
    const token = encode({ role: "turista", exp });

    expect(obtenerSesionDesdeToken(token)).toEqual({
      token,
      role: "turista",
      expiresAt: exp * 1000,
    });
  });

  it("returns null without a token", () => {
    expect(obtenerSesionDesdeToken(null)).toBeNull();
  });

  it("rejects expired tokens", () => {
    const token = encode({
      role: "turista",
      exp: Math.floor(Date.now() / 1000) - 60,
    });

    expect(obtenerSesionDesdeToken(token)).toBeNull();
  });

  it("rejects tokens without a role", () => {
    const token = encode({ exp: Math.floor(Date.now() / 1000) + 3_600 });

    expect(obtenerSesionDesdeToken(token)).toBeNull();
  });

  it("rejects tokens without a finite expiration", () => {
    const token = encode({ role: "turista" });

    expect(obtenerSesionDesdeToken(token)).toBeNull();
  });

  it("rejects undecodable tokens", () => {
    expect(obtenerSesionDesdeToken("broken")).toBeNull();
  });
});

describe("loginUsuario", () => {
  it("hashes the password and posts to the login endpoint", async () => {
    apiFetch.mockResolvedValue({ token: "jwt" });

    await expect(loginUsuario("maria", "secreta1")).resolves.toEqual({
      token: "jwt",
    });

    expect(hashearPasswordSHA256).toHaveBeenCalledWith("secreta1");
    expect(apiFetch).toHaveBeenCalledWith("/auth/login", {
      method: "POST",
      auth: false,
      body: {
        UserName: "maria",
        Password: "hashed",
      },
    });
  });
});

describe("registrarTurista", () => {
  it("hashes the password, converts age and posts the tourist", async () => {
    apiFetch.mockResolvedValue({ usuarioID: 1 });

    await expect(
      registrarTurista({
        userName: "maria",
        nombre: "María Pérez",
        edad: "30",
        password: "secreta1",
      })
    ).resolves.toEqual({ usuarioID: 1 });

    expect(hashearPasswordSHA256).toHaveBeenCalledWith("secreta1");
    expect(apiFetch).toHaveBeenCalledWith("/turistas", {
      method: "POST",
      auth: false,
      body: {
        UserName: "maria",
        Nombre: "María Pérez",
        Edad: 30,
        Password: "hashed",
      },
    });
  });
});
