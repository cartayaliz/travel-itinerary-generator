import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import { describe, expect, it } from "vitest";

import Layout from "./Layout";

describe("Layout", () => {
  it("renders the header, the main content and the footer", () => {
    render(
      <MemoryRouter>
        <Layout>
          <p>Contenido de la página</p>
        </Layout>
      </MemoryRouter>
    );

    expect(
      screen.getByRole("heading", { name: "Travel Itinerary Generator" })
    ).toBeInTheDocument();
    expect(screen.getByText("Contenido de la página")).toBeInTheDocument();
    expect(screen.getByText("by BugSlayer team")).toBeInTheDocument();
  });

  it("places children inside the main landmark", () => {
    render(
      <MemoryRouter>
        <Layout>
          <h2>Panel</h2>
        </Layout>
      </MemoryRouter>
    );

    expect(screen.getByRole("main")).toContainElement(
      screen.getByRole("heading", { name: "Panel" })
    );
  });
});
