import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import Reports from "./ReportsView";

vi.mock("../../components/reports/ReportsSidebar", () => ({
  default: ({ activeTab, onTabChange }) => (
    <nav>
      <span data-testid="active-tab">{activeTab}</span>
      <button type="button" onClick={() => onTabChange("RF01")}>
        Generated Itineraries
      </button>
      <button type="button" onClick={() => onTabChange("RF02")}>
        Most Used Activities
      </button>
      <button type="button" onClick={() => onTabChange("RF03")}>
        Validation Audit
      </button>
      <button type="button" onClick={() => onTabChange("RF04")}>
        Satisfaction &amp; Effort
      </button>
      <button type="button" onClick={() => onTabChange("RF05")}>
        Inter-package Comparison
      </button>
      <button type="button" onClick={() => onTabChange("RF06")}>
        Advanced Analysis
      </button>
    </nav>
  ),
}));

vi.mock("../../components/reports/RF01", () => ({
  default: () => <div>rf-01</div>,
}));
vi.mock("../../components/reports/RF02", () => ({
  default: () => <div>rf-02</div>,
}));
vi.mock("../../components/reports/RF03", () => ({
  default: () => <div>rf-03</div>,
}));
vi.mock("../../components/reports/RF04", () => ({
  default: () => <div>rf-04</div>,
}));
vi.mock("../../components/reports/RF05", () => ({
  default: () => <div>rf-05</div>,
}));
vi.mock("../../components/reports/RF06", () => ({
  default: () => <div>rf-06</div>,
}));

describe("ReportsView", () => {
  it("abre el RF-01 por defecto", () => {
    render(<Reports />);

    expect(
      screen.getByRole("heading", { name: "Reports & Analytics" })
    ).toBeInTheDocument();
    expect(screen.getByText("rf-01")).toBeInTheDocument();
    expect(screen.getByTestId("active-tab")).toHaveTextContent("RF01");
  });

  it.each([
    ["Most Used Activities", "RF02", "rf-02"],
    ["Validation Audit", "RF03", "rf-03"],
    ["Satisfaction & Effort", "RF04", "rf-04"],
    ["Inter-package Comparison", "RF05", "rf-05"],
    ["Advanced Analysis", "RF06", "rf-06"],
    ["Generated Itineraries", "RF01", "rf-01"],
  ])("cambia a %s", async (label, tab, expected) => {
    const user = userEvent.setup();
    render(<Reports />);

    await user.click(screen.getByRole("button", { name: label }));

    expect(screen.getByText(expected)).toBeInTheDocument();
    expect(screen.getByTestId("active-tab")).toHaveTextContent(tab);
  });
});
