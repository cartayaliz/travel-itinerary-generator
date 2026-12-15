import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";

import Alerts from "./Alerts";

describe("Alerts", () => {
  it("renders nothing without a message", () => {
    const { container } = render(<Alerts />);

    expect(container).toBeEmptyDOMElement();
  });

  it.each([null, undefined, ""])("renders nothing for %p", (mensaje) => {
    const { container } = render(<Alerts mensaje={mensaje} />);

    expect(container).toBeEmptyDOMElement();
  });

  it("renders an error alert by default", () => {
    render(<Alerts mensaje="Algo falló" />);

    const alert = screen.getByText("Algo falló");
    expect(alert).toHaveClass("alert-mensaje", "alert-error");
  });

  it("renders a success alert", () => {
    render(<Alerts mensaje="Guardado" tipo="exito" />);

    expect(screen.getByText("Guardado")).toHaveClass("alert-exito");
  });

  it("renders a warning alert", () => {
    render(<Alerts mensaje="Cuidado" tipo="warning" />);

    expect(screen.getByText("Cuidado")).toHaveClass("alert-warning");
  });

  it("falls back to error styling for unknown types", () => {
    render(<Alerts mensaje="Desconocido" tipo="otro" />);

    expect(screen.getByText("Desconocido")).toHaveClass("alert-error");
  });
});
