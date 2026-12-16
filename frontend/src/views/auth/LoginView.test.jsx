import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter, useLocation } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";

import Login from "./LoginView";
import {
  loginUsuario,
  obtenerSesionDesdeToken,
} from "../../services/authService";
import { guardarSesion } from "../../services/sessionService";

vi.mock("../../services/authService", () => ({
  loginUsuario: vi.fn(),
  obtenerSesionDesdeToken: vi.fn(),
}));

vi.mock("../../services/sessionService", () => ({
  guardarSesion: vi.fn(),
}));

function LocationProbe() {
  const location = useLocation();
  return <p data-testid="location">{location.pathname}</p>;
}

function renderLogin() {
  return render(
    <MemoryRouter initialEntries={["/login"]}>
      <Login />
      <LocationProbe />
    </MemoryRouter>
  );
}

beforeEach(() => {
  vi.mocked(loginUsuario).mockReset();
  vi.mocked(obtenerSesionDesdeToken).mockReset();
  vi.mocked(guardarSesion).mockReset();
});

describe("LoginView", () => {
  it("renders the form", () => {
    renderLogin();

    expect(screen.getByRole("heading", { name: "Iniciar sesión" })).toBeInTheDocument();
    expect(screen.getByLabelText("Usuario")).toBeInTheDocument();
    expect(screen.getByLabelText("Contraseña")).toBeInTheDocument();
  });

  it("requires both fields", async () => {
    const user = userEvent.setup();

    renderLogin();
    await user.click(screen.getByRole("button", { name: "Entrar" }));

    expect(screen.getByText("Por favor, llena todos los campos")).toBeInTheDocument();
    expect(loginUsuario).not.toHaveBeenCalled();
  });

  it("authenticates and redirects according to the role", async () => {
    const user = userEvent.setup();
    const session = { token: "jwt", role: "turista", expiresAt: Date.now() + 1000 };
    const loginResponse = { token: "jwt", usuarioID: 9, nombre: "María" };
    loginUsuario.mockResolvedValue(loginResponse);
    obtenerSesionDesdeToken.mockReturnValue(session);

    renderLogin();
    await user.type(screen.getByLabelText("Usuario"), "maria");
    await user.type(screen.getByLabelText("Contraseña"), "secreta1");
    await user.click(screen.getByRole("button", { name: "Entrar" }));

    await waitFor(() =>
      expect(screen.getByTestId("location")).toHaveTextContent("/turista/dashboard")
    );
    expect(loginUsuario).toHaveBeenCalledWith("maria", "secreta1");
    expect(obtenerSesionDesdeToken).toHaveBeenCalledWith("jwt");
    expect(guardarSesion).toHaveBeenCalledWith(loginResponse);
  });

  it.each([
    ["guiaturistico", "/guia/dashboard"],
    ["jefeoperaciones", "/jefe/dashboard"],
    ["admin", "/admin/dashboard"],
  ])("redirects a %s to %s", async (role, expectedPath) => {
    const user = userEvent.setup();
    loginUsuario.mockResolvedValue({ token: "jwt" });
    obtenerSesionDesdeToken.mockReturnValue({
      token: "jwt",
      role,
      expiresAt: Date.now() + 1000,
    });

    renderLogin();
    await user.type(screen.getByLabelText("Usuario"), "user");
    await user.type(screen.getByLabelText("Contraseña"), "secreta1");
    await user.click(screen.getByRole("button", { name: "Entrar" }));

    await waitFor(() =>
      expect(screen.getByTestId("location")).toHaveTextContent(expectedPath)
    );
  });

  it("rejects a session without a valid role", async () => {
    const user = userEvent.setup();
    loginUsuario.mockResolvedValue({ token: "jwt" });
    obtenerSesionDesdeToken.mockReturnValue({
      token: "jwt",
      role: "desconocido",
      expiresAt: Date.now() + 1000,
    });

    renderLogin();
    await user.type(screen.getByLabelText("Usuario"), "user");
    await user.type(screen.getByLabelText("Contraseña"), "secreta1");
    await user.click(screen.getByRole("button", { name: "Entrar" }));

    expect(
      await screen.findByText("No se pudo determinar un rol válido para el usuario.")
    ).toBeInTheDocument();
    expect(guardarSesion).not.toHaveBeenCalled();
    expect(screen.getByTestId("location")).toHaveTextContent("/login");
  });

  it("rejects a null session", async () => {
    const user = userEvent.setup();
    loginUsuario.mockResolvedValue({ token: "jwt" });
    obtenerSesionDesdeToken.mockReturnValue(null);

    renderLogin();
    await user.type(screen.getByLabelText("Usuario"), "user");
    await user.type(screen.getByLabelText("Contraseña"), "secreta1");
    await user.click(screen.getByRole("button", { name: "Entrar" }));

    expect(
      await screen.findByText("No se pudo determinar un rol válido para el usuario.")
    ).toBeInTheDocument();
  });

  it("shows the authentication error", async () => {
    const user = userEvent.setup();
    loginUsuario.mockRejectedValue(new Error("Credenciales inválidas"));

    renderLogin();
    await user.type(screen.getByLabelText("Usuario"), "maria");
    await user.type(screen.getByLabelText("Contraseña"), "mala");
    await user.click(screen.getByRole("button", { name: "Entrar" }));

    expect(await screen.findByText("Credenciales inválidas")).toBeInTheDocument();
    expect(screen.getByTestId("location")).toHaveTextContent("/login");
  });

  it("shows a fallback error when the failure has no message", async () => {
    const user = userEvent.setup();
    loginUsuario.mockRejectedValue({});

    renderLogin();
    await user.type(screen.getByLabelText("Usuario"), "maria");
    await user.type(screen.getByLabelText("Contraseña"), "mala");
    await user.click(screen.getByRole("button", { name: "Entrar" }));

    expect(
      await screen.findByText("No se pudo conectar con el servidor.")
    ).toBeInTheDocument();
  });

  it("shows a loading state and clears errors when typing", async () => {
    const user = userEvent.setup();
    loginUsuario.mockReturnValue(new Promise(() => {}));

    renderLogin();
    await user.click(screen.getByRole("button", { name: "Entrar" }));
    expect(screen.getByText("Por favor, llena todos los campos")).toBeInTheDocument();

    await user.type(screen.getByLabelText("Usuario"), "maria");
    expect(
      screen.queryByText("Por favor, llena todos los campos")
    ).not.toBeInTheDocument();

    await user.type(screen.getByLabelText("Contraseña"), "secreta1");
    await user.click(screen.getByRole("button", { name: "Entrar" }));

    expect(screen.getByRole("button", { name: "Entrando..." })).toBeDisabled();
  });
});
