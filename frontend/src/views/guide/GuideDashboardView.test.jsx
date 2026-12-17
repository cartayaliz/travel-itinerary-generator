import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";

import GuideDashboard from "./GuideDashboardView";

const mocks = vi.hoisted(() => ({
  hookState: {
    itineraries: [],
    loading: false,
    saving: false,
    error: "",
    success: "",
    selectedItinerary: null,
    assignedStops: [],
    detailLoading: false,
    createItinerary: vi.fn(),
    viewItineraryDetails: vi.fn(),
    closeItineraryDetails: vi.fn(),
    assignStopsToItinerary: vi.fn(),
  },
  cerrarSesion: vi.fn(),
}));

vi.mock("../../hooks/guide/useGuideItineraries", () => ({
  useGuideItineraries: () => mocks.hookState,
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

vi.mock("../../components/dashboard/GuideSidebar", () => ({
  default: ({ onLogout }) => (
    <div>
      <span>guide-sidebar</span>
      <button type="button" onClick={onLogout}>
        Logout
      </button>
    </div>
  ),
}));

vi.mock("../../components/guide/MyItinerariesTab", () => ({
  default: ({ itineraries, onCreateItinerary }) => (
    <div>
      my-itineraries-tab
      <span data-testid="my-count">{itineraries.length}</span>
      <button type="button" onClick={() => onCreateItinerary({ nombre: "x" })}>
        create
      </button>
    </div>
  ),
}));

vi.mock("../../components/guide/CreateActivityTab", () => ({
  default: () => <div>create-activity-tab</div>,
}));

vi.mock("../../components/guide/ProfileTab", () => ({
  default: () => <div>profile-tab</div>,
}));

vi.mock("../../components/guide/AssignTouristPackageForm", () => ({
  default: () => <div>assign-packages-tab</div>,
}));

vi.mock("../../components/guide/AssignItineraryTouristForm", () => ({
  default: ({ itineraries }) => (
    <div>
      assign-tourists-tab
      <span data-testid="assign-count">{itineraries.length}</span>
    </div>
  ),
}));

vi.mock("../../components/guide/UnassignItineraryTouristForm", () => ({
  default: ({ itineraries }) => (
    <div>
      unassign-tourists-tab
      <span data-testid="unassign-count">{itineraries.length}</span>
    </div>
  ),
}));

function renderView({ tab } = {}) {
  return render(
    <MemoryRouter
      initialEntries={[
        {
          pathname: "/guia/dashboard",
          state: tab ? { tab } : undefined,
        },
      ]}
    >
      <GuideDashboard />
    </MemoryRouter>
  );
}

beforeEach(() => {
  vi.clearAllMocks();
  Object.assign(mocks.hookState, {
    itineraries: [],
    loading: false,
    saving: false,
    error: "",
    success: "",
    selectedItinerary: null,
    assignedStops: [],
    detailLoading: false,
  });
});

describe("GuideDashboardView", () => {
  it("abre My Itineraries por defecto y pasa los datos del hook", async () => {
    const user = userEvent.setup();
    sessionStorage.setItem("nombre", "Ana");
    mocks.hookState.itineraries = [{ itinerarioID: 1, nombre: "Ruta Norte" }];

    renderView();

    expect(screen.getByText("Welcome back, Ana")).toBeInTheDocument();
    expect(screen.getByText("my-itineraries-tab")).toBeInTheDocument();
    expect(screen.getByTestId("my-count")).toHaveTextContent("1");

    await user.click(screen.getByRole("button", { name: "create" }));
    expect(mocks.hookState.createItinerary).toHaveBeenCalledWith({
      nombre: "x",
    });
  });

  it.each([
    ["Create Activity", "create-activity-tab"],
    ["Profile", "profile-tab"],
    ["Assign Packages", "assign-packages-tab"],
  ])("muestra la pestaña %s", (tab, expectedText) => {
    renderView({ tab });

    expect(screen.getByText(expectedText)).toBeInTheDocument();
    expect(screen.queryByText("my-itineraries-tab")).not.toBeInTheDocument();
  });

  it("pasa los itinerarios a la asignación de turistas", () => {
    mocks.hookState.itineraries = [
      { itinerarioID: 1, nombre: "Ruta Norte" },
      { itinerarioID: 2, nombre: "Ruta Sur" },
    ];

    renderView({ tab: "Assign Tourists" });

    expect(screen.getByText("assign-tourists-tab")).toBeInTheDocument();
    expect(screen.getByTestId("assign-count")).toHaveTextContent("2");
  });

  it("muestra el error del hook", () => {
    mocks.hookState.error = "No se pudieron cargar los itinerarios";

    renderView();

    expect(
      screen.getByText("No se pudieron cargar los itinerarios")
    ).toBeInTheDocument();
  });

  it("muestra el éxito del hook", () => {
    mocks.hookState.success = "Itinerary created successfully!";

    renderView();

    expect(
      screen.getByText("Itinerary created successfully!")
    ).toBeInTheDocument();
  });

  it("cierra el detalle al cambiar a otra pestaña", async () => {
    mocks.hookState.selectedItinerary = { itinerarioID: 1 };

    renderView({ tab: "Create Activity" });

    await waitFor(() =>
      expect(mocks.hookState.closeItineraryDetails).toHaveBeenCalledTimes(1)
    );
  });

  it("no cierra el detalle mientras sigues en My Itineraries", async () => {
    mocks.hookState.selectedItinerary = { itinerarioID: 1 };

    renderView();

    await waitFor(() =>
      expect(mocks.hookState.closeItineraryDetails).not.toHaveBeenCalled()
    );
  });

  it("cierra sesión desde el sidebar", async () => {
    const user = userEvent.setup();

    renderView();
    await user.click(screen.getByRole("button", { name: "Logout" }));

    expect(mocks.cerrarSesion).toHaveBeenCalledTimes(1);
  });
});
