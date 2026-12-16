import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import JefeDashboard from "./JefeDashboardView";
import { cerrarSesion } from "../../services/sessionService";

vi.mock("../../services/sessionService", () => ({
  cerrarSesion: vi.fn(),
}));

vi.mock("../../components/dashboard/DashboardLayout", () => ({
  default: ({ sidebar, children }) => (
    <div>
      <div data-testid="sidebar">{sidebar}</div>
      <main>{children}</main>
    </div>
  ),
}));

vi.mock("../../components/dashboard/JefeSidebar", () => ({
  default: ({ activeTab, onTabChange, onLogout }) => (
    <div>
      <span data-testid="active-tab">{activeTab}</span>
      <button type="button" onClick={() => onTabChange("validate")}>
        Validate Itineraries
      </button>
      <button type="button" onClick={() => onTabChange("authorize")}>
        Authorize Guides
      </button>
      <button type="button" onClick={() => onTabChange("create-itinerary")}>
        Create Itinerary
      </button>
      <button type="button" onClick={() => onTabChange("package")}>
        Packages
      </button>
      <button type="button" onClick={() => onTabChange("category")}>
        Categories
      </button>
      <button type="button" onClick={() => onTabChange("manage-groups")}>
        Manage Groups
      </button>
      <button type="button" onClick={onLogout}>
        Logout
      </button>
    </div>
  ),
}));

vi.mock("../../components/jefe/ValidateItinerariesTab", () => ({
  default: () => <div>validate-tab</div>,
}));

vi.mock("../../components/jefe/AuthorizeGuidesTab", () => ({
  default: () => <div>authorize-tab</div>,
}));

vi.mock("../../components/jefe/CreateItineraryTab", () => ({
  default: () => <div>create-tab</div>,
}));

vi.mock("../../components/jefe/PackageTab", () => ({
  default: () => <div>package-tab</div>,
}));

vi.mock("../../components/jefe/CategoryTab", () => ({
  default: () => <div>category-tab</div>,
}));

vi.mock("../../components/groups/ManageGroupsTab", () => ({
  default: () => <div>manage-groups-tab</div>,
}));

beforeEach(() => {
  vi.mocked(cerrarSesion).mockReset();
});

describe("JefeDashboardView", () => {
  it("muestra la validación de itinerarios por defecto", () => {
    render(<JefeDashboard />);

    expect(screen.getByTestId("active-tab")).toHaveTextContent("validate");
    expect(screen.getByText("validate-tab")).toBeInTheDocument();
    expect(screen.queryByText("authorize-tab")).not.toBeInTheDocument();
    expect(screen.queryByText("create-tab")).not.toBeInTheDocument();
  });

  it("cambia a la autorización de guías", async () => {
    const user = userEvent.setup();

    render(<JefeDashboard />);
    await user.click(screen.getByRole("button", { name: "Authorize Guides" }));

    expect(screen.getByTestId("active-tab")).toHaveTextContent("authorize");
    expect(screen.getByText("authorize-tab")).toBeInTheDocument();
    expect(screen.queryByText("validate-tab")).not.toBeInTheDocument();
  });

  it("cambia a la creación de itinerarios", async () => {
    const user = userEvent.setup();

    render(<JefeDashboard />);
    await user.click(screen.getByRole("button", { name: "Create Itinerary" }));

    expect(screen.getByTestId("active-tab")).toHaveTextContent(
      "create-itinerary"
    );
    expect(screen.getByText("create-tab")).toBeInTheDocument();
    expect(screen.queryByText("validate-tab")).not.toBeInTheDocument();
  });

  it("cambia a paquetes, categorías y gestión de grupos", async () => {
    const user = userEvent.setup();

    render(<JefeDashboard />);

    await user.click(screen.getByRole("button", { name: "Packages" }));
    expect(screen.getByTestId("active-tab")).toHaveTextContent("package");
    expect(screen.getByText("package-tab")).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Categories" }));
    expect(screen.getByTestId("active-tab")).toHaveTextContent("category");
    expect(screen.getByText("category-tab")).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Manage Groups" }));
    expect(screen.getByTestId("active-tab")).toHaveTextContent("manage-groups");
    expect(screen.getByText("manage-groups-tab")).toBeInTheDocument();
  });

  it("cierra sesión desde el sidebar", async () => {
    const user = userEvent.setup();

    render(<JefeDashboard />);
    await user.click(screen.getByRole("button", { name: "Logout" }));

    expect(cerrarSesion).toHaveBeenCalledTimes(1);
  });
});
