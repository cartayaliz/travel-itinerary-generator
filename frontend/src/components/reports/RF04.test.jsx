import { render, screen } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import RF04 from "./RF04";
import { obtenerSatisfaccionEsfuerzo } from "../../services/reportesService";

vi.mock("../../services/reportesService", () => ({
  obtenerSatisfaccionEsfuerzo: vi.fn(),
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

beforeEach(() => {
  vi.mocked(obtenerSatisfaccionEsfuerzo).mockReset();
});

describe("RF04 Satisfaction and Effort", () => {
  it("pinta las actividades y sus niveles de esfuerzo", async () => {
    vi.mocked(obtenerSatisfaccionEsfuerzo).mockResolvedValue([
      {
        nombreActividad: "Kayak",
        nivelEsfuerzo: "High",
        promedioValoracion: 4.5,
        totalValoraciones: 10,
      },
      {
        nombreActividad: "Museo",
        nivelEsfuerzo: "Medio",
        promedioValoracion: 4,
        totalValoraciones: 8,
      },
      {
        nombreActividad: "Paseo",
        nivelEsfuerzo: "desconocido",
        promedioValoracion: 3,
        totalValoraciones: 2,
      },
    ]);

    render(<RF04 />);

    expect(
      screen.getByRole("heading", {
        name: "RF-04: Satisfaction and Physical Effort",
      })
    ).toBeInTheDocument();
    expect(
      screen.getByText("Loading satisfaction and effort report...")
    ).toBeInTheDocument();

    expect(await screen.findByText("Kayak")).toBeInTheDocument();
    expect(screen.getByText("High")).toHaveClass("effort-high");
    expect(screen.getByText("Medio")).toHaveClass("effort-medium");
    expect(screen.getByText("desconocido")).toHaveClass("effort-low");
    expect(screen.getByText("⭐ 4.5 / 5")).toBeInTheDocument();
    expect(screen.getByText("10")).toBeInTheDocument();
    expect(screen.getByTestId("chart-points")).toHaveTextContent("3");
  });

  it("mapea variantes en español del esfuerzo", async () => {
    vi.mocked(obtenerSatisfaccionEsfuerzo).mockResolvedValue([
      { nombreActividad: "A", nivelEsfuerzo: "Alto", promedioValoracion: 1, totalValoraciones: 1 },
      { nombreActividad: "B", nivelEsfuerzo: "Media", promedioValoracion: 1, totalValoraciones: 1 },
    ]);

    render(<RF04 />);

    expect(await screen.findByText("Alto")).toHaveClass("effort-high");
    expect(screen.getByText("Media")).toHaveClass("effort-medium");
  });

  it("muestra el estado vacío sin gráfico", async () => {
    vi.mocked(obtenerSatisfaccionEsfuerzo).mockResolvedValue([]);

    render(<RF04 />);

    expect(
      await screen.findByText("No satisfaction records found.")
    ).toBeInTheDocument();
    expect(screen.queryByText(/Average Rating by Activity/)).not.toBeInTheDocument();
  });

  it("muestra el error del servicio", async () => {
    vi.mocked(obtenerSatisfaccionEsfuerzo).mockRejectedValue(
      new Error("sin datos")
    );

    render(<RF04 />);

    expect(await screen.findByText("Error: sin datos")).toBeInTheDocument();
    expect(screen.queryByText("Kayak")).not.toBeInTheDocument();
  });

  it("ignora respuestas que no son una lista", async () => {
    vi.mocked(obtenerSatisfaccionEsfuerzo).mockResolvedValue({ items: [] });

    render(<RF04 />);

    expect(
      await screen.findByText("No satisfaction records found.")
    ).toBeInTheDocument();
  });
});
