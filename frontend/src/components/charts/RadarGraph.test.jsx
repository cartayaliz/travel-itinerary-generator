import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";

import RadarGraph from "./RadarGraph";

const DATA = [
  { categoria: "Cultural", guia: 4, turista: 3 },
  { categoria: "Aventura", guia: 2, turista: 5 },
];

const KEYS = [
  { dataKey: "guia", name: "Guía" },
  { dataKey: "turista", name: "Turista" },
];

describe("RadarGraph", () => {
  it("renders the title", () => {
    render(
      <RadarGraph
        data={DATA}
        title="Comparación"
        xAxisKey="categoria"
        keys={KEYS}
        colors={["#111", "#222"]}
      />
    );

    expect(
      screen.getByRole("heading", { name: "Comparación" })
    ).toBeInTheDocument();
  });

  it("renders one legend entry per key", () => {
    render(
      <RadarGraph
        data={DATA}
        title="Comparación"
        xAxisKey="categoria"
        keys={KEYS}
        colors={["#111", "#222"]}
      />
    );

    expect(screen.getByText("Guía")).toBeInTheDocument();
    expect(screen.getByText("Turista")).toBeInTheDocument();
  });

  it("renders the optional reading guide", () => {
    render(
      <RadarGraph
        data={DATA}
        title="Comparación"
        xAxisKey="categoria"
        keys={KEYS}
        colors={["#111", "#222"]}
        leyenda={["El eje exterior es mejor.", "Cada color es un grupo."]}
      />
    );

    expect(
      screen.getByText("How to read this graph?")
    ).toBeInTheDocument();
    expect(screen.getByText("El eje exterior es mejor.")).toBeInTheDocument();
    expect(screen.getByText("Cada color es un grupo.")).toBeInTheDocument();
  });

  it("omits the reading guide when no legend texts are given", () => {
    render(
      <RadarGraph
        data={DATA}
        title="Comparación"
        xAxisKey="categoria"
        keys={KEYS}
        colors={["#111", "#222"]}
      />
    );

    expect(
      screen.queryByText("How to read this graph?")
    ).not.toBeInTheDocument();
  });
});
