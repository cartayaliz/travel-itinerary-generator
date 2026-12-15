import { render, screen } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import RF06 from "./RF06";
import {
  obtenerAbandonoActividades,
  obtenerComparacionModificaciones,
  obtenerCorrelacionEsfuerzoValoracion,
} from "../../services/reportesService";

vi.mock("../../services/reportesService", () => ({
  obtenerAbandonoActividades: vi.fn(),
  obtenerComparacionModificaciones: vi.fn(),
  obtenerCorrelacionEsfuerzoValoracion: vi.fn(),
}));

vi.mock("../ExportButton", () => ({
  default: () => <button type="button">export</button>,
}));

const CORRELATION = [
  { nombrePaquete: "La Habana", nivelEsfuerzo: "Bajo", promedioValoracion: 4.5, totalValoraciones: 10 },
  { nombrePaquete: "Viñales", nivelEsfuerzo: "medium", promedioValoracion: 4, totalValoraciones: 6 },
  { nombrePaquete: "Playa", nivelEsfuerzo: 3, promedioValoracion: 3.5, totalValoraciones: 4 },
];

const ABANDONMENT = [
  {
    nombreActividad: "Kayak",
    nombreGuia: "Ana",
    nombrePaquete: "Aventura",
    tasaAbandono: 0.5,
    totalVisitas: 10,
    visitasAbandonadas: 5,
  },
  {
    nombreActividad: "Museo",
    nombreGuia: "Luis",
    nombrePaquete: "Cultura",
    tasaAbandono: 25,
    totalVisitas: 8,
    visitasAbandonadas: 2,
  },
  {
    nombreActividad: "Playa",
    nombreGuia: "Eva",
    nombrePaquete: "Sol",
    tasaAbandono: "n/a",
    totalVisitas: 4,
    visitasAbandonadas: 0,
  },
];

const PERFORMANCE = [
  {
    turistaID: 1,
    turistaNombre: "Marta",
    paqueteNombre: "Aventura",
    promedioTuristaModificado: 4.2,
    promedioGrupo: 3.8,
  },
];

beforeEach(() => {
  vi.mocked(obtenerCorrelacionEsfuerzoValoracion).mockReset();
  vi.mocked(obtenerAbandonoActividades).mockReset();
  vi.mocked(obtenerComparacionModificaciones).mockReset();

  vi.mocked(obtenerCorrelacionEsfuerzoValoracion).mockResolvedValue(CORRELATION);
  vi.mocked(obtenerAbandonoActividades).mockResolvedValue(ABANDONMENT);
  vi.mocked(obtenerComparacionModificaciones).mockResolvedValue(PERFORMANCE);
});

describe("RF06 Advanced Analysis", () => {
  it("carga los tres conjuntos y pinta las tablas", async () => {
    render(<RF06 />);

    expect(screen.getByRole("heading", { name: /RF-06/ })).toBeInTheDocument();
    expect(screen.getByText("Loading report data...")).toBeInTheDocument();

    expect(await screen.findByText("Kayak")).toBeInTheDocument();
    expect(
      screen.getByText("Correlation: Physical Effort vs. Average Rating")
    ).toBeInTheDocument();
    expect(
      screen.getByText("Top 10 Activities with Highest Abandonment Rate")
    ).toBeInTheDocument();
    expect(
      screen.getByText("Performance: Modifications vs. Group Average")
    ).toBeInTheDocument();
  });

  it("formatea las tasas de abandono y las visitas", async () => {
    render(<RF06 />);

    expect(await screen.findByText("50%")).toBeInTheDocument();
    expect(screen.getByText("25%")).toBeInTheDocument();
    expect(screen.getByText("0%")).toBeInTheDocument();
    expect(screen.getByText("5 / 10")).toBeInTheDocument();
    expect(screen.getByText("2 / 8")).toBeInTheDocument();
  });

  it("muestra el desempeño de turistas modificados", async () => {
    render(<RF06 />);

    expect(await screen.findByText("Marta")).toBeInTheDocument();
    expect(screen.getAllByText("Aventura").length).toBeGreaterThanOrEqual(1);
    expect(screen.getByText("⭐ 4.2 / 5")).toBeInTheDocument();
    expect(screen.getByText("⭐ 3.8 / 5")).toBeInTheDocument();
  });

  it("muestra los estados vacíos de cada tabla", async () => {
    vi.mocked(obtenerCorrelacionEsfuerzoValoracion).mockResolvedValue([]);
    vi.mocked(obtenerAbandonoActividades).mockResolvedValue([]);
    vi.mocked(obtenerComparacionModificaciones).mockResolvedValue([]);

    render(<RF06 />);

    expect(
      await screen.findByText("No abandonment records found.")
    ).toBeInTheDocument();
    expect(
      screen.getByText("No modification records found.")
    ).toBeInTheDocument();
  });

  it("normaliza respuestas que no son listas", async () => {
    vi.mocked(obtenerCorrelacionEsfuerzoValoracion).mockResolvedValue({ items: [] });
    vi.mocked(obtenerAbandonoActividades).mockResolvedValue(null);
    vi.mocked(obtenerComparacionModificaciones).mockResolvedValue("texto");

    render(<RF06 />);

    expect(
      await screen.findByText("No abandonment records found.")
    ).toBeInTheDocument();
    expect(
      screen.getByText("No modification records found.")
    ).toBeInTheDocument();
  });

  it("muestra el error si falla cualquiera de las cargas", async () => {
    vi.mocked(obtenerAbandonoActividades).mockRejectedValue(
      new Error("sin datos")
    );

    render(<RF06 />);

    expect(await screen.findByText("Error: sin datos")).toBeInTheDocument();
    expect(screen.queryByText("Kayak")).not.toBeInTheDocument();
  });
});
