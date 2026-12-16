import { render, screen, waitFor } from "@testing-library/react";
import { MemoryRouter, Route, Routes } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";

import ProtectedRoute from "./ProtectedRoute";
import { obtenerSesionDesdeToken } from "../services/authService";
import {
  cerrarSesion,
  obtenerTokenActual,
  suscribirseASesion,
} from "../services/sessionService";

vi.mock("../services/authService", () => ({
  obtenerSesionDesdeToken: vi.fn(),
}));

vi.mock("../services/sessionService", () => ({
  cerrarSesion: vi.fn(),
  obtenerTokenActual: vi.fn(),
  suscribirseASesion: vi.fn(),
}));

function renderRoute({ path = "/turista/dashboard", allowedRoles = ["turista"] } = {}) {
  return render(
    <MemoryRouter initialEntries={[path]}>
      <Routes>
        <Route path="/login" element={<p>login page</p>} />
        <Route path="/guia/dashboard" element={<p>guia dashboard</p>} />
        <Route element={<ProtectedRoute allowedRoles={allowedRoles} />}>
          <Route path="/turista/dashboard" element={<p>turista dashboard</p>} />
        </Route>
      </Routes>
    </MemoryRouter>
  );
}

function renderWithOutlet({ path = "/must-login", allowedRoles = ["turista"] } = {}) {
  return render(
    <MemoryRouter initialEntries={[path]}>
      <Routes>
        <Route path="/login" element={<p>login page</p>} />
        <Route path="/guia/dashboard" element={<p>guia dashboard</p>} />
        <Route element={<ProtectedRoute allowedRoles={allowedRoles} />}>
          <Route path="/must-login" element={<p>private page</p>} />
        </Route>
      </Routes>
    </MemoryRouter>
  );
}

beforeEach(() => {
  vi.mocked(obtenerSesionDesdeToken).mockReset();
  vi.mocked(obtenerTokenActual).mockReset();
  vi.mocked(suscribirseASesion).mockReset();
  vi.mocked(cerrarSesion).mockReset();
  vi.mocked(suscribirseASesion).mockReturnValue(() => {});
});

describe("ProtectedRoute", () => {
  it("redirects to login when there is no token", () => {
    obtenerTokenActual.mockReturnValue(null);
    obtenerSesionDesdeToken.mockReturnValue(null);

    renderWithOutlet();

    expect(screen.getByText("login page")).toBeInTheDocument();
    expect(obtenerSesionDesdeToken).toHaveBeenCalledWith(null);
  });

  it("renders the outlet for an authorized role", () => {
    obtenerTokenActual.mockReturnValue("valid-token");
    obtenerSesionDesdeToken.mockReturnValue({
      token: "valid-token",
      role: "turista",
      expiresAt: Date.now() + 60_000,
    });

    renderWithOutlet();

    expect(screen.getByText("private page")).toBeInTheDocument();
  });

  it("logs out and redirects when the token cannot be decoded", async () => {
    obtenerTokenActual.mockReturnValue("broken-token");
    obtenerSesionDesdeToken.mockReturnValue(null);

    renderWithOutlet();

    expect(screen.getByText("login page")).toBeInTheDocument();
    await waitFor(() => expect(cerrarSesion).toHaveBeenCalled());
  });

  it("logs out when the session has already expired", async () => {
    obtenerTokenActual.mockReturnValue("expired-token");
    obtenerSesionDesdeToken.mockReturnValue({
      token: "expired-token",
      role: "turista",
      expiresAt: Date.now() - 1_000,
    });

    renderWithOutlet();

    await waitFor(() => expect(cerrarSesion).toHaveBeenCalled());
  });

  it("redirects an unauthorized role to its own dashboard", () => {
    obtenerTokenActual.mockReturnValue("guide-token");
    obtenerSesionDesdeToken.mockReturnValue({
      token: "guide-token",
      role: "guiaturistico",
      expiresAt: Date.now() + 60_000,
    });

    renderRoute();

    expect(screen.getByText("guia dashboard")).toBeInTheDocument();
    expect(screen.queryByText("turista dashboard")).not.toBeInTheDocument();
  });

  it("redirects to login when the role has no known dashboard", () => {
    obtenerTokenActual.mockReturnValue("weird-token");
    obtenerSesionDesdeToken.mockReturnValue({
      token: "weird-token",
      role: "raro",
      expiresAt: Date.now() + 60_000,
    });

    renderRoute();

    expect(screen.getByText("login page")).toBeInTheDocument();
  });

  it("redirects to login when the dashboard is the current path", () => {
    obtenerTokenActual.mockReturnValue("tourist-token");
    obtenerSesionDesdeToken.mockReturnValue({
      token: "tourist-token",
      role: "turista",
      expiresAt: Date.now() + 60_000,
    });

    render(
      <MemoryRouter initialEntries={["/turista/dashboard"]}>
        <Routes>
          <Route path="/login" element={<p>login page</p>} />
          <Route element={<ProtectedRoute allowedRoles={["admin"]} />}>
            <Route path="/turista/dashboard" element={<p>admin-only</p>} />
          </Route>
        </Routes>
      </MemoryRouter>
    );

    expect(screen.getByText("login page")).toBeInTheDocument();
  });

  it("denies routes without configured roles", () => {
    obtenerTokenActual.mockReturnValue("valid-token");
    obtenerSesionDesdeToken.mockReturnValue({
      token: "valid-token",
      role: "turista",
      expiresAt: Date.now() + 60_000,
    });

    renderWithOutlet({ allowedRoles: [] });

    expect(screen.getByText("login page")).toBeInTheDocument();
  });

  it("subscribes to session changes on mount", () => {
    obtenerTokenActual.mockReturnValue(null);
    obtenerSesionDesdeToken.mockReturnValue(null);

    renderWithOutlet();

    expect(suscribirseASesion).toHaveBeenCalledWith(expect.any(Function));
  });
});
