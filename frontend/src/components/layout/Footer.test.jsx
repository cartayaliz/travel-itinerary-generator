import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";

import Footer from "./Footer";

describe("Footer", () => {
  it("renders the team logo with an accessible name", () => {
    render(<Footer />);

    expect(
      screen.getByRole("img", { name: "Logo del equipo BugSlayer" })
    ).toBeInTheDocument();
  });

  it("renders the team credit", () => {
    render(<Footer />);

    expect(screen.getByText("by BugSlayer team")).toBeInTheDocument();
  });
});
