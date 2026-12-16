import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import CreateUserTab from "../admin/CreateUserTab";
import { crearJefe, crearGuia } from "../../services/usuarioService";

vi.mock("../../services/usuarioService", () => ({
  crearJefe: vi.fn(),
  crearGuia: vi.fn(),
}));

beforeEach(() => {
  vi.clearAllMocks();
  vi.spyOn(console, "error").mockImplementation(() => {});
  vi.mocked(crearJefe).mockResolvedValue({});
  vi.mocked(crearGuia).mockResolvedValue({});
});

describe("CreateUserTab", () => {
  it("renderiza el formulario de creación con rol Jefe de Operaciones por defecto", () => {
    render(<CreateUserTab />);

    expect(screen.getByLabelText("Role")).toHaveValue("jefe");
    expect(screen.getByLabelText("Nombre completo")).toBeInTheDocument();
    expect(screen.getByLabelText("Nombre de usuario")).toBeInTheDocument();
    expect(screen.getByLabelText("Contraseña")).toBeInTheDocument();
    expect(screen.queryByLabelText("Especialidad")).not.toBeInTheDocument();
    expect(
      screen.getByRole("button", { name: "Create User" })
    ).toBeInTheDocument();
  });

  it("valida que los campos obligatorios estén completos para Jefe de Operaciones", async () => {
    const user = userEvent.setup();
    render(<CreateUserTab />);

    await user.click(screen.getByRole("button", { name: "Create User" }));

    expect(
      screen.getByText("Por favor, completa todos los campos.")
    ).toBeInTheDocument();
    expect(crearJefe).not.toHaveBeenCalled();
  });

  it("crea un Jefe de Operaciones y limpia el formulario", async () => {
    const user = userEvent.setup();
    render(<CreateUserTab />);

    const nombreInput = screen.getByLabelText("Nombre completo");
    const userNameInput = screen.getByLabelText("Nombre de usuario");
    const passwordInput = screen.getByLabelText("Contraseña");

    await user.type(nombreInput, "Carlos Mendoza");
    await user.type(userNameInput, "cmendoza");
    await user.type(passwordInput, "secreto123");
    await user.click(screen.getByRole("button", { name: "Create User" }));

    await waitFor(() =>
      expect(crearJefe).toHaveBeenCalledWith({
        nombre: "Carlos Mendoza",
        userName: "cmendoza",
        password: "secreto123",
      })
    );
    expect(
      screen.getByText(
        'Jefe de Operaciones "cmendoza" creado correctamente.'
      )
    ).toBeInTheDocument();
    expect(nombreInput).toHaveValue("");
    expect(userNameInput).toHaveValue("");
    expect(passwordInput).toHaveValue("");
  });

  it("muestra Especialidad al cambiar a Guía Turístico y valida el campo", async () => {
    const user = userEvent.setup();
    render(<CreateUserTab />);

    await user.selectOptions(screen.getByLabelText("Role"), "guia");
    expect(screen.getByLabelText("Especialidad")).toBeInTheDocument();

    await user.type(screen.getByLabelText("Nombre completo"), "Laura Gómez");
    await user.type(screen.getByLabelText("Nombre de usuario"), "lgomez");
    await user.type(screen.getByLabelText("Contraseña"), "secreto123");
    await user.click(screen.getByRole("button", { name: "Create User" }));

    expect(
      screen.getByText("Por favor, completa todos los campos.")
    ).toBeInTheDocument();
    expect(crearGuia).not.toHaveBeenCalled();
  });

  it("crea un Guía Turístico y limpia el formulario", async () => {
    const user = userEvent.setup();
    render(<CreateUserTab />);

    await user.selectOptions(screen.getByLabelText("Role"), "guia");

    const nombreInput = screen.getByLabelText("Nombre completo");
    const userNameInput = screen.getByLabelText("Nombre de usuario");
    const passwordInput = screen.getByLabelText("Contraseña");
    const especialidadInput = screen.getByLabelText("Especialidad");

    await user.type(nombreInput, "Laura Gómez");
    await user.type(userNameInput, "lgomez");
    await user.type(passwordInput, "secreto123");
    await user.type(especialidadInput, "Senderismo y Naturaleza");
    await user.click(screen.getByRole("button", { name: "Create User" }));

    await waitFor(() =>
      expect(crearGuia).toHaveBeenCalledWith({
        nombre: "Laura Gómez",
        userName: "lgomez",
        password: "secreto123",
        especialidad: "Senderismo y Naturaleza",
      })
    );
    expect(
      screen.getByText('Guía Turístico "lgomez" creado correctamente.')
    ).toBeInTheDocument();
    expect(nombreInput).toHaveValue("");
    expect(userNameInput).toHaveValue("");
    expect(passwordInput).toHaveValue("");
    expect(especialidadInput).toHaveValue("");
  });

  it("muestra el mensaje del backend cuando existe", async () => {
    const user = userEvent.setup();
    vi.mocked(crearJefe).mockResolvedValue({ mensaje: "Registrado" });

    render(<CreateUserTab />);

    await user.type(screen.getByLabelText("Nombre completo"), "Carlos");
    await user.type(screen.getByLabelText("Nombre de usuario"), "carlos");
    await user.type(screen.getByLabelText("Contraseña"), "1234");
    await user.click(screen.getByRole("button", { name: "Create User" }));

    expect(await screen.findByText("Registrado")).toBeInTheDocument();
  });

  it("muestra el error del backend al fallar la creación", async () => {
    const user = userEvent.setup();
    vi.mocked(crearJefe).mockRejectedValue(
      new Error("El usuario ya existe")
    );

    render(<CreateUserTab />);

    await user.type(screen.getByLabelText("Nombre completo"), "Carlos");
    await user.type(screen.getByLabelText("Nombre de usuario"), "carlos");
    await user.type(screen.getByLabelText("Contraseña"), "1234");
    await user.click(screen.getByRole("button", { name: "Create User" }));

    expect(
      await screen.findByText("El usuario ya existe")
    ).toBeInTheDocument();
  });

  it("limpia campos y mensajes con el botón Limpiar", async () => {
    const user = userEvent.setup();
    render(<CreateUserTab />);

    const nombreInput = screen.getByLabelText("Nombre completo");
    await user.type(nombreInput, "Carlos");
    await user.click(screen.getByRole("button", { name: "Limpiar" }));

    expect(nombreInput).toHaveValue("");
  });

  it("deshabilita acciones mientras guarda", async () => {
    const user = userEvent.setup();
    let resolveCreate;
    vi.mocked(crearJefe).mockReturnValue(
      new Promise((resolve) => {
        resolveCreate = resolve;
      })
    );

    render(<CreateUserTab />);

    await user.type(screen.getByLabelText("Nombre completo"), "Carlos");
    await user.type(screen.getByLabelText("Nombre de usuario"), "carlos");
    await user.type(screen.getByLabelText("Contraseña"), "1234");
    await user.click(screen.getByRole("button", { name: "Create User" }));

    expect(screen.getByRole("button", { name: "Guardando..." })).toBeDisabled();
    expect(screen.getByRole("button", { name: "Limpiar" })).toBeDisabled();

    resolveCreate({});
    await waitFor(() =>
      expect(
        screen.getByRole("button", { name: "Create User" })
      ).toBeEnabled()
    );
  });
});