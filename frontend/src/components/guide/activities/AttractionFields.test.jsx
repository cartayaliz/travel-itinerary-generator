import { fireEvent, render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";

import AttractionFields from "./AttractionFields";

describe("AttractionFields", () => {
  it("muestra las horas de apertura y cierre", () => {
    render(
      <AttractionFields
        form={{ horarioApertura: "08:00", horarioCierre: "18:00" }}
        onChange={vi.fn()}
      />
    );

    expect(screen.getByLabelText("Opening Time")).toHaveValue("08:00");
    expect(screen.getByLabelText("Closing Time")).toHaveValue("18:00");
  });

  it("propaga los cambios de horario", () => {
    const onChange = vi.fn();

    render(
      <AttractionFields
        form={{ horarioApertura: "", horarioCierre: "" }}
        onChange={onChange}
      />
    );

    fireEvent.change(screen.getByLabelText("Opening Time"), {
      target: { value: "09:30" },
    });
    expect(onChange).toHaveBeenCalledWith("horarioApertura", "09:30");

    fireEvent.change(screen.getByLabelText("Closing Time"), {
      target: { value: "17:30" },
    });
    expect(onChange).toHaveBeenCalledWith("horarioCierre", "17:30");
  });
});
