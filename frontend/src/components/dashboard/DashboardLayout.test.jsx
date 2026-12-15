import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";

import DashboardLayout from "./DashboardLayout";

describe("DashboardLayout", () => {
  it("renderiza el sidebar y el contenido principal", () => {
    render(
      <DashboardLayout sidebar={<aside>sidebar-content</aside>}>
        <p>main-content</p>
      </DashboardLayout>
    );

    expect(screen.getByText("sidebar-content")).toBeInTheDocument();
    expect(screen.getByText("main-content")).toBeInTheDocument();

    const main = screen.getByRole("main");
    expect(main).toHaveClass("dashboard-main");
    expect(main).toContainElement(screen.getByText("main-content"));
  });

  it("funciona sin sidebar ni children", () => {
    render(<DashboardLayout />);

    expect(screen.getByRole("main")).toHaveClass("dashboard-main");
    expect(screen.getByRole("main")).toBeEmptyDOMElement();
  });
});
