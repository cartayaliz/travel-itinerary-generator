import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import SelectedStopsOrderList from "./SelectedStopsOrderList";

const STOPS = [
  { paradaID: 1, nombre: "Museo" },
  { paradaID: 2, nombre: "Parque" },
  { paradaID: 3, nombre: "Playa" },
];

function renderList(props = {}) {
  const handlers = {
    onMoveStop: vi.fn(),
    onSetStopPosition: vi.fn(),
    onToggleStop: vi.fn(),
  };

  render(
    <SelectedStopsOrderList selectedStops={STOPS} saving={false} {...handlers} {...props} />
  );

  return handlers;
}

describe("SelectedStopsOrderList", () => {
  it("no renderiza nada sin paradas seleccionadas", () => {
    const { container } = render(
      <SelectedStopsOrderList selectedStops={[]} saving={false} />
    );

    expect(container).toBeEmptyDOMElement();
  });

  it("muestra las paradas en orden con su posición", () => {
    renderList();

    expect(screen.getByText("Itinerary Order (3 selected)")).toBeInTheDocument();
    expect(screen.getByText("Museo")).toBeInTheDocument();
    expect(screen.getByLabelText("Order for Museo")).toHaveValue("1");
  });

  it("deshabilita subir al primero y bajar al último", () => {
    renderList();

    const ups = screen.getAllByRole("button", { name: "↑" });
    const downs = screen.getAllByRole("button", { name: "↓" });

    expect(ups[0]).toBeDisabled();
    expect(ups[2]).not.toBeDisabled();
    expect(downs[2]).toBeDisabled();
    expect(downs[0]).not.toBeDisabled();
  });

  it("delega mover, reordenar y quitar", async () => {
    const user = userEvent.setup();
    const handlers = renderList();

    await user.click(screen.getAllByRole("button", { name: "↓" })[0]);
    expect(handlers.onMoveStop).toHaveBeenCalledWith(0, 1);

    await user.selectOptions(screen.getByLabelText("Order for Parque"), "1");
    expect(handlers.onSetStopPosition).toHaveBeenCalledWith(1, "1");

    await user.click(screen.getAllByRole("button", { name: "Remove" })[1]);
    expect(handlers.onToggleStop).toHaveBeenCalledWith(STOPS[1]);
  });

  it("deshabilita todas las acciones al guardar", () => {
    renderList({ saving: true });

    for (const button of screen.getAllByRole("button")) {
      expect(button).toBeDisabled();
    }
  });
});
