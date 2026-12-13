import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import CreateGuiaTab from "./CreateGuiaTab";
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
  await user.type(screen.getByLabelText("Nombre completo"), "Laura Gómez");
  await user.type(screen.getByLabelText("Nombre de usuario"), "lgomez");
  await user.type(screen.getByLabelText("Contraseña"), "secreta1");
  await user.type(screen.getByLabelText("Especialidad"), "Senderismo");
}

describe("CreateGuiaTab", () => {
  it("renders all the fields", () => {
    render(<CreateGuiaTab />);

    expect(screen.getByRole("heading", { name: "Crear Guía Turístico" })).toBeInTheDocument();
    expect(screen.getByLabelText("Nombre completo")).toBeInTheDocument();
    expect(screen.getByLabelText("Nombre de usuario")).toBeInTheDocument();
    expect(screen.getByLabelText("Contraseña")).toBeInTheDocument();
    expect(screen.getByLabelText("Especialidad")).toBeInTheDocument();
  });

  it("requires every field", async () => {
    const user = userEvent.setup();

    render(<CreateGuiaTab />);
    await user.click(screen.getByRole("button", { name: "Crear Guía" }));

    expect(
      screen.getByText("Por favor, completa todos los campos.")
    ).toBeInTheDocument();
    expect(fetch).not.toHaveBeenCalled();
  });

  it("rejects whitespace-only fields", async () => {
    const user = userEvent.setup();

    render(<CreateGuiaTab />);
    await user.type(screen.getByLabelText("Nombre completo"), "   ");
    await user.type(screen.getByLabelText("Nombre de usuario"), "   ");
    await user.type(screen.getByLabelText("Contraseña"), "secreta1");
    await user.type(screen.getByLabelText("Especialidad"), "   ");
    await user.click(screen.getByRole("button", { name: "Crear Guía" }));

    expect(
      screen.getByText("Por favor, completa todos los campos.")
    ).toBeInTheDocument();
    expect(fetch).not.toHaveBeenCalled();
  });

  it("creates the guide with a hashed password and auth header", async () => {
    const user = userEvent.setup();
    const json = vi.fn().mockResolvedValue({});
    fetch.mockResolvedValue({ ok: true, json });

    render(<CreateGuiaTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Crear Guía" }));

    await waitFor(() => expect(fetch).toHaveBeenCalledTimes(1));

    const [url, options] = fetch.mock.calls[0];
    expect(url).toBe("http://localhost:5064/api/Guias");
    expect(options.method).toBe("POST");
    expect(options.headers).toEqual({
      "Content-Type": "application/json",
      Authorization: "Bearer jwt-token",
    });
    expect(JSON.parse(options.body)).toEqual({
      Nombre: "Laura Gómez",
      UserName: "lgomez",
      Password: "hashed-password",
      Especialidad: "Senderismo",
    });
    expect(hashearPasswordSHA256).toHaveBeenCalledWith("secreta1");
    expect(
      await screen.findByText('Guía Turístico "lgomez" creado correctamente.')
    ).toBeInTheDocument();
  });

  it("omits the auth header when there is no token", async () => {
    const user = userEvent.setup();
    obtenerTokenActual.mockReturnValue(null);
    fetch.mockResolvedValue({ ok: true, json: vi.fn().mockResolvedValue({}) });

    render(<CreateGuiaTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Crear Guía" }));

    await waitFor(() => expect(fetch).toHaveBeenCalledTimes(1));
    expect(fetch.mock.calls[0][1].headers).toEqual({
      "Content-Type": "application/json",
    });
  });

  it("clears the fields after a successful creation", async () => {
    const user = userEvent.setup();
    fetch.mockResolvedValue({ ok: true, json: vi.fn().mockResolvedValue({}) });

    render(<CreateGuiaTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Crear Guía" }));

    await screen.findByText('Guía Turístico "lgomez" creado correctamente.');
    expect(screen.getByLabelText("Nombre completo")).toHaveValue("");
    expect(screen.getByLabelText("Nombre de usuario")).toHaveValue("");
    expect(screen.getByLabelText("Contraseña")).toHaveValue("");
    expect(screen.getByLabelText("Especialidad")).toHaveValue("");
  });

  it("shows the server error message", async () => {
    const user = userEvent.setup();
    fetch.mockResolvedValue({
      ok: false,
      json: vi.fn().mockResolvedValue({ message: "El usuario ya existe" }),
    });

    render(<CreateGuiaTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Crear Guía" }));

    expect(await screen.findByText("El usuario ya existe")).toBeInTheDocument();
  });

  it("shows a fallback error when the response has no body", async () => {
    const user = userEvent.setup();
    fetch.mockResolvedValue({
      ok: false,
      json: vi.fn().mockRejectedValue(new Error("not json")),
    });

    render(<CreateGuiaTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Crear Guía" }));

    expect(
      await screen.findByText("No se pudo crear el Guía Turístico.")
    ).toBeInTheDocument();
  });

  it("shows a network error", async () => {
    const user = userEvent.setup();
    fetch.mockRejectedValue(new Error("Network down"));

    render(<CreateGuiaTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Crear Guía" }));

    expect(await screen.findByText("Network down")).toBeInTheDocument();
  });

  it("disables the submit button while the request is running", async () => {
    const user = userEvent.setup();
    fetch.mockReturnValue(new Promise(() => {}));

    render(<CreateGuiaTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Crear Guía" }));

    expect(screen.getByRole("button", { name: "Guardando..." })).toBeDisabled();
  });

  it("clears the form with the Limpiar button", async () => {
    const user = userEvent.setup();

    render(<CreateGuiaTab />);
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Limpiar" }));

    expect(screen.getByLabelText("Nombre completo")).toHaveValue("");
    expect(screen.getByLabelText("Especialidad")).toHaveValue("");
    expect(fetch).not.toHaveBeenCalled();
  });
});
