import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import RF01 from "./RF01";
import { obtenerItinerariosAutomaticosPorPaquete } from "../../services/reportesService";

vi.mock("../../services/reportesService", () => ({
  obtenerItinerariosAutomaticosPorPaquete: vi.fn(),
}));

vi.mock("../charts/BarGraph", () => ({
  default: ({ title }) => <p>chart: {title}</p>,
}));

vi.mock("../ExportButton", () => ({
  default: () => <button type="button">export</button>,
}));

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
  vi.mocked(obtenerItinerariosAutomaticosPorPaquete).mockReset();
});

describe("RF01 Generated Itineraries", () => {
  it("loads the default package and renders the table", async () => {
    obtenerItinerariosAutomaticosPorPaquete.mockResolvedValue(ROWS);

    render(<RF01 />);

    expect(
      screen.getByRole("heading", { name: "RF-01: Generated Itineraries" })
    ).toBeInTheDocument();
    expect(
      screen.getByText("Loading generated itineraries report...")
    ).toBeInTheDocument();
    expect(await screen.findByText("Ruta Centro")).toBeInTheDocument();
    expect(obtenerItinerariosAutomaticosPorPaquete).toHaveBeenCalledWith("1");

    expect(screen.getByText("Laura")).toBeInTheDocument();
    expect(screen.getByText(/Visits: 50%/)).toBeInTheDocument();
    expect(screen.getByText(/Excursions: 25%/)).toBeInTheDocument();
    expect(screen.getAllByText(/Workshops: —/).length).toBeGreaterThanOrEqual(1);
    expect(screen.getByText(/Category Coverage: 80/)).toBeInTheDocument();
    expect(screen.getByText("chart: Activities per Generated Itinerary (Package #1)")).toBeInTheDocument();
  });

  it("shows an empty message", async () => {
    obtenerItinerariosAutomaticosPorPaquete.mockResolvedValue([]);

    render(<RF01 />);

    expect(
      await screen.findByText("No automatic itineraries found for package #1.")
    ).toBeInTheDocument();
    expect(screen.queryByText(/chart:/)).not.toBeInTheDocument();
  });

  it("treats a non-array response as empty", async () => {
    obtenerItinerariosAutomaticosPorPaquete.mockResolvedValue(null);

    render(<RF01 />);

    expect(
      await screen.findByText("No automatic itineraries found for package #1.")
    ).toBeInTheDocument();
  });

  it("shows the report error", async () => {
    obtenerItinerariosAutomaticosPorPaquete.mockRejectedValue(
      new Error("Servicio no disponible")
    );

    render(<RF01 />);

    expect(await screen.findByText("Servicio no disponible")).toBeInTheDocument();
    expect(screen.queryByRole("table")).not.toBeInTheDocument();
  });

  it("searches another package", async () => {
    const user = userEvent.setup();
    obtenerItinerariosAutomaticosPorPaquete.mockResolvedValue(ROWS);

    render(<RF01 />);
    await screen.findByText("Ruta Centro");

    const input = screen.getByLabelText(/Package ID/);
    await user.clear(input);
    await user.type(input, "5");
    await user.click(screen.getByRole("button", { name: "Search" }));

    await waitFor(() =>
      expect(obtenerItinerariosAutomaticosPorPaquete).toHaveBeenCalledWith("5")
    );
    expect(
      await screen.findByText(
        "chart: Activities per Generated Itinerary (Package #5)"
      )
    ).toBeInTheDocument();
    expect(obtenerItinerariosAutomaticosPorPaquete).toHaveBeenCalledTimes(2);
  });

  it("rejects an empty package id", async () => {
    const user = userEvent.setup();
    obtenerItinerariosAutomaticosPorPaquete.mockResolvedValue([]);

    render(<RF01 />);
    await screen.findByText("No automatic itineraries found for package #1.");

    await user.clear(screen.getByLabelText(/Package ID/));
    await user.click(screen.getByRole("button", { name: "Search" }));

    expect(
      screen.getByText("Please enter a valid Package ID.")
    ).toBeInTheDocument();
  });
});
