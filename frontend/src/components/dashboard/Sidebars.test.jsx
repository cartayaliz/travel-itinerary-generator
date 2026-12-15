import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter, useLocation } from "react-router-dom";
import { describe, expect, it, vi } from "vitest";

import AdminSidebar from "./AdminSidebar";
import DashboardSidebar from "./DashboardSidebar";
import GuideSidebar from "./GuideSidebar";
import JefeSidebar from "./JefeSidebar";
import TouristSidebar from "./TouristSidebar";

vi.mock("../guide/ModificationRequestsPanel", () => ({
  default: () => <div>modification-panel</div>,
}));

vi.mock("../guide/ItineraryStopsPanel", () => ({
  default: () => <div>stops-panel</div>,
}));

function LocationProbe() {
  const location = useLocation();
  return <p data-testid="location">{location.pathname}</p>;
}

function renderInRouter(ui, { path = "/" } = {}) {
  return render(
    <MemoryRouter initialEntries={[path]}>{ui}</MemoryRouter>
  );
}

describe("TouristSidebar", () => {
  it("highlights the active tab and notifies tab changes", async () => {
    const user = userEvent.setup();
    const onTabChange = vi.fn();

    renderInRouter(
      <TouristSidebar
        activeTab="reviews"
        onTabChange={onTabChange}
        onLogout={vi.fn()}
      />
    );

    expect(screen.getByRole("button", { name: "My Reviews" })).toHaveClass(
      "is-active"
    );

    await user.click(screen.getByRole("button", { name: "Requests" }));
    expect(onTabChange).toHaveBeenCalledWith("requests");
  });

  it("calls onLogout from the footer button", async () => {
    const user = userEvent.setup();
    const onLogout = vi.fn();

    renderInRouter(
      <TouristSidebar activeTab="itinerary" onTabChange={vi.fn()} onLogout={onLogout} />
    );

    await user.click(screen.getByRole("button", { name: "Logout" }));
    expect(onLogout).toHaveBeenCalledTimes(1);
  });
});

describe("JefeSidebar", () => {
  it("switches tabs and highlights the current one", async () => {
    const user = userEvent.setup();
    const onTabChange = vi.fn();

    renderInRouter(
      <JefeSidebar activeTab="validate" onTabChange={onTabChange} onLogout={vi.fn()} />
    );

    expect(
      screen.getByRole("button", { name: "Validate Itineraries" })
    ).toHaveClass("is-active");

    await user.click(screen.getByRole("button", { name: "Authorize Guides" }));
    expect(onTabChange).toHaveBeenCalledWith("authorize");
  });

  it("navigates to the reports page", async () => {
    const user = userEvent.setup();

    renderInRouter(
      <>
        <JefeSidebar activeTab="validate" onTabChange={vi.fn()} onLogout={vi.fn()} />
        <LocationProbe />
      </>
    );

    await user.click(screen.getByRole("button", { name: "Reports" }));
    expect(screen.getByTestId("location")).toHaveTextContent("/reports");
  });
});

describe("AdminSidebar", () => {
  it("switches between creation tabs", async () => {
    const user = userEvent.setup();
    const onTabChange = vi.fn();

    renderInRouter(
      <AdminSidebar activeTab="create-jefe" onTabChange={onTabChange} onLogout={vi.fn()} />
    );

    expect(
      screen.getByRole("button", { name: "Create Jefe de Operaciones" })
    ).toHaveClass("is-active");

    await user.click(
      screen.getByRole("button", { name: "Create Guia Turistico" })
    );
    expect(onTabChange).toHaveBeenCalledWith("create-guia");
  });
});

describe("GuideSidebar", () => {
  it("marks the current tab from router state", () => {
    renderInRouter(<GuideSidebar onLogout={vi.fn()} />, {
      path: "/guia/dashboard",
    });

    expect(screen.getByRole("button", { name: "My Itineraries" })).toHaveClass(
      "is-active"
    );
  });

  it("navigates to the other guides section", async () => {
    const user = userEvent.setup();

    renderInRouter(
      <>
        <GuideSidebar onLogout={vi.fn()} />
        <LocationProbe />
      </>,
      { path: "/guia/dashboard" }
    );

    await user.click(
      screen.getByRole("button", { name: "Other Guides' Itineraries" })
    );
    expect(screen.getByTestId("location")).toHaveTextContent("/guia/other-guides");
  });

  it("opens and closes the modification requests panel", async () => {
    const user = userEvent.setup();

    renderInRouter(<GuideSidebar onLogout={vi.fn()} />, {
      path: "/guia/dashboard",
    });

    const toggle = screen.getByRole("button", {
      name: "Modification Requests",
    });

    expect(screen.queryByText("modification-panel")).not.toBeInTheDocument();

    await user.click(toggle);
    expect(screen.getByText("modification-panel")).toBeInTheDocument();
    expect(toggle).toHaveAttribute("aria-pressed", "true");

    await user.click(toggle);
    expect(screen.queryByText("modification-panel")).not.toBeInTheDocument();
  });

  it("opens the itinerary stops panel", async () => {
    const user = userEvent.setup();

    renderInRouter(<GuideSidebar onLogout={vi.fn()} />, {
      path: "/guia/dashboard",
    });

    await user.click(screen.getByRole("button", { name: "Itinerary Stops" }));
    expect(screen.getByText("stops-panel")).toBeInTheDocument();
  });

  it("calls onLogout", async () => {
    const user = userEvent.setup();
    const onLogout = vi.fn();

    renderInRouter(<GuideSidebar onLogout={onLogout} />, {
      path: "/guia/dashboard",
    });

    await user.click(screen.getByRole("button", { name: "Logout" }));
    expect(onLogout).toHaveBeenCalledTimes(1);
  });
});

describe("DashboardSidebar shared rendering", () => {
  it("renders a custom footer node", () => {
    render(
      <MemoryRouter>
        <DashboardSidebar
          title="Menú"
          items={[]}
          footer={<button type="button">Salir</button>}
        />
      </MemoryRouter>
    );

    expect(screen.getByRole("button", { name: "Salir" })).toBeInTheDocument();
  });
});
