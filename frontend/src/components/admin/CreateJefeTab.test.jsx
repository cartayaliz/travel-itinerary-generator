import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import CreateJefeTab from "./CreateJefeTab";
import { hashearPasswordSHA256 } from "../../utils/crypto";
import { obtenerTokenActual } from "../../services/sessionService";

vi.mock("../../utils/crypto", () => ({
  hashearPasswordSHA256: vi.fn(),
}));

vi.mock("../../services/sessionService", () => ({
  obtenerTokenActual: vi.fn(),
}));

beforeEach(() => {
  vi.mocked(hashearPasswordSHA256).mockReset();
  vi.mocked(obtenerTokenActual).mockReset();
  vi.stubGlobal("fetch", vi.fn());
  vi.mocked(hashearPasswordSHA256).mockResolvedValue("hashed-password");
  vi.mocked(obtenerTokenActual).mockReturnValue("jwt-token");
});

async function fillForm(user) {
  await user.type(screen.getByLabelText("Nombre completo"), "Carlos Mendoza");
  await user.type(screen.getByLabelText("Nombre de usuario"), "cmendoza");
  await user.type(screen.getByLabelText("Contraseña"), "secreta1");
}

describe("CreateJefeTab", () => {
  it("renders all the fields", () => {
    render(<CreateJefeTab />);

    expect(
      screen.getByRole("heading", { name: "Crear Jefe de Operaciones" })
    ).toBeInTheDocument();
    expect(screen.getByLabelText("Nombre completo")).toBeInTheDocument();
    expect(screen.getByLabelText("Nombre de usuario")).toBeInTheDocument();
    expect(screen.getByLabelText("Contraseña")).toBeInTheDocument();
  });

  it("requires every field", async () => {
    const user = userEvent.setup();

    render(<CreateJefeTab />);
    await user.click(screen.getByRole("button", { name: "Crear Jefe" }));

    expect(
      screen.getByText("Por favor, completa todos los campos.")
    ).toBeInTheDocument();
    expect(fetch).not.toHaveBeenCalled();
  });

  it("creates the operations chief with a hashed password and auth header", async () => {
    const user = userEvent.setup();
    fetch.mockResolvedValue({ ok: true, json: vi.fn().mockResolvedValue({}) });

    render(<CreateJefeTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Crear Jefe" }));

    await waitFor(() => expect(fetch).toHaveBeenCalledTimes(1));

    const [url, options] = fetch.mock.calls[0];
    expect(url).toBe("http://localhost:5064/api/Jefes");
    expect(options.method).toBe("POST");
    expect(options.headers).toEqual({
      "Content-Type": "application/json",
      Authorization: "Bearer jwt-token",
    });
    expect(JSON.parse(options.body)).toEqual({
      Nombre: "Carlos Mendoza",
      UserName: "cmendoza",
      Password: "hashed-password",
    });
    expect(
      await screen.findByText(
        'Jefe de Operaciones "cmendoza" creado correctamente.'
      )
    ).toBeInTheDocument();
  });

  it("shows the server error message", async () => {
    const user = userEvent.setup();
    fetch.mockResolvedValue({
      ok: false,
      json: vi.fn().mockResolvedValue({ message: "Usuario duplicado" }),
    });

    render(<CreateJefeTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Crear Jefe" }));

    expect(await screen.findByText("Usuario duplicado")).toBeInTheDocument();
  });

  it("shows a fallback error when the response has no body", async () => {
    const user = userEvent.setup();
    fetch.mockResolvedValue({
      ok: false,
      json: vi.fn().mockRejectedValue(new Error("not json")),
    });

    render(<CreateJefeTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Crear Jefe" }));

    expect(
      await screen.findByText("No se pudo crear el Jefe de Operaciones.")
    ).toBeInTheDocument();
  });

  it("shows a network error", async () => {
    const user = userEvent.setup();
    fetch.mockRejectedValue(new Error("Network down"));

    render(<CreateJefeTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Crear Jefe" }));

    expect(await screen.findByText("Network down")).toBeInTheDocument();
  });

  it("disables the submit button while the request is running", async () => {
    const user = userEvent.setup();
    fetch.mockReturnValue(new Promise(() => {}));

    render(<CreateJefeTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Crear Jefe" }));

    expect(screen.getByRole("button", { name: "Guardando..." })).toBeDisabled();
  });

  it("clears the form with the Limpiar button", async () => {
    const user = userEvent.setup();

    render(<CreateJefeTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Limpiar" }));

    expect(screen.getByLabelText("Nombre completo")).toHaveValue("");
    expect(screen.getByLabelText("Nombre de usuario")).toHaveValue("");
    expect(screen.getByLabelText("Contraseña")).toHaveValue("");
    expect(fetch).not.toHaveBeenCalled();
  });
});
