import { fireEvent, render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import AutoItineraryFields from "./AutoItineraryFields";

const FORM = {
  totalCount: "5",
  allowedActivityTypes: [1],
  maxEffortLevel: "2",
  minCategoryCoverage: "50",
  startTime: "09:00",
  closingTime: "18:00",
};

describe("AutoItineraryFields", () => {
  it("muestra los valores del formulario", () => {
    render(
      <AutoItineraryFields
        formState={FORM}
        onFieldChange={vi.fn()}
        onToggleActivityType={vi.fn()}
      />
    );

    expect(screen.getByLabelText("Total Activities")).toHaveValue(5);
    expect(screen.getByLabelText("Minimum Category Coverage (%)")).toHaveValue(
      50
    );
    expect(screen.getByLabelText("Start Time")).toHaveValue("09:00");
    expect(screen.getByLabelText("Closing Time")).toHaveValue("18:00");
    expect(
      screen.getByRole("combobox", { name: "Maximum Effort Level" })
    ).toHaveValue("2");
  });

  it("marca solo los tipos de actividad permitidos", () => {
    render(
      <AutoItineraryFields
        formState={FORM}
        onFieldChange={vi.fn()}
        onToggleActivityType={vi.fn()}
      />
    );

    expect(screen.getByRole("checkbox", { name: "Visit" })).toBeChecked();
    expect(screen.getByRole("checkbox", { name: "Excursion" })).not.toBeChecked();
    expect(screen.getByRole("checkbox", { name: "Workshop" })).not.toBeChecked();
  });

  it("propaga los cambios de campos y de tipos", async () => {
    const user = userEvent.setup();
    const onFieldChange = vi.fn();
    const onToggleActivityType = vi.fn();

    render(
      <AutoItineraryFields
        formState={FORM}
        onFieldChange={onFieldChange}
        onToggleActivityType={onToggleActivityType}
      />
    );

    fireEvent.change(screen.getByLabelText("Total Activities"), {
      target: { value: "8" },
    });
    expect(onFieldChange).toHaveBeenCalledWith("totalCount", "8");

    await user.selectOptions(
      screen.getByRole("combobox", { name: "Maximum Effort Level" }),
      "3"
    );
    expect(onFieldChange).toHaveBeenCalledWith("maxEffortLevel", "3");

    await user.click(screen.getByRole("checkbox", { name: "Excursion" }));
    expect(onToggleActivityType).toHaveBeenCalledWith(2);
  });
});
