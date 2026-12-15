import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import Select from "./Select";

const OPTIONS = [
  { value: "visita", label: "Visita" },
  { value: "excursion", label: "Excursión" },
];

describe("Select", () => {
  it("renders a default label and every option", () => {
    render(<Select options={OPTIONS} value="" onChange={() => {}} />);

    expect(screen.getByLabelText("Seleccionar")).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "Visita" })).toHaveValue("visita");
    expect(screen.getByRole("option", { name: "Excursión" })).toHaveValue(
      "excursion"
    );
  });

  it("renders a custom label and the selected value", () => {
    render(
      <Select label="Tipo" options={OPTIONS} value="excursion" onChange={() => {}} />
    );

    expect(screen.getByLabelText("Tipo")).toHaveValue("excursion");
  });

  it("calls onChange when the selection changes", async () => {
    const user = userEvent.setup();
    const onChange = vi.fn();

    render(<Select label="Tipo" options={OPTIONS} value="visita" onChange={onChange} />);
    await user.selectOptions(screen.getByLabelText("Tipo"), "excursion");

    expect(onChange).toHaveBeenCalledTimes(1);
  });

  it("marks the select as required when requested", () => {
    render(<Select label="Tipo" options={OPTIONS} value="" onChange={() => {}} required />);

    expect(screen.getByLabelText("Tipo")).toBeRequired();
  });
});
