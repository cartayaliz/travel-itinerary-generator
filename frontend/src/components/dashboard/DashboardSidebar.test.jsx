import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import DashboardSidebar from "./DashboardSidebar";

describe("DashboardSidebar", () => {
  it("muestra el título y la navegación", () => {
    render(
      <DashboardSidebar
        title="Guide Menu"
        items={[
          { id: "a", label: "Alpha" },
          { id: "b", label: "Beta" },
        ]}
      />
    );

    expect(
      screen.getByRole("heading", { name: "Guide Menu" })
    ).toBeInTheDocument();
    expect(
      screen.getByRole("navigation", { name: "Guide Menu" })
    ).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Alpha" })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Beta" })).toBeInTheDocument();
  });

  it("marca el elemento activo y ejecuta onClick", async () => {
    const user = userEvent.setup();
    const onClick = vi.fn();

    render(
      <DashboardSidebar
        title="Menu"
        items={[{ id: "a", label: "Alpha", active: true, onClick }]}
      />
    );

    const button = screen.getByRole("button", { name: "Alpha" });
    expect(button).toHaveClass("dashboard-sidebar__item", "is-active");
    expect(button).toHaveAttribute("aria-pressed", "true");

    await user.click(button);
    expect(onClick).toHaveBeenCalledTimes(1);
  });

  it("marca los inactivos con aria-pressed en false", () => {
    render(
      <DashboardSidebar title="Menu" items={[{ id: "a", label: "Alpha" }]} />
    );

    expect(screen.getByRole("button", { name: "Alpha" })).toHaveAttribute(
      "aria-pressed",
      "false"
    );
  });

  it("renderiza el footer solo cuando se pasa", () => {
    const { rerender } = render(
      <DashboardSidebar title="Menu" items={[]} footer={<span>logout</span>} />
    );

    expect(screen.getByText("logout")).toBeInTheDocument();

    rerender(<DashboardSidebar title="Menu" items={[]} />);
    expect(screen.queryByText("logout")).not.toBeInTheDocument();
  });

  it("tolera no recibir items", () => {
    render(<DashboardSidebar title="Empty" />);

    expect(screen.queryAllByRole("button")).toHaveLength(0);
  });
});
