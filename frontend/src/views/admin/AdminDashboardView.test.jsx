import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import AdminDashboard from "./AdminDashboardView";

const mocks = vi.hoisted(() => ({
  cerrarSesion: vi.fn(),
}));

vi.mock("../../services/sessionService", () => ({
  cerrarSesion: mocks.cerrarSesion,
}));

vi.mock("../../components/dashboard/DashboardLayout", () => ({
  default: ({ sidebar, children }) => (
    <div>
      <div data-testid="sidebar">{sidebar}</div>
      <main>{children}</main>
    </div>
  ),
}));

vi.mock("../../components/dashboard/AdminSidebar", () => ({
  default: ({ activeTab, onTabChange, onLogout }) => (
    <div>
      <span data-testid="admin-active-tab">{activeTab}</span>
      <button type="button" onClick={() => onTabChange("users")}>
        tab-users
      </button>
      <button type="button" onClick={() => onTabChange("otra-tab")}>
        tab-otra
      </button>
      <button type="button" onClick={onLogout}>
        Logout
      </button>
    </div>
  ),
}));

vi.mock("../../components/admin/UserTab", () => ({
  default: () => <div>user-tab</div>,
}));

beforeEach(() => {
  vi.clearAllMocks();
  localStorage.clear();
});

describe("AdminDashboardView", () => {
  it("muestra el nombre guardado y la pestaña de usuarios por defecto", () => {
    localStorage.setItem("nombre", "Root");

    render(<AdminDashboard />);

    expect(
      screen.getByRole("heading", { name: "Admin Dashboard" })
    ).toBeInTheDocument();
    expect(screen.getByText("Welcome back, Root")).toBeInTheDocument();
    expect(screen.getByText("user-tab")).toBeInTheDocument();
    expect(screen.getByTestId("admin-active-tab")).toHaveTextContent("users");
  });

  it("usa Administrador si no hay nombre en sesión", () => {
    render(<AdminDashboard />);

    expect(screen.getByText("Welcome back, Administrador")).toBeInTheDocument();
  });

  it("cambia de pestaña y vuelve a mostrar UserTab cuando activeTab es users", async () => {
    const user = userEvent.setup();
    render(<AdminDashboard />);

    await user.click(screen.getByRole("button", { name: "tab-otra" }));
    expect(screen.queryByText("user-tab")).not.toBeInTheDocument();
    expect(screen.getByTestId("admin-active-tab")).toHaveTextContent(
      "otra-tab"
    );

    await user.click(screen.getByRole("button", { name: "tab-users" }));
    expect(screen.getByText("user-tab")).toBeInTheDocument();
    expect(screen.getByTestId("admin-active-tab")).toHaveTextContent("users");
  });

  it("cierra sesión desde el sidebar", async () => {
    const user = userEvent.setup();
    render(<AdminDashboard />);

    await user.click(screen.getByRole("button", { name: "Logout" }));

    expect(mocks.cerrarSesion).toHaveBeenCalledTimes(1);
  });
});