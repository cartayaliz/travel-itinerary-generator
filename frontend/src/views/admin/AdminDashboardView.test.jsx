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
      <button type="button" onClick={() => onTabChange("create-jefe")}>
        tab-jefe
      </button>
      <button type="button" onClick={() => onTabChange("create-guia")}>
        tab-guia
      </button>
      <button type="button" onClick={onLogout}>
        Logout
      </button>
    </div>
  ),
}));

vi.mock("../../components/admin/CreateJefeTab", () => ({
  default: () => <div>create-jefe-tab</div>,
}));

vi.mock("../../components/admin/CreateGuiaTab", () => ({
  default: () => <div>create-guia-tab</div>,
}));

beforeEach(() => {
  vi.clearAllMocks();
});

describe("AdminDashboardView", () => {
  it("muestra el nombre guardado y la pestaña de jefe por defecto", () => {
    sessionStorage.setItem("nombre", "Root");

    render(<AdminDashboard />);

    expect(
      screen.getByRole("heading", { name: "Admin Dashboard" })
    ).toBeInTheDocument();
    expect(screen.getByText("Welcome back, Root")).toBeInTheDocument();
    expect(screen.getByText("create-jefe-tab")).toBeInTheDocument();
    expect(screen.queryByText("create-guia-tab")).not.toBeInTheDocument();
    expect(screen.getByTestId("admin-active-tab")).toHaveTextContent(
      "create-jefe"
    );
  });

  it("usa Administrador si no hay nombre en sesión", () => {
    render(<AdminDashboard />);

    expect(screen.getByText("Welcome back, Administrador")).toBeInTheDocument();
  });

  it("cambia entre las pestañas de creación", async () => {
    const user = userEvent.setup();
    render(<AdminDashboard />);

    await user.click(screen.getByRole("button", { name: "tab-guia" }));
    expect(screen.getByText("create-guia-tab")).toBeInTheDocument();
    expect(screen.queryByText("create-jefe-tab")).not.toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "tab-jefe" }));
    expect(screen.getByText("create-jefe-tab")).toBeInTheDocument();
  });

  it("cierra sesión desde el sidebar", async () => {
    const user = userEvent.setup();
    render(<AdminDashboard />);

    await user.click(screen.getByRole("button", { name: "Logout" }));

    expect(mocks.cerrarSesion).toHaveBeenCalledTimes(1);
  });
});
