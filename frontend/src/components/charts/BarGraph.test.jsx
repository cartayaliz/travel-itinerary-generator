import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";

import BarGraph from "./BarGraph";

const DATA = [
  { name: "Enero", total: 4 },
  { name: "Febrero", total: 9 },
];

describe("BarGraph", () => {
  it("renders the provided title", () => {
    render(<BarGraph data={DATA} title="Itinerarios generados" />);

    expect(
      screen.getByRole("heading", { name: "Itinerarios generados" })
    ).toBeInTheDocument();
  });

  it("renders inside a responsive chart container", () => {
    const { container } = render(<BarGraph data={DATA} title="Totales" />);

    expect(container.querySelector(".recharts-responsive-container")).toBeInTheDocument();
  });

  it("handles an empty data set", () => {
    render(<BarGraph data={[]} title="Sin datos" />);

    expect(screen.getByRole("heading", { name: "Sin datos" })).toBeInTheDocument();
  });
});
