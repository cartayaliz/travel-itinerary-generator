import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import { describe, expect, it } from "vitest";

import Header from "./Header";

function renderHeader() {
  return render(
    <MemoryRouter>
      <Header />
    </MemoryRouter>
  );
}

describe("Header", () => {
  it("renders the product name and subtitle", () => {
    renderHeader();

    expect(
      screen.getByRole("heading", { name: "Travel Itinerary Generator" })
    ).toBeInTheDocument();
    expect(
      screen.getByText("Sistema de gestión de itinerarios turísticos")
    ).toBeInTheDocument();
  });

  it("links to the login and register pages", () => {
    renderHeader();

    expect(screen.getByRole("link", { name: "Iniciar Sesión" })).toHaveAttribute(
      "href",
      "/login"
    );
    expect(screen.getByRole("link", { name: "Registrarse" })).toHaveAttribute(
      "href",
      "/register"
    );
  });
});
