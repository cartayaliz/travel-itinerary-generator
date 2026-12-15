import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import GuideSidebar from "./GuideSidebar";

const mocks = vi.hoisted(() => ({
  navigate: vi.fn(),
  location: { pathname: "/guia/dashboard", state: { tab: "My Itineraries" } },
}));

vi.mock("react-router-dom", async (importOriginal) => {
  const actual = await importOriginal();
  return {
    ...actual,
    useNavigate: () => mocks.navigate,
    useLocation: () => mocks.location,
  };
});

vi.mock("../guide/ModificationRequestsPanel", () => ({
  default: ({ onClose }) => (
    <div>
      modification-requests-panel
      <button type="button" onClick={onClose}>
        close-requests
      </button>
    </div>
  ),
}));

vi.mock("../guide/ItineraryStopsPanel", () => ({
  default: ({ onClose }) => (
    <div>
      itinerary-stops-panel
      <button type="button" onClick={onClose}>
        close-stops
      </button>
    </div>
  ),
}));

beforeEach(() => {
  vi.clearAllMocks();
  mocks.location = {
    pathname: "/guia/dashboard",
    state: { tab: "My Itineraries" },
  };
});

describe("GuideSidebar", () => {
  it("muestra el menú y marca la pestaña activa del dashboard", () => {
    render(<GuideSidebar onLogout={vi.fn()} />);

    expect(
      screen.getByRole("heading", { name: "Guide Menu" })
    ).toBeInTheDocument();
    expect(
      screen.getByRole("button", { name: "My Itineraries" })
    ).toHaveAttribute("aria-pressed", "true");
    expect(
      screen.queryByText("modification-requests-panel")
    ).not.toBeInTheDocument();
  });

  it("navega entre las pestañas del dashboard", async () => {
    const user = userEvent.setup();
    render(<GuideSidebar onLogout={vi.fn()} />);

    await user.click(screen.getByRole("button", { name: "Create Activity" }));
    expect(mocks.navigate).toHaveBeenCalledWith("/guia/dashboard", {
      state: { tab: "Create Activity" },
    });

    await user.click(screen.getByRole("button", { name: "Assign Tourists" }));
    expect(mocks.navigate).toHaveBeenCalledWith("/guia/dashboard", {
      state: { tab: "Assign Tourists" },
    });

    await user.click(screen.getByRole("button", { name: "My Itineraries" }));
    expect(mocks.navigate).toHaveBeenCalledWith("/guia/dashboard", {
      state: { tab: "My Itineraries" },
    });

    await user.click(screen.getByRole("button", { name: "Assign Packages" }));
    expect(mocks.navigate).toHaveBeenCalledWith("/guia/dashboard", {
      state: { tab: "Assign Packages" },
    });

    await user.click(screen.getByRole("button", { name: "Profile" }));
    expect(mocks.navigate).toHaveBeenCalledWith("/guia/dashboard", {
      state: { tab: "Profile" },
    });

    await user.click(screen.getByRole("button", { name: "Unassign Tourists" }));
    expect(mocks.navigate).toHaveBeenCalledWith("/guia/dashboard", {
      state: { tab: "Unassign Tourists" },
    });
  });

  it("navega a los itinerarios de otros guías", async () => {
    const user = userEvent.setup();
    render(<GuideSidebar onLogout={vi.fn()} />);

    await user.click(
      screen.getByRole("button", { name: "Other Guides' Itineraries" })
    );
    expect(mocks.navigate).toHaveBeenCalledWith("/guia/other-guides");
  });

  it("marca Other Guides como activo en su sección", () => {
    mocks.location = { pathname: "/guia/other-guides", state: null };

    render(<GuideSidebar onLogout={vi.fn()} />);

    expect(
      screen.getByRole("button", { name: "Other Guides' Itineraries" })
    ).toHaveAttribute("aria-pressed", "true");
  });

  it("marca Other Guides como activo en el detalle de un itinerario", () => {
    mocks.location = { pathname: "/guia/itinerary/5", state: null };

    render(<GuideSidebar onLogout={vi.fn()} />);

    expect(
      screen.getByRole("button", { name: "Other Guides' Itineraries" })
    ).toHaveAttribute("aria-pressed", "true");
  });

  it("abre y cierra el panel de solicitudes", async () => {
    const user = userEvent.setup();
    render(<GuideSidebar onLogout={vi.fn()} />);

    await user.click(
      screen.getByRole("button", { name: "Modification Requests" })
    );
    expect(
      screen.getByText("modification-requests-panel")
    ).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "close-requests" }));
    expect(
      screen.queryByText("modification-requests-panel")
    ).not.toBeInTheDocument();
  });

  it("abre y cierra el panel de paradas", async () => {
    const user = userEvent.setup();
    render(<GuideSidebar onLogout={vi.fn()} />);

    await user.click(screen.getByRole("button", { name: "Itinerary Stops" }));
    expect(screen.getByText("itinerary-stops-panel")).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "close-stops" }));
    expect(
      screen.queryByText("itinerary-stops-panel")
    ).not.toBeInTheDocument();
  });

  it("cierra sesión", async () => {
    const user = userEvent.setup();
    const onLogout = vi.fn();
    render(<GuideSidebar onLogout={onLogout} />);

    await user.click(screen.getByRole("button", { name: "Logout" }));
    expect(onLogout).toHaveBeenCalledTimes(1);
  });
});
