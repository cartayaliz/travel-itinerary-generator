import { fireEvent, render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import ManualItineraryFields from "./ManualItineraryFields";

vi.mock("./SelectedStopsOrderList", () => ({
  default: ({ selectedStops }) => (
    <div data-testid="stops-order-list">{selectedStops.length}</div>
  ),
}));

const FORM = {
  name: "Havana Adventure",
  activitiesCount: "5",
  visitsProportion: "40",
  excursionsProportion: "40",
  workshopsProportion: "20",
  categoryCoverage: "80",
  selectedStops: [{ paradaID: 1, nombre: "Museo" }],
};

const STOP = { paradaID: 2, nombre: "Parque" };

describe("ManualItineraryFields", () => {
  it("muestra los valores del formulario", () => {
    render(
      <ManualItineraryFields
        formState={FORM}
        onFieldChange={vi.fn()}
        availableStops={[STOP]}
        saving={false}
        onToggleStop={vi.fn()}
        onMoveStop={vi.fn()}
        onSetStopPosition={vi.fn()}
      />
    );

    expect(screen.getByLabelText("Itinerary Name")).toHaveValue(
      "Havana Adventure"
    );
    expect(screen.getByLabelText("Number of Activities")).toHaveValue(5);
    expect(screen.getByLabelText("Category Coverage (%)")).toHaveValue(80);
    expect(screen.getByTestId("stops-order-list")).toHaveTextContent("1");
  });

  it("propaga los cambios de los campos numéricos", () => {
    const onFieldChange = vi.fn();

    render(
      <ManualItineraryFields
        formState={FORM}
        onFieldChange={onFieldChange}
        availableStops={[]}
        saving={false}
        onToggleStop={vi.fn()}
        onMoveStop={vi.fn()}
        onSetStopPosition={vi.fn()}
      />
    );

    fireEvent.change(screen.getByLabelText("Itinerary Name"), {
      target: { value: "Nueva Ruta" },
    });
    expect(onFieldChange).toHaveBeenCalledWith("name", "Nueva Ruta");

    fireEvent.change(screen.getByLabelText("Visits Proportion (%)"), {
      target: { value: "30" },
    });
    expect(onFieldChange).toHaveBeenCalledWith("visitsProportion", "30");
  });

  it("marca las paradas seleccionadas y alterna al hacer click", async () => {
    const user = userEvent.setup();
    const onToggleStop = vi.fn();

    render(
      <ManualItineraryFields
        formState={FORM}
        onFieldChange={vi.fn()}
        availableStops={[{ paradaID: 1, nombre: "Museo" }, STOP]}
        saving={false}
        onToggleStop={onToggleStop}
        onMoveStop={vi.fn()}
        onSetStopPosition={vi.fn()}
      />
    );

    expect(screen.getByRole("checkbox", { name: "Museo" })).toBeChecked();
    expect(screen.getByRole("checkbox", { name: "Parque" })).not.toBeChecked();

    await user.click(screen.getByRole("checkbox", { name: "Parque" }));
    expect(onToggleStop).toHaveBeenCalledWith(STOP);
  });

  it("avisa cuando no hay paradas disponibles", () => {
    render(
      <ManualItineraryFields
        formState={FORM}
        onFieldChange={vi.fn()}
        availableStops={[]}
        saving={false}
        onToggleStop={vi.fn()}
        onMoveStop={vi.fn()}
        onSetStopPosition={vi.fn()}
      />
    );

    expect(
      screen.getByText("No catalog stops available to select.")
    ).toBeInTheDocument();
    expect(screen.queryAllByRole("checkbox")).toHaveLength(0);
  });
});
