import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import TouristDashboard from "./TouristDashboardView";
import { cerrarSesion } from "../../services/sessionService";
import { obtenerMisItinerarios, obtenerMiPerfil } from "../../services/turistaService";

vi.mock("../../services/sessionService", () => ({ cerrarSesion: vi.fn() }));
vi.mock("../../services/turistaService", () => ({
  obtenerMisItinerarios: vi.fn(),
  obtenerMiPerfil: vi.fn(),
}));
vi.mock("../../components/dashboard/DashboardLayout", () => ({
  default: ({ sidebar, children }) => <div><div data-testid="sidebar">{sidebar}</div><main>{children}</main></div>,
}));
vi.mock("../../components/dashboard/TouristSidebar", () => ({
  default: ({ activeTab, onTabChange, onLogout }) => (
    <div>
      <span data-testid="active-tab">{activeTab}</span>
      <button type="button" onClick={() => onTabChange("itinerary")}>My Itinerary</button>
      <button type="button" onClick={() => onTabChange("group")}>My Travel Group</button>
      <button type="button" onClick={() => onTabChange("reviews")}>My Reviews</button>
      <button type="button" onClick={() => onTabChange("requests")}>Requests</button>
      <button type="button" onClick={onLogout}>Logout</button>
    </div>
  ),
}));
vi.mock("../../components/tourist/TouristItineraryTab", () => ({
  default: () => <div>itinerary-tab</div>,
}));
vi.mock("../../components/tourist/TouristGroupTab", () => ({
  default: ({ profile, loading, error }) => (
    <div>
      {loading && <span>group-loading</span>}
      {error && <span>{error}</span>}
      {profile?.grupoNombre && <span>group-name:{profile.grupoNombre}</span>}
      {(profile?.companerosDeGrupo ?? []).map((member) => (
        <span key={member.usuarioID}>group-member:{member.nombre}</span>
      ))}
      {!loading && !profile?.grupoNombre && <span>no-group-yet</span>}
    </div>
  ),
}));
vi.mock("../../components/tourist/TouristReview", () => ({
  default: ({ onCancel }) => <div>review-tab<button type="button" onClick={onCancel}>cancel-review</button></div>,
}));
vi.mock("../../components/tourist/ModificationRequest", () => ({
  default: ({ onCancel }) => <div>request-tab<button type="button" onClick={onCancel}>cancel-request</button></div>,
}));

beforeEach(() => {
  vi.mocked(cerrarSesion).mockReset();
  vi.mocked(obtenerMisItinerarios).mockReset().mockResolvedValue([]);
  vi.mocked(obtenerMiPerfil).mockReset().mockResolvedValue({});
});

describe("TouristDashboardView", () => {
  it("greets the tourist and explains when no itinerary is assigned", async () => {
    sessionStorage.setItem("nombre", "Lucía");
    render(<TouristDashboard />);
    expect(screen.getByText("Welcome back, Lucía")).toBeInTheDocument();
    expect(screen.getByText("itinerary-tab")).toBeInTheDocument();
    expect(screen.getByTestId("active-tab")).toHaveTextContent("itinerary");
    expect(await screen.findByText("You don't have an itinerary assigned yet")).toBeInTheDocument();
    expect(screen.getByText("You are not assigned to any guide yet")).toBeInTheDocument();
  });

  it("uses Tourist as the default name", async () => {
    render(<TouristDashboard />);
    expect(screen.getByText("Welcome back, Tourist")).toBeInTheDocument();
    await screen.findByText("You don't have an itinerary assigned yet");
  });

  it("shows the assigned itinerary", async () => {
    vi.mocked(obtenerMisItinerarios).mockResolvedValue([{ nombre: "Ruta Norte" }]);
    render(<TouristDashboard />);
    expect(await screen.findByText("My Trip: Ruta Norte")).toBeInTheDocument();
    expect(screen.queryByText("You don't have an itinerary assigned yet")).not.toBeInTheDocument();
    expect(screen.queryByText("You are not assigned to any guide yet")).not.toBeInTheDocument();
  });

  it("treats itinerary loading failure as no assigned itinerary", async () => {
    vi.mocked(obtenerMisItinerarios).mockRejectedValue(new Error("boom"));
    render(<TouristDashboard />);
    expect(await screen.findByText("You don't have an itinerary assigned yet")).toBeInTheDocument();
  });

  it("opens the travel group tab and shows the group members", async () => {
    const user = userEvent.setup();
    vi.mocked(obtenerMiPerfil).mockResolvedValue({
      nombre: "Marta",
      grupoNombre: "Familia García",
      companerosDeGrupo: [{ usuarioID: 8, nombre: "Ana" }, { usuarioID: 9, nombre: "Luis" }],
    });
    render(<TouristDashboard />);
    await user.click(screen.getByRole("button", { name: "My Travel Group" }));
    expect(screen.getByTestId("active-tab")).toHaveTextContent("group");
    expect(await screen.findByText("group-name:Familia García")).toBeInTheDocument();
    expect(screen.getByText("group-member:Ana")).toBeInTheDocument();
    expect(screen.getByText("group-member:Luis")).toBeInTheDocument();
  });

  it("shows the empty group state in the travel group tab", async () => {
    const user = userEvent.setup();
    vi.mocked(obtenerMiPerfil).mockResolvedValue({ grupoNombre: null, companerosDeGrupo: [] });
    render(<TouristDashboard />);
    await user.click(screen.getByRole("button", { name: "My Travel Group" }));
    expect(await screen.findByText("no-group-yet")).toBeInTheDocument();
  });

  it("navigates to reviews and returns with onCancel", async () => {
    const user = userEvent.setup();
    render(<TouristDashboard />);
    await user.click(screen.getByRole("button", { name: "My Reviews" }));
    expect(screen.getByTestId("active-tab")).toHaveTextContent("reviews");
    expect(screen.getByText("Rate your experience")).toBeInTheDocument();
    expect(screen.getByText("review-tab")).toBeInTheDocument();
    await user.click(screen.getByRole("button", { name: "cancel-review" }));
    expect(screen.getByTestId("active-tab")).toHaveTextContent("itinerary");
    expect(screen.getByText("itinerary-tab")).toBeInTheDocument();
  });

  it("navigates to requests and returns with onCancel", async () => {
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

  it("logs out from the sidebar", async () => {
    const user = userEvent.setup();
    render(<TouristDashboard />);
    await user.click(screen.getByRole("button", { name: "Logout" }));
    expect(cerrarSesion).toHaveBeenCalledTimes(1);
  });
});
