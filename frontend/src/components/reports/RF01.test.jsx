import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import RF01 from "./RF01";
import {
  obtenerPaquetes,
  obtenerItinerariosAutomaticosPorPaquete,
} from "../../services/reportesService";

vi.mock("../../services/reportesService", () => ({
  obtenerPaquetes: vi.fn(),
  obtenerItinerariosAutomaticosPorPaquete: vi.fn(),
}));

vi.mock("../charts/BarGraph", () => ({
  default: ({ title }) => <p>chart: {title}</p>,
}));

vi.mock("../ExportButton", () => ({
  default: () => <button type="button">export</button>,
}));

const PAQUETES = [
  {
    paqueteID: 1,
    nombre: "Paquete Uno",
  },
  {
    paqueteID: 5,
    nombre: "Paquete Cinco",
  },
];

const ROWS = [
  {
    itinerarioID: 1,
    nombreItinerario: "Ruta Centro",
    nombreCreador: "Laura",
    fechaCreacion: "2026-01-15T10:00:00",
    cantidadActividades: 5,
    proporcionVisitas: 0.5,
    proporcionExcursiones: 0.25,
    proporcionTalleres: null,
    coberturaCategorias: 80,
  },
  {
    itinerarioID: 2,
    fechaCreacion: "not-a-date",
    cantidadActividades: null,
  },
];

beforeEach(() => {
  vi.mocked(obtenerPaquetes).mockReset();
  vi.mocked(obtenerItinerariosAutomaticosPorPaquete).mockReset();

  vi.mocked(obtenerPaquetes).mockResolvedValue(PAQUETES);
  vi.mocked(obtenerItinerariosAutomaticosPorPaquete).mockResolvedValue(ROWS);
});

describe("RF01 Generated Itineraries", () => {
  it("loads the default package and renders the table", async () => {
    render(<RF01 />);

    expect(
      screen.getByRole("heading", { name: "RF-01: Generated Itineraries" })
    ).toBeInTheDocument();

    expect(
      await screen.findByText("Ruta Centro")
    ).toBeInTheDocument();

    expect(obtenerPaquetes).toHaveBeenCalled();

    expect(obtenerItinerariosAutomaticosPorPaquete).toHaveBeenCalledWith("1");

    expect(screen.getByText("Laura")).toBeInTheDocument();
    expect(screen.getByText(/Visits: 50%/)).toBeInTheDocument();
    expect(screen.getByText(/Excursions: 25%/)).toBeInTheDocument();

    expect(
      screen.getAllByText(/Workshops: —/).length
    ).toBeGreaterThanOrEqual(1);

    expect(
      screen.getByText(/Category coverage: 80/i)
    ).toBeInTheDocument();

    expect(
      screen.getByText(
        "chart: Activities per Generated Itinerary (Paquete Uno)"
      )
    ).toBeInTheDocument();
  });

  it("shows an empty message", async () => {
    vi.mocked(obtenerItinerariosAutomaticosPorPaquete).mockResolvedValue([]);

    render(<RF01 />);

    expect(
      await screen.findByText(
        "No automatic itineraries found for Paquete Uno."
      )
    ).toBeInTheDocument();

    expect(screen.queryByText(/chart:/)).not.toBeInTheDocument();
  });

  it("treats a non-array response as empty", async () => {
    vi.mocked(obtenerItinerariosAutomaticosPorPaquete).mockResolvedValue(null);

    render(<RF01 />);

    expect(
      await screen.findByText(
        "No automatic itineraries found for Paquete Uno."
      )
    ).toBeInTheDocument();
  });

  it("shows the report error", async () => {
    vi.mocked(obtenerItinerariosAutomaticosPorPaquete).mockRejectedValue(
      new Error("Servicio no disponible")
    );

    render(<RF01 />);

    expect(
      await screen.findByText("Servicio no disponible")
    ).toBeInTheDocument();

    expect(screen.queryByRole("table")).not.toBeInTheDocument();
  });

  it("shows the package loading error", async () => {
    vi.mocked(obtenerPaquetes).mockRejectedValue(
      new Error("Error al cargar paquetes")
    );

    render(<RF01 />);

    expect(
      await screen.findByText("Error al cargar paquetes")
    ).toBeInTheDocument();

    expect(
      obtenerItinerariosAutomaticosPorPaquete
    ).not.toHaveBeenCalled();
  });

  it("loads another package when selected", async () => {
    const user = userEvent.setup();

    render(<RF01 />);

    await screen.findByText("Ruta Centro");

    const selector = screen.getByRole("combobox", {
      name: "Tourist Package:",
    });

    await user.selectOptions(selector, "5");

    await waitFor(() =>
      expect(obtenerItinerariosAutomaticosPorPaquete).toHaveBeenCalledWith("5")
    );

    expect(
      await screen.findByText(
        "chart: Activities per Generated Itinerary (Paquete Cinco)"
      )
    ).toBeInTheDocument();

    expect(
      obtenerItinerariosAutomaticosPorPaquete
    ).toHaveBeenCalledTimes(2);
  });
});
