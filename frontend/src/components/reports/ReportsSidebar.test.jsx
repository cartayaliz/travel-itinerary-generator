import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter, useLocation } from "react-router-dom";
import { describe, expect, it, vi } from "vitest";

import ReportsSidebar from "./ReportsSidebar";

function LocationProbe() {
  const location = useLocation();
  return <p data-testid="location">{location.pathname}</p>;
}

function renderSidebar(ui) {
  return render(
    <MemoryRouter initialEntries={["/reports"]}>
      {ui}
      <LocationProbe />
    </MemoryRouter>
  );
}

describe("ReportsSidebar", () => {
  it("renders all six report entries", () => {
    renderSidebar(<ReportsSidebar activeTab="RF01" onTabChange={vi.fn()} />);

    const labels = [
      "Generated Itineraries",
      "Most Used Activities",
      "Validation Audit",
      "Satisfaction & Effort",
      "Inter-package Comparison",
      "Advanced Analysis",
    ];

    labels.forEach((label) => {
      expect(screen.getByRole("button", { name: label })).toBeInTheDocument();
    });
  });

  it("marks the active report", () => {
    renderSidebar(<ReportsSidebar activeTab="RF03" onTabChange={vi.fn()} />);

    expect(
      screen.getByRole("button", { name: "Validation Audit" })
    ).toHaveClass("is-active");
    expect(
      screen.getByRole("button", { name: "Generated Itineraries" })
    ).not.toHaveClass("is-active");
  });

  it.each([
    ["Generated Itineraries", "RF01"],
    ["Most Used Activities", "RF02"],
    ["Validation Audit", "RF03"],
    ["Satisfaction & Effort", "RF04"],
    ["Inter-package Comparison", "RF05"],
    ["Advanced Analysis", "RF06"],
  ])("notifica el cambio a %s", async (label, tab) => {
    const user = userEvent.setup();
    const onTabChange = vi.fn();

    renderSidebar(<ReportsSidebar activeTab="RF01" onTabChange={onTabChange} />);

    await user.click(screen.getByRole("button", { name: label }));
    expect(onTabChange).toHaveBeenCalledWith(tab);
  });

  it("navigates back to the dashboard", async () => {
    const user = userEvent.setup();

    renderSidebar(<ReportsSidebar activeTab="RF01" onTabChange={vi.fn()} />);

    await user.click(screen.getByRole("button", { name: "Back to Dashboard" }));
    expect(screen.getByTestId("location")).toHaveTextContent("/jefe/dashboard");
  });
});
