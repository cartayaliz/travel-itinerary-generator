import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import DeleteUserTab from "./DeleteUserTab";
import { obtenerUsuarios, eliminarUsuario } from "../../services/usuarioService";

vi.mock("../../services/usuarioService", () => ({
  obtenerUsuarios: vi.fn(),
  eliminarUsuario: vi.fn(),
}));

const usuariosMock = [
  {
    usuarioID: 1,
    nombre: "Carlos Mendoza",
    userName: "cmendoza",
    tipoUsuario: 3, // JefeOperaciones
  },
  {
    usuarioID: 2,
    nombre: "Laura Gómez",
    userName: "lgomez",
    tipoUsuario: 1, // Guia
  },
  {
    usuarioID: 3,
    nombre: "Ana López",
    userName: "alopez",
    tipoUsuario: 2, // Turista
  },
];

beforeEach(() => {
  vi.clearAllMocks();
  vi.spyOn(console, "error").mockImplementation(() => {});
  vi.mocked(obtenerUsuarios).mockResolvedValue(usuariosMock);
  vi.mocked(eliminarUsuario).mockResolvedValue({});
});

describe("DeleteUserTab", () => {
  it("carga y muestra los usuarios de todos los roles", async () => {
    render(<DeleteUserTab />);

    const select = await screen.findByLabelText("Select a User to Delete");
    await waitFor(() => expect(select).toHaveValue("1"));

    expect(
      screen.getByRole("option", { name: "cmendoza (Jefe de Operaciones)" })
    ).toBeInTheDocument();
    expect(
      screen.getByRole("option", { name: "lgomez (Guía Turístico)" })
    ).toBeInTheDocument();
    expect(
      screen.getByRole("option", { name: "alopez (Turista)" })
    ).toBeInTheDocument();
  });

  it("filtra los usuarios por rol", async () => {
    const user = userEvent.setup();
    render(<DeleteUserTab />);

    await screen.findByLabelText("Select a User to Delete");
    await user.selectOptions(screen.getByLabelText("Filter by Role"), "guia");

    const select = screen.getByLabelText("Select a User to Delete");
    expect(select).toHaveValue("2");
    expect(
      screen.getByRole("option", { name: "lgomez (Guía Turístico)" })
    ).toBeInTheDocument();
    expect(
      screen.queryByRole("option", { name: "cmendoza (Jefe de Operaciones)" })
    ).not.toBeInTheDocument();
    expect(
      screen.queryByRole("option", { name: "alopez (Turista)" })
    ).not.toBeInTheDocument();
  });

  it("elimina el usuario seleccionado y recarga la lista", async () => {
    const user = userEvent.setup();
    vi.mocked(obtenerUsuarios)
      .mockResolvedValueOnce(usuariosMock)
      .mockResolvedValueOnce(usuariosMock.filter((u) => u.usuarioID !== 2));

    render(<DeleteUserTab />);

    const select = await screen.findByLabelText("Select a User to Delete");
    await user.selectOptions(select, "2");
    await user.click(screen.getByRole("button", { name: "Delete User" }));

    await waitFor(() => expect(eliminarUsuario).toHaveBeenCalledWith("2"));
    expect(
      await screen.findByText('Usuario "lgomez" eliminado correctamente.')
    ).toBeInTheDocument();
    expect(obtenerUsuarios).toHaveBeenCalledTimes(2);
  });

  it("muestra error si falla cargar usuarios", async () => {
    vi.mocked(obtenerUsuarios).mockRejectedValueOnce(
      new Error("No se pudo conectar")
    );

    render(<DeleteUserTab />);

    expect(
      await screen.findByText("No se pudo conectar")
    ).toBeInTheDocument();
  });

  it("muestra error si falla eliminar un usuario", async () => {
    const user = userEvent.setup();
    vi.mocked(eliminarUsuario).mockRejectedValueOnce(
      new Error("Sin permisos")
    );

    render(<DeleteUserTab />);

    await screen.findByLabelText("Select a User to Delete");
    await user.click(screen.getByRole("button", { name: "Delete User" }));

    expect(await screen.findByText("Sin permisos")).toBeInTheDocument();
  });

  it("deshabilita Delete User cuando no hay usuarios disponibles", async () => {
    vi.mocked(obtenerUsuarios).mockResolvedValueOnce([]);

    render(<DeleteUserTab />);

    await waitFor(() =>
      expect(screen.getByRole("button", { name: "Delete User" })).toBeDisabled()
    );
  });
});