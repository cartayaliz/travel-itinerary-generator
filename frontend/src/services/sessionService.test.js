import { beforeEach, describe, expect, it, vi } from "vitest";

import {
  cerrarSesion,
  guardarSesion,
  obtenerTokenActual,
  suscribirseASesion,
} from "./sessionService";

beforeEach(() => {
  localStorage.clear();
});

describe("guardarSesion", () => {
  it("stores every session value as a string", () => {
    guardarSesion({
      token: "jwt",
      usuarioID: 7,
      nombre: "María",
      userName: "maria",
    });

    expect(localStorage.getItem("token")).toBe("jwt");
    expect(localStorage.getItem("usuarioID")).toBe("7");
    expect(localStorage.getItem("nombre")).toBe("María");
    expect(localStorage.getItem("userName")).toBe("maria");
  });

  it("removes values that are missing or empty", () => {
    localStorage.setItem("nombre", "viejo");

    guardarSesion({ token: "jwt", nombre: null });

    expect(localStorage.getItem("nombre")).toBeNull();
    expect(localStorage.getItem("usuarioID")).toBeNull();
  });

  it("throws without a token", () => {
    expect(() => guardarSesion({})).toThrow(
      "No se recibió un token de autenticación."
    );
  });

  it("notifies subscribers", () => {
    const listener = vi.fn();
    window.addEventListener("auth:changed", listener);

    guardarSesion({ token: "jwt" });

    expect(listener).toHaveBeenCalledTimes(1);
    window.removeEventListener("auth:changed", listener);
  });
});

describe("cerrarSesion", () => {
  it("removes every session key", () => {
    localStorage.setItem("token", "jwt");
    localStorage.setItem("usuarioID", "7");
    localStorage.setItem("nombre", "María");
    localStorage.setItem("userName", "maria");

    cerrarSesion();

    expect(localStorage.getItem("token")).toBeNull();
    expect(localStorage.getItem("usuarioID")).toBeNull();
    expect(localStorage.getItem("nombre")).toBeNull();
    expect(localStorage.getItem("userName")).toBeNull();
  });

  it("notifies only when there was a session", () => {
    const listener = vi.fn();
    window.addEventListener("auth:changed", listener);

    cerrarSesion();
    expect(listener).not.toHaveBeenCalled();

    localStorage.setItem("token", "jwt");
    cerrarSesion();
    expect(listener).toHaveBeenCalledTimes(1);

    window.removeEventListener("auth:changed", listener);
  });
});

describe("obtenerTokenActual", () => {
  it("returns the stored token", () => {
    localStorage.setItem("token", "jwt");

    expect(obtenerTokenActual()).toBe("jwt");
  });

  it("returns null without a token", () => {
    expect(obtenerTokenActual()).toBeNull();
  });
});

describe("suscribirseASesion", () => {
  it("calls the callback on session events", () => {
    const callback = vi.fn();
    const unsubscribe = suscribirseASesion(callback);

    window.dispatchEvent(new Event("auth:changed"));
    window.dispatchEvent(new Event("pageshow"));
    window.dispatchEvent(new Event("popstate"));

    expect(callback).toHaveBeenCalledTimes(3);
    unsubscribe();
  });

  it("reacts to storage changes for session keys and full clears", () => {
    const callback = vi.fn();
    const unsubscribe = suscribirseASesion(callback);

    window.dispatchEvent(
      new StorageEvent("storage", { key: "token" })
    );
    window.dispatchEvent(
      new StorageEvent("storage", { key: "unrelated" })
    );
    window.dispatchEvent(new StorageEvent("storage", { key: null }));

    expect(callback).toHaveBeenCalledTimes(2);
    unsubscribe();
  });

  it("stops listening after unsubscribe", () => {
    const callback = vi.fn();
    const unsubscribe = suscribirseASesion(callback);

    unsubscribe();
    window.dispatchEvent(new Event("auth:changed"));

    expect(callback).not.toHaveBeenCalled();
  });
});
