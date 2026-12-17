import { render, screen } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import RF02 from "./RF02";
import { obtenerActividadesMasUsadas } from "../../services/reportesService";

vi.mock("../../services/reportesService", () => ({
  obtenerActividadesMasUsadas: vi.fn(),
}));

vi.mock("../charts/BarGraph", () => ({
  default: ({ title }) => <p>chart: {title}</p>,
}));

vi.mock("../ExportButton", () => ({
  default: () => <button type="button">export</button>,
}));

const ROWS = [
  {
    nombreActividad: "Tour nocturno",
    categoria: "Cultural",
    nivelEsfuerzo: "High",
    cantidadUsos: 12,
  },
  {
    nombreActividad: "Caminata",
    categoria: "Aventura",
    nivelEsfuerzo: "Medio",
    cantidadUsos: 7,
  },
  {
    nombreActividad: "Taller",
    categoria: null,
    nivelEsfuerzo: null,
    cantidadUsos: null,
  },
];

beforeEach(() => {
  vi.mocked(obtenerActividadesMasUsadas).mockReset();
});

describe("RF02 Most Used Activities", () => {
  it("loads and renders the report table", async () => {
    obtenerActividadesMasUsadas.mockResolvedValue(ROWS);

    render(<RF02 />);

    expect(
      screen.getByRole("heading", { name: "RF-02: Most Used Activities" })
    ).toBeInTheDocument();
    expect(
      screen.getByText("Loading most used activities report...")
    ).toBeInTheDocument();

    expect(await screen.findByText("Tour nocturno")).toBeInTheDocument();
    expect(screen.getByText("Caminata")).toBeInTheDocument();
    expect(screen.getByText("Taller")).toBeInTheDocument();
    expect(screen.getByText("High")).toHaveClass("effort-high");
    expect(screen.getByText("Medio")).toHaveClass("effort-medium");
    expect(screen.getByText("12")).toBeInTheDocument();
    expect(screen.getByText("chart: Usage Count by Activity")).toBeInTheDocument();
  });

  it("falls back to low effort and placeholders", async () => {
    obtenerActividadesMasUsadas.mockResolvedValue([ROWS[2]]);

    render(<RF02 />);

    expect(await screen.findByText("Taller")).toBeInTheDocument();
    const placeholders = screen.getAllByText("—");
    expect(placeholders.length).toBeGreaterThanOrEqual(2);
    expect(screen.getByText("0")).toBeInTheDocument();
    expect(screen.getByText("chart: Usage Count by Activity")).toBeInTheDocument();
  });

  it("shows an empty message", async () => {
    obtenerActividadesMasUsadas.mockResolvedValue([]);

    render(<RF02 />);

    expect(
      await screen.findByText("No activity usage records found.")
    ).toBeInTheDocument();
  });

  it("shows the report error", async () => {
    obtenerActividadesMasUsadas.mockRejectedValue(new Error("Fallo del reporte"));

    render(<RF02 />);

    expect(await screen.findByText("Fallo del reporte")).toBeInTheDocument();
    expect(screen.queryByRole("table")).not.toBeInTheDocument();
  });

  it("ignores a non-array response", async () => {
    obtenerActividadesMasUsadas.mockResolvedValue({ invalid: true });

    render(<RF02 />);

    expect(
      await screen.findByText("No activity usage records found.")
    ).toBeInTheDocument();
  });
});
