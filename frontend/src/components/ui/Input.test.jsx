import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import Input from "./Input";

describe("Input", () => {
  it("renders the label and placeholder", () => {
    render(<Input label="Usuario" placeholder="Escribe tu usuario" />);

    expect(screen.getByLabelText("Usuario")).toBeInTheDocument();
    expect(screen.getByPlaceholderText("Escribe tu usuario")).toBeInTheDocument();
  });

  it("renders a text input by default", () => {
    render(<Input label="Usuario" />);

    expect(screen.getByLabelText("Usuario")).toHaveAttribute("type", "text");
  });

  it("forwards value, required, minLength and step", () => {
    render(
      <Input
        label="Edad"
        type="number"
        value={30}
        required
        minLength={2}
        step={1}
        onChange={() => {}}
      />
    );

    const input = screen.getByLabelText("Edad");
    expect(input).toHaveValue(30);
    expect(input).toBeRequired();
    expect(input).toHaveAttribute("minlength", "2");
    expect(input).toHaveAttribute("step", "1");
  });

  it("calls onChange with the typed value", async () => {
    const user = userEvent.setup();
    const onChange = vi.fn();

    render(<Input label="Usuario" onChange={onChange} value="" />);
    await user.type(screen.getByLabelText("Usuario"), "maria");

    expect(onChange).toHaveBeenCalledTimes(5);
  });

  it("toggles password visibility", async () => {
    const user = userEvent.setup();

    render(<Input label="Contraseña" type="password" value="secreta" onChange={() => {}} />);

    const input = screen.getByLabelText("Contraseña");
    expect(input).toHaveAttribute("type", "password");

    await user.click(screen.getByRole("button", { name: "👁️" }));
    expect(input).toHaveAttribute("type", "text");

    await user.click(screen.getByRole("button", { name: "👁️" }));
    expect(input).toHaveAttribute("type", "password");
  });

  it("does not render the visibility toggle for other input types", () => {
    render(<Input label="Usuario" />);

    expect(screen.queryByRole("button", { name: "👁️" })).not.toBeInTheDocument();
  });
});
