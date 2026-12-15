import { fireEvent, render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import ActivityFields from "./ActivityFields";

const FORM = {
  tipoActividad: "Visita",
  nivelEsfuerzo: "Bajo",
  horaInicio: "09:00",
  horaFin: "10:30",
};

describe("ActivityFields", () => {
  it("muestra las opciones de tipo de actividad y esfuerzo", () => {
    render(<ActivityFields form={FORM} onChange={vi.fn()} />);

    expect(
      screen.getByRole("combobox", { name: "Activity Type" })
    ).toHaveValue("Visita");
    expect(
      screen.getByRole("combobox", { name: "Effort Level" })
    ).toHaveValue("Bajo");

    expect(
      screen.getByRole("option", { name: "Select activity type" })
    ).toBeInTheDocument();
    expect(screen.getByRole("option", { name: /Visita/ })).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "Low" })).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "High" })).toBeInTheDocument();
  });

  it("propaga los cambios de tipo y esfuerzo", async () => {
    const user = userEvent.setup();
    const onChange = vi.fn();

    render(<ActivityFields form={FORM} onChange={onChange} />);

    await user.selectOptions(
      screen.getByRole("combobox", { name: "Activity Type" }),
      "Taller"
    );
    expect(onChange).toHaveBeenCalledWith("tipoActividad", "Taller");

    await user.selectOptions(
      screen.getByRole("combobox", { name: "Effort Level" }),
      "Alto"
    );
    expect(onChange).toHaveBeenCalledWith("nivelEsfuerzo", "Alto");
  });

  it("propaga los cambios de horas", () => {
    const onChange = vi.fn();

    render(<ActivityFields form={FORM} onChange={onChange} />);

    const start = screen.getByLabelText("Start Time");
    const end = screen.getByLabelText("End Time");

    expect(start).toHaveValue("09:00");
    expect(end).toHaveValue("10:30");

    fireEvent.change(start, { target: { value: "11:00" } });
    expect(onChange).toHaveBeenCalledWith("horaInicio", "11:00");

    fireEvent.change(end, { target: { value: "12:00" } });
    expect(onChange).toHaveBeenCalledWith("horaFin", "12:00");
  });
});
