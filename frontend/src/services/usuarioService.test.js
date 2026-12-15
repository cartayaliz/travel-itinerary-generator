import { beforeEach, describe, expect, it, vi } from "vitest";

import {
  obtenerUsuarios,
  crearJefe,
  crearGuia,
  eliminarUsuario,
} from "./usuarioService";
import { apiFetch } from "./api";
import { hashearPasswordSHA256 } from "../utils/crypto";

vi.mock("./api", () => ({
  apiFetch: vi.fn(),
}));

vi.mock("../utils/crypto", () => ({
  hashearPasswordSHA256: vi.fn(),
}));

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(hashearPasswordSHA256).mockResolvedValue("hashed-password-123");
  vi.mocked(apiFetch).mockResolvedValue({});
});

describe("usuarioService", () => {
  describe("obtenerUsuarios", () => {
    it("solicita la lista de usuarios desde /Usuarios", async () => {
      const usuariosMock = [
        { usuarioID: 1, nombre: "Admin", userName: "admin", tipoUsuario: 3 },
      ];
      vi.mocked(apiFetch).mockResolvedValue(usuariosMock);

      const resultado = await obtenerUsuarios();

      expect(apiFetch).toHaveBeenCalledWith("/Usuarios");
      expect(resultado).toEqual(usuariosMock);
    });

    it("propaga el error si falla obtenerUsuarios", async () => {
      vi.mocked(apiFetch).mockRejectedValue(new Error("Error de red"));

      await expect(obtenerUsuarios()).rejects.toThrow("Error de red");
    });
  });

  describe("crearJefe", () => {
    it("hashea la contraseña, recorta espacios y envía POST a /Jefes", async () => {
      const respuestaMock = { mensaje: "Jefe creado" };
      vi.mocked(apiFetch).mockResolvedValue(respuestaMock);

      const resultado = await crearJefe({
        nombre: "  Carlos Mendoza  ",
        userName: "  cmendoza  ",
        password: "miPassword123",
      });

      expect(hashearPasswordSHA256).toHaveBeenCalledWith("miPassword123");
      expect(apiFetch).toHaveBeenCalledWith("/Jefes", {
        method: "POST",
        body: {
          Nombre: "Carlos Mendoza",
          UserName: "cmendoza",
          Password: "hashed-password-123",
        },
      });
      expect(resultado).toEqual(respuestaMock);
    });

    it("propaga el error si falla crearJefe", async () => {
      vi.mocked(apiFetch).mockRejectedValue(new Error("Usuario duplicado"));

      await expect(
        crearJefe({
          nombre: "Carlos Mendoza",
          userName: "cmendoza",
          password: "miPassword123",
        })
      ).rejects.toThrow("Usuario duplicado");
    });
  });

  describe("crearGuia", () => {
    it("hashea la contraseña, recorta espacios y envía POST a /Guias con especialidad", async () => {
      const respuestaMock = { mensaje: "Guía creado" };
      vi.mocked(apiFetch).mockResolvedValue(respuestaMock);

      const resultado = await crearGuia({
        nombre: "  Laura Gómez  ",
        userName: "  lgomez  ",
        password: "secretPassword",
        especialidad: "  Senderismo y Naturaleza  ",
      });

      expect(hashearPasswordSHA256).toHaveBeenCalledWith("secretPassword");
      expect(apiFetch).toHaveBeenCalledWith("/Guias", {
        method: "POST",
        body: {
          Nombre: "Laura Gómez",
          UserName: "lgomez",
          Password: "hashed-password-123",
          Especialidad: "Senderismo y Naturaleza",
        },
      });
      expect(resultado).toEqual(respuestaMock);
    });

    it("propaga el error si falla crearGuia", async () => {
      vi.mocked(apiFetch).mockRejectedValue(new Error("Datos inválidos"));

      await expect(
        crearGuia({
          nombre: "Laura Gómez",
          userName: "lgomez",
          password: "secretPassword",
          especialidad: "Senderismo",
        })
      ).rejects.toThrow("Datos inválidos");
    });
  });

  describe("eliminarUsuario", () => {
    it("envía DELETE a /Usuarios/{id}", async () => {
      vi.mocked(apiFetch).mockResolvedValue(undefined);

      await eliminarUsuario(42);

      expect(apiFetch).toHaveBeenCalledWith("/Usuarios/42", {
        method: "DELETE",
      });
    });

    it("propaga el error si falla eliminarUsuario", async () => {
      vi.mocked(apiFetch).mockRejectedValue(new Error("No se puede eliminar"));

      await expect(eliminarUsuario(42)).rejects.toThrow(
        "No se puede eliminar"
      );
    });
  });
});