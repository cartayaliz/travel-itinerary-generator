import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import DashboardSidebar from "./DashboardSidebar";

const items = [
  { id: "one", label: "Sección uno", active: true, onClick: vi.fn() },
  { id: "two", label: "Sección dos", active: false, onClick: vi.fn() },
];

describe("DashboardSidebar", () => {
  it("renders the title and every item", () => {
    render(<DashboardSidebar title="Menú" items={items} />);

    expect(screen.getByRole("heading", { name: "Menú" })).toBeInTheDocument();
    expect(screen.getByRole("navigation", { name: "Menú" })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Sección uno" })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Sección dos" })).toBeInTheDocument();
  });

  it("marks active items with is-active and aria-pressed", () => {
    render(<DashboardSidebar title="Menú" items={items} />);

    expect(screen.getByRole("button", { name: "Sección uno" })).toHaveClass(
      "is-active"
    );
    expect(screen.getByRole("button", { name: "Sección uno" })).toHaveAttribute(
      "aria-pressed",
      "true"
    );
    expect(screen.getByRole("button", { name: "Sección dos" })).not.toHaveClass(
      "is-active"
    );
    expect(screen.getByRole("button", { name: "Sección dos" })).toHaveAttribute(
      "aria-pressed",
      "false"
    );
  });

  it("calls the item onClick handler", async () => {
    const user = userEvent.setup();
    const onClick = vi.fn();

    render(
      <DashboardSidebar
        title="Menú"
        items={[{ id: "one", label: "Sección", onClick }]}
      />
    );
    await user.click(screen.getByRole("button", { name: "Sección" }));

    expect(onClick).toHaveBeenCalledTimes(1);
  });

  it("renders the footer only when provided", () => {
    const { rerender } = render(<DashboardSidebar title="Menú" items={items} />);

    expect(screen.queryByText("Pie")).not.toBeInTheDocument();

    rerender(
      <DashboardSidebar title="Menú" items={items} footer={<p>Pie</p>} />
    );
    expect(screen.getByText("Pie")).toBeInTheDocument();
  });

  it("renders an empty menu when no items are given", () => {
    render(<DashboardSidebar title="Menú" />);

    expect(screen.queryByRole("listitem")).not.toBeInTheDocument();
  });
});
