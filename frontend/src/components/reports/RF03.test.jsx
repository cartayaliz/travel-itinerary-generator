import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import RF03 from "./RF03";
import { obtenerItinerariosValidadosPorJefe } from "../../services/reportesService";

vi.mock("../../services/reportesService", () => ({
  obtenerItinerariosValidadosPorJefe: vi.fn(),
}));

vi.mock("../charts/BarGraph", () => ({
  default: ({ data, title }) => (
    <div>
      chart: {title}
      <span data-testid="chart-points">{data.length}</span>
    </div>
  ),
}));

vi.mock("../ExportButton", () => ({
  default: () => <button type="button">export</button>,
}));

const ROWS = [
  {
    itinerarioID: 1,
    nombreItinerario: "Ruta Centro",
    fechaCreacion: "2026-01-15T10:00:00",
    fechaValidacion: "2026-02-01T10:00:00",
    observaciones: "Todo bien",
    estadoValidacion: "Approved",
  },
  {
    itinerarioID: 2,
    fechaCreacion: "not-a-date",
    fechaValidacion: null,
    estadoValidacion: "Pendiente",
  },
];

beforeEach(() => {
  vi.mocked(obtenerItinerariosValidadosPorJefe).mockReset();
  vi.mocked(obtenerItinerariosValidadosPorJefe).mockResolvedValue(ROWS);
});

describe("RF03 Validation Audit", () => {
  it("carga el reporte por defecto del jefe 1 y pinta la tabla", async () => {
    render(<RF03 />);

    expect(
      screen.getByRole("heading", { name: "RF-03: Validation Audit" })
    ).toBeInTheDocument();
    expect(screen.getByText("Loading validation audit report...")).toBeInTheDocument();

    await waitFor(() =>
      expect(obtenerItinerariosValidadosPorJefe).toHaveBeenCalledWith("1")
    );

    expect(await screen.findByText("Ruta Centro")).toBeInTheDocument();
    expect(screen.getByText("Itinerary #2")).toBeInTheDocument();
    expect(screen.getByText("Todo bien")).toBeInTheDocument();
    expect(screen.getByText("not-a-date")).toBeInTheDocument();
    expect(screen.getByText("Approved")).toHaveClass("approved");
    expect(screen.getByText("Pendiente")).toHaveClass("pending");
    expect(screen.getByTestId("chart-points")).toHaveTextContent("2");
  });

  it("muestra el estado vacío", async () => {
    vi.mocked(obtenerItinerariosValidadosPorJefe).mockResolvedValue([]);

    render(<RF03 />);

    expect(
      await screen.findByText(
        "No validation records found for Operations Manager #1."
      )
    ).toBeInTheDocument();
    expect(screen.queryByText(/Itineraries by Validation Status/)).not.toBeInTheDocument();
  });

  it("muestra el error del servicio", async () => {
    vi.mocked(obtenerItinerariosValidadosPorJefe).mockRejectedValue(
      new Error("sin datos")
    );

    render(<RF03 />);

    expect(await screen.findByText("sin datos")).toBeInTheDocument();
  });

  it("usa el mensaje de error por defecto y no muestra la tabla", async () => {
    vi.mocked(obtenerItinerariosValidadosPorJefe).mockRejectedValue({});

    render(<RF03 />);

    expect(
      await screen.findByText("Error loading validation audit report.")
    ).toBeInTheDocument();
    expect(screen.queryByText("Ruta Centro")).not.toBeInTheDocument();
  });

  it("busca por otro jefe al enviar el formulario", async () => {
    const user = userEvent.setup();
    render(<RF03 />);
    await screen.findByText("Ruta Centro");

    const input = screen.getByLabelText("Operations Manager ID:");
    await user.clear(input);
    await user.type(input, "7");
    await user.click(screen.getByRole("button", { name: "Search" }));

    await waitFor(() =>
      expect(obtenerItinerariosValidadosPorJefe).toHaveBeenCalledWith("7")
    );
  });

  it("exige un id al buscar", async () => {
    const user = userEvent.setup();
    render(<RF03 />);
    await screen.findByText("Ruta Centro");

    const input = screen.getByLabelText("Operations Manager ID:");
    await user.clear(input);
    await user.click(screen.getByRole("button", { name: "Search" }));

    expect(
      screen.getByText("Please enter a valid Operations Chief ID.")
    ).toBeInTheDocument();
  });

  it("ignora respuestas que no son una lista", async () => {
    vi.mocked(obtenerItinerariosValidadosPorJefe).mockResolvedValue({
      items: [],
    });

    render(<RF03 />);

    expect(
      await screen.findByText(
        "No validation records found for Operations Manager #1."
      )
    ).toBeInTheDocument();
  });
});
