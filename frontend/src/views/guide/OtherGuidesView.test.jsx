import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";

import OtherGuidesView from "./OtherGuidesView";

const mocks = vi.hoisted(() => ({
  hookState: {
    itineraries: [],
    loading: false,
    error: "",
  },
  cerrarSesion: vi.fn(),
  navigate: vi.fn(),
}));

vi.mock("../../hooks/guide/useOtherGuidesItineraries", () => ({
  useOtherGuidesItineraries: () => mocks.hookState,
}));

vi.mock("../../services/sessionService", () => ({
  cerrarSesion: mocks.cerrarSesion,
}));

vi.mock("react-router-dom", async (importOriginal) => {
  const actual = await importOriginal();
  return {
    ...actual,
    useNavigate: () => mocks.navigate,
  };
});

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

vi.mock("../../components/ExportButton", () => ({
  default: ({ elementId, fileName }) => (
    <button type="button">
      export {elementId} {fileName}
    </button>
  ),
}));

vi.mock("../../components/guide/itineraries/GuideItineraryList", () => ({
  default: ({ itineraries, emptyMessage, showGuide, onViewDetails }) => (
    <div>
      other-guides-list
      <span data-testid="list-count">{itineraries.length}</span>
      <span data-testid="empty-message">{emptyMessage}</span>
      <span data-testid="show-guide">{String(showGuide)}</span>
      <button type="button" onClick={() => onViewDetails(9)}>
        view-first
      </button>
    </div>
  ),
}));

function renderView() {
  return render(
    <MemoryRouter>
      <OtherGuidesView />
    </MemoryRouter>
  );
}

beforeEach(() => {
  vi.clearAllMocks();
  Object.assign(mocks.hookState, {
    itineraries: [],
    loading: false,
    error: "",
  });
});

describe("OtherGuidesView", () => {
  it("muestra el título, exportación y la lista de itinerarios", () => {
    mocks.hookState.itineraries = [{ itinerarioID: 1 }, { itinerarioID: 2 }];

    renderView();

    expect(
      screen.getByRole("heading", { name: "Other Guides' Itineraries" })
    ).toBeInTheDocument();
    expect(
      screen.getByRole("button", {
        name: "export itineraries-list Other-guides-itineraries.pdf",
      })
    ).toBeInTheDocument();
    expect(screen.getByTestId("list-count")).toHaveTextContent("2");
    expect(screen.getByTestId("show-guide")).toHaveTextContent("true");
    expect(screen.getByTestId("empty-message")).toHaveTextContent(
      "No itineraries from other guides found."
    );
  });

  it("navega al detalle del itinerario", async () => {
    const user = userEvent.setup();
    renderView();

    await user.click(screen.getByRole("button", { name: "view-first" }));

    expect(mocks.navigate).toHaveBeenCalledWith("/guia/itinerary/9");
  });

  it("muestra el error y oculta la lista", () => {
    mocks.hookState.error = "No se pudieron cargar";

    renderView();

    expect(screen.getByText("No se pudieron cargar")).toBeInTheDocument();
    expect(screen.queryByText("other-guides-list")).not.toBeInTheDocument();
  });

  it("cierra sesión desde el sidebar", async () => {
    const user = userEvent.setup();
    renderView();

    await user.click(screen.getByRole("button", { name: "Logout" }));

    expect(mocks.cerrarSesion).toHaveBeenCalledTimes(1);
  });
});
