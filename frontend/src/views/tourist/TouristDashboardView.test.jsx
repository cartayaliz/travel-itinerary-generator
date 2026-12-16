import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import TouristDashboard from "./TouristDashboardView";
import { cerrarSesion } from "../../services/sessionService";
import { obtenerMisItinerarios, obtenerMiPerfil } from "../../services/turistaService";

vi.mock("../../services/sessionService", () => ({
  cerrarSesion: vi.fn(),
}));

vi.mock("../../services/turistaService", () => ({
  obtenerMisItinerarios: vi.fn(),
  obtenerMiPerfil: vi.fn(),
}));

vi.mock("../../components/dashboard/DashboardLayout", () => ({
  default: ({ sidebar, children }) => (
    <div>
      <div data-testid="sidebar">{sidebar}</div>
      <main>{children}</main>
    </div>
  ),
}));

vi.mock("../../components/dashboard/TouristSidebar", () => ({
  default: ({ activeTab, onTabChange, onLogout }) => (
    <div>
      <span data-testid="active-tab">{activeTab}</span>
      <button type="button" onClick={() => onTabChange("itinerary")}>
        My Itinerary
      </button>
      <button type="button" onClick={() => onTabChange("reviews")}>
        My Reviews
      </button>
      <button type="button" onClick={() => onTabChange("requests")}>
        Requests
      </button>
      <button type="button" onClick={onLogout}>
        Logout
      </button>
    </div>
  ),
}));

vi.mock("../../components/tourist/TouristItineraryTab", () => ({
  default: () => <div>itinerary-tab</div>,
}));

vi.mock("../../components/tourist/TouristReview", () => ({
  default: ({ onCancel }) => (
    <div>
      review-tab
      <button type="button" onClick={onCancel}>
        cancel-review
      </button>
    </div>
  ),
}));

vi.mock("../../components/tourist/ModificationRequest", () => ({
  default: ({ onCancel }) => (
    <div>
      request-tab
      <button type="button" onClick={onCancel}>
        cancel-request
      </button>
    </div>
  ),
}));

beforeEach(() => {
  vi.mocked(cerrarSesion).mockReset();
  vi.mocked(obtenerMisItinerarios).mockReset();
  vi.mocked(obtenerMisItinerarios).mockResolvedValue([]);
  vi.mocked(obtenerMiPerfil).mockReset();
  vi.mocked(obtenerMiPerfil).mockResolvedValue({});
});

describe("TouristDashboardView", () => {
  it("saluda al turista y avisa cuando no tiene itinerario asignado", async () => {
    localStorage.setItem("nombre", "Lucía");

    render(<TouristDashboard />);

    expect(screen.getByText("Welcome back, Lucía")).toBeInTheDocument();
    expect(screen.getByText("itinerary-tab")).toBeInTheDocument();
    expect(screen.getByTestId("active-tab")).toHaveTextContent("itinerary");
    expect(
      await screen.findByText("You don't have an itinerary assigned yet")
    ).toBeInTheDocument();
    expect(
      screen.getByText("You are not assigned to any guide yet")
    ).toBeInTheDocument();
  });

  it("usa 'Tourist' como nombre por defecto", async () => {
    render(<TouristDashboard />);

    expect(screen.getByText("Welcome back, Tourist")).toBeInTheDocument();
    await screen.findByText("You don't have an itinerary assigned yet");
  });

  it("muestra el itinerario asignado", async () => {
    vi.mocked(obtenerMisItinerarios).mockResolvedValue([
      { nombre: "Ruta Norte" },
    ]);

    render(<TouristDashboard />);

    expect(await screen.findByText("My Trip: Ruta Norte")).toBeInTheDocument();
    expect(
      screen.queryByText("You don't have an itinerary assigned yet")
    ).not.toBeInTheDocument();
    expect(
      screen.queryByText("You are not assigned to any guide yet")
    ).not.toBeInTheDocument();
  });

  it("trata un fallo de carga como turista sin itinerario", async () => {
    vi.mocked(obtenerMisItinerarios).mockRejectedValue(new Error("boom"));

    render(<TouristDashboard />);

    expect(
      await screen.findByText("You don't have an itinerary assigned yet")
    ).toBeInTheDocument();
  });

  it("muestra el grupo de viaje del perfil", async () => {
    vi.mocked(obtenerMiPerfil).mockResolvedValue({
      grupoNombre: "Familia García",
    });

    render(<TouristDashboard />);

    expect(
      await screen.findByText("Travel group: Familia García")
    ).toBeInTheDocument();
  });

  it("avisa cuando el turista aún no tiene grupo de viaje", async () => {
    vi.mocked(obtenerMiPerfil).mockResolvedValue({});

    render(<TouristDashboard />);

    expect(
      await screen.findByText("Travel group: none yet")
    ).toBeInTheDocument();
  });

  it("navega a reviews y vuelve con onCancel", async () => {
    const user = userEvent.setup();

    render(<TouristDashboard />);

    await user.click(screen.getByRole("button", { name: "My Reviews" }));

    expect(screen.getByTestId("active-tab")).toHaveTextContent("reviews");
    expect(screen.getByText("Rate your experience")).toBeInTheDocument();
    expect(screen.getByText("review-tab")).toBeInTheDocument();
    expect(screen.queryByText("itinerary-tab")).not.toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "cancel-review" }));

    expect(screen.getByTestId("active-tab")).toHaveTextContent("itinerary");
    expect(screen.getByText("itinerary-tab")).toBeInTheDocument();
  });

  it("navega a requests y vuelve con onCancel", async () => {
    const user = userEvent.setup();

    render(<TouristDashboard />);

    await user.click(screen.getByRole("button", { name: "Requests" }));

    expect(screen.getByTestId("active-tab")).toHaveTextContent("requests");
    expect(screen.getByText("Request a modification")).toBeInTheDocument();
    expect(screen.getByText("request-tab")).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "cancel-request" }));

    expect(screen.getByTestId("active-tab")).toHaveTextContent("itinerary");
    expect(screen.getByText("itinerary-tab")).toBeInTheDocument();
  });

  it("cierra sesión desde el sidebar", async () => {
    const user = userEvent.setup();

    render(<TouristDashboard />);
    await user.click(screen.getByRole("button", { name: "Logout" }));

    expect(cerrarSesion).toHaveBeenCalledTimes(1);
  });
});
