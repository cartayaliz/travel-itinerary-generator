import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter, Route, Routes } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";

import ItineraryDetail from "./ItineraryDetailView";

const mocks = vi.hoisted(() => ({
  hookState: {
    itinerary: null,
    stops: [],
    loading: false,
    error: "",
  },
  cerrarSesion: vi.fn(),
  navigate: vi.fn(),
}));

vi.mock("../../hooks/guide/useGuideItineraryDetail", () => ({
  useGuideItineraryDetail: () => mocks.hookState,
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

function renderView() {
  return render(
    <MemoryRouter initialEntries={["/guia/itinerary/5"]}>
      <Routes>
        <Route path="/guia/itinerary/:id" element={<ItineraryDetail />} />
      </Routes>
    </MemoryRouter>
  );
}

beforeEach(() => {
  vi.clearAllMocks();
  Object.assign(mocks.hookState, {
    itinerary: null,
    stops: [],
    loading: false,
    error: "",
  });
});

describe("ItineraryDetailView", () => {
  it("muestra la carga", () => {
    mocks.hookState.loading = true;

    renderView();

    expect(screen.getByText("Loading itinerary details...")).toBeInTheDocument();
    expect(
      screen.getByRole("heading", { name: "Itinerary Details" })
    ).toBeInTheDocument();
  });

  it("muestra el error y permite volver al dashboard", async () => {
    const user = userEvent.setup();
    mocks.hookState.error = "No encontrado";

    renderView();

    expect(screen.getByText("No encontrado")).toBeInTheDocument();

    await user.click(
      screen.getByRole("button", { name: "Back to Dashboard" })
    );
    expect(mocks.navigate).toHaveBeenCalledWith("/guia/dashboard");
  });

  it("pinta los datos del itinerario y el nombre del guía", () => {
    mocks.hookState.itinerary = {
      nombre: "Ruta Norte",
      nombreGuia: "Ana",
      cantidadActividades: 3,
      fechaCreacion: "2026-03-05T10:00:00Z",
      estado: "Aprobado",
    };

    renderView();

    expect(
      screen.getByRole("heading", { name: "Ruta Norte" })
    ).toBeInTheDocument();
    expect(screen.getByText("Guide: Ana")).toBeInTheDocument();
    expect(screen.getByText(/Created:/)).toBeInTheDocument();
    expect(screen.getByText("Aprobado")).toHaveClass("status", "approved");
    expect(screen.getByText(/Total activities:/)).toHaveTextContent(
      "Total activities: 3"
    );
  });

  it("usa el id del guía si no hay nombre y fecha inválida", () => {
    mocks.hookState.itinerary = {
      nombre: "Ruta",
      guiaID: 7,
      fechaCreacion: "no-es-fecha",
      status: "Pendiente",
    };

    renderView();

    expect(screen.getByText("Guide: Guide #7")).toBeInTheDocument();
    expect(screen.getByText("Created: —")).toBeInTheDocument();
    expect(screen.getByText("Pendiente")).toHaveClass("status");
  });

  it("muestra un aviso cuando el itinerario requiere ajustes", () => {
    mocks.hookState.itinerary = {
      nombre: "Ruta",
      estado: "RequiereAjustes",
      observaciones: "Cambia el orden",
    };

    renderView();

    expect(
      screen.getByText(
        'El Jefe de Operaciones ha solicitado cambios: "Cambia el orden"'
      )
    ).toBeInTheDocument();
    expect(screen.getByText("RequiereAjustes")).toHaveClass("pending");
  });

  it("lista las paradas con sus horarios, tipo y esfuerzo", () => {
    mocks.hookState.itinerary = { nombre: "Ruta", cantidadActividades: 3 };
    mocks.hookState.stops = [
      {
        paradaID: 1,
        nombre: "Museo",
        horaInicio: "09:30:00",
        tipoActividad: "Visita",
        nivelEsfuerzo: "Bajo",
      },
      {
        paradaID: 2,
        nombre: "Parque",
        horarioApertura: "08:00:00",
        horarioCierre: "18:00:00",
      },
      { paradaID: 3, nombre: "Playa" },
    ];

    renderView();

    expect(screen.getByText("Museo")).toBeInTheDocument();
    expect(screen.getByText("Start: 09:30")).toBeInTheDocument();
    expect(screen.getByText("Type: Visita")).toBeInTheDocument();
    expect(screen.getByText(/Effort: Bajo/)).toBeInTheDocument();
    expect(screen.getByText("Hours: 08:00 - 18:00")).toBeInTheDocument();
    expect(screen.getByText("Schedule not available")).toBeInTheDocument();
    expect(screen.getByText("Stop 3")).toBeInTheDocument();
  });

  it("avisa cuando no hay paradas asignadas", () => {
    mocks.hookState.itinerary = { nombre: "Ruta", cantidadActividades: 0 };

    renderView();

    expect(
      screen.getByText("This itinerary has no assigned stops yet.")
    ).toBeInTheDocument();
  });

  it("vuelve atrás y cierra sesión", async () => {
    const user = userEvent.setup();
    mocks.hookState.itinerary = { nombre: "Ruta" };

    renderView();

    await user.click(screen.getByRole("button", { name: "← Back" }));
    expect(mocks.navigate).toHaveBeenCalledWith(-1);

    await user.click(screen.getByRole("button", { name: "Logout" }));
    expect(mocks.cerrarSesion).toHaveBeenCalledTimes(1);
  });
});
