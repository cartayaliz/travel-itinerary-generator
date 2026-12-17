import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import RF03 from "./RF03";
import { obtenerItinerariosValidadosPorJefe } from "../../services/reportesService";
import { obtenerJefes } from "../../services/jefeService";

vi.mock("../../services/reportesService", () => ({
  obtenerItinerariosValidadosPorJefe: vi.fn(),
}));

vi.mock("../../services/jefeService", () => ({
  obtenerJefes: vi.fn(),
}));

vi.mock("../../services/sessionService", () => ({
  suscribirseASesion: vi.fn(() => () => {}),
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

const USER_NAME_ACTUAL = "jefe1";

const JEFES = [
  {
    usuarioID: 1,
    nombre: "Jefe Uno",
    userName: "jefe1",
  },
  {
    usuarioID: 7,
    nombre: "Jefe Siete",
    userName: "jefe7",
  },
];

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
  localStorage.setItem("userName", USER_NAME_ACTUAL);

  vi.mocked(obtenerItinerariosValidadosPorJefe).mockReset();
  vi.mocked(obtenerItinerariosValidadosPorJefe).mockResolvedValue(ROWS);

  vi.mocked(obtenerJefes).mockReset();
  vi.mocked(obtenerJefes).mockResolvedValue(JEFES);
});

describe("RF03 Validation Audit", () => {
  it("carga el reporte del jefe actual y pinta la tabla", async () => {
    render(<RF03 />);

    expect(
      screen.getByRole("heading", { name: "RF-03: Validation Audit" })
    ).toBeInTheDocument();

    expect(
      screen.getByText("Loading validation audit report...")
    ).toBeInTheDocument();

    await waitFor(() =>
      expect(obtenerItinerariosValidadosPorJefe).toHaveBeenCalledWith(
        USER_NAME_ACTUAL
      )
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
        `No validation records found for ${USER_NAME_ACTUAL}.`
      )
    ).toBeInTheDocument();

    expect(
      screen.queryByText(/Itineraries by Validation Status/)
    ).not.toBeInTheDocument();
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

  it("consulta el reporte al seleccionar otro jefe", async () => {
    const user = userEvent.setup();

    render(<RF03 />);

    await screen.findByText("Ruta Centro");

    const selector = screen.getByLabelText("Operations Manager:");

    await user.selectOptions(selector, "jefe7");

    await waitFor(() =>
      expect(obtenerItinerariosValidadosPorJefe).toHaveBeenCalledWith(
        "jefe7"
      )
    );
  });

  it("mantiene seleccionado un jefe válido", async () => {
    render(<RF03 />);

    const selector = await screen.findByLabelText("Operations Manager:");

    await screen.findByText("Ruta Centro");

    expect(selector).toHaveValue(USER_NAME_ACTUAL);
  });

  it("ignora respuestas que no son una lista", async () => {
    vi.mocked(obtenerItinerariosValidadosPorJefe).mockResolvedValue({
      items: [],
    });

    render(<RF03 />);

    expect(
      await screen.findByText(
        `No validation records found for ${USER_NAME_ACTUAL}.`
      )
    ).toBeInTheDocument();
  });
});
