import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import Button from "./Button";

describe("Button", () => {
  it("renders the texto prop as its content", () => {
    render(<Button texto="Guardar" />);

    expect(screen.getByRole("button", { name: "Guardar" })).toBeInTheDocument();
  });

  it("prefers children over texto", () => {
    render(<Button texto="Guardar">Enviar</Button>);

    expect(screen.getByRole("button", { name: "Enviar" })).toBeInTheDocument();
    expect(screen.queryByText("Guardar")).not.toBeInTheDocument();
  });

  it("uses button/btn-primary defaults", () => {
    render(<Button texto="Ok" />);

    const button = screen.getByRole("button", { name: "Ok" });
    expect(button).toHaveAttribute("type", "button");
    expect(button).toHaveClass("btn-primary");
  });

  it("applies type, className, title and disabled props", () => {
    render(
      <Button
        texto="Enviar"
        type="submit"
        className="btn-danger"
        title="Enviar formulario"
        disabled
      />
    );

    const button = screen.getByRole("button", { name: "Enviar" });
    expect(button).toHaveAttribute("type", "submit");
    expect(button).toHaveClass("btn-danger");
    expect(button).toHaveAttribute("title", "Enviar formulario");
    expect(button).toBeDisabled();
  });

  it("calls onClick when pressed", async () => {
    const user = userEvent.setup();
    const onClick = vi.fn();

    render(<Button texto="Pulsar" onClick={onClick} />);
    await user.click(screen.getByRole("button", { name: "Pulsar" }));

    expect(onClick).toHaveBeenCalledTimes(1);
  });

  it("does not fire onClick while disabled", async () => {
    const user = userEvent.setup();
    const onClick = vi.fn();

    render(<Button texto="Pulsar" onClick={onClick} disabled />);
    await user.click(screen.getByRole("button", { name: "Pulsar" }));

    expect(onClick).not.toHaveBeenCalled();
  });
});
