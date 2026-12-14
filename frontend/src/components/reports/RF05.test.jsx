import { render, screen } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import RF05 from "./RF05";
import { obtenerComparacionPaquetes } from "../../services/reportesService";

vi.mock("../../services/reportesService", () => ({
  obtenerComparacionPaquetes: vi.fn(),
}));

vi.mock("../charts/RadarGraph", () => ({
  default: ({ data, title }) => (
    <div>
      radar: {title}
      <span data-testid="radar-points">{data.length}</span>
    </div>
  ),
}));

vi.mock("../ExportButton", () => ({
  default: () => <button type="button">export</button>,
}));

beforeEach(() => {
  vi.mocked(obtenerComparacionPaquetes).mockReset();
});

describe("RF05 Inter-package comparison", () => {
  it("muestra el paquete con su categoría y esfuerzo principal", async () => {
    vi.mocked(obtenerComparacionPaquetes).mockResolvedValue([
      {
        nombrePaquete: "La Habana",
        totalItinerarios: 3,
        totalParadas: 12,
        distribucionCategorias: { Museos: 3, Parques: 1 },
        distribucionEsfuerzo: { Alto: 2, Medio: 5, Bajo: 1 },
      },
      {
        nombrePaquete: "Viñales",
        totalItinerarios: 1,
        totalParadas: 4,
        distribucionCategorias: {},
        distribucionEsfuerzo: { bajo: 4 },
      },
    ]);

    render(<RF05 />);

    expect(
      screen.getByRole("heading", { name: "RF-05: Inter-package comparison" })
    ).toBeInTheDocument();
    expect(screen.getByText("Loading package comparison...")).toBeInTheDocument();

    expect(await screen.findByText("La Habana")).toBeInTheDocument();
    expect(screen.getByText("Museos")).toBeInTheDocument();
    expect(screen.getByText("Medio")).toHaveClass("effort-medium");
    expect(screen.getByText("Viñales")).toBeInTheDocument();
    expect(screen.getByText("N/A")).toBeInTheDocument();
    expect(screen.getByText("Bajo")).toHaveClass("effort-low");
    expect(screen.getByTestId("radar-points")).toHaveTextContent("2");
  });

  it("prioriza el esfuerzo alto en caso de empate", async () => {
    vi.mocked(obtenerComparacionPaquetes).mockResolvedValue([
      {
        nombrePaquete: "Aventura",
        totalItinerarios: 1,
        totalParadas: 2,
        distribucionCategorias: { Aventura: 2, Cultura: 2 },
        distribucionEsfuerzo: { Alto: 3, Medio: 3 },
      },
    ]);

    render(<RF05 />);

    expect(await screen.findByText("Alto")).toHaveClass("effort-high");
  });

  it("usa Bajo por defecto cuando no hay esfuerzos", async () => {
    vi.mocked(obtenerComparacionPaquetes).mockResolvedValue([
      {
        nombrePaquete: "Tranquilo",
        totalItinerarios: 1,
        totalParadas: 1,
        distribucionCategorias: null,
        distribucionEsfuerzo: null,
      },
    ]);

    render(<RF05 />);

    expect(await screen.findByText("Bajo")).toHaveClass("effort-low");
    expect(screen.getByText("N/A")).toBeInTheDocument();
  });

  it("muestra el estado vacío sin radar", async () => {
    vi.mocked(obtenerComparacionPaquetes).mockResolvedValue([]);

    render(<RF05 />);

    expect(
      await screen.findByText("No package comparison records found.")
    ).toBeInTheDocument();
    expect(screen.queryByText(/Package Balance/)).not.toBeInTheDocument();
  });

  it("muestra el error del servicio", async () => {
    vi.mocked(obtenerComparacionPaquetes).mockRejectedValue(
      new Error("sin datos")
    );

    render(<RF05 />);

    expect(await screen.findByText("Error: sin datos")).toBeInTheDocument();
  });

  it("ignora respuestas que no son una lista", async () => {
    vi.mocked(obtenerComparacionPaquetes).mockResolvedValue({ items: [] });

    render(<RF05 />);

    expect(
      await screen.findByText("No package comparison records found.")
    ).toBeInTheDocument();
  });
});
