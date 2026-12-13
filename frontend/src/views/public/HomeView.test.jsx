import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import { describe, expect, it } from "vitest";

import HomeView from "./HomeView";

function renderHome() {
  return render(
    <MemoryRouter>
      <HomeView />
    </MemoryRouter>
  );
}

describe("HomeView", () => {
  it("renders the hero heading", () => {
    renderHome();

    expect(
      screen.getByRole("heading", { name: /Tu próximo viaje empieza con un buen plan\./ })
    ).toBeInTheDocument();
  });

  it("links to the login and register pages", () => {
    renderHome();

    expect(screen.getByRole("link", { name: "Iniciar sesión" })).toHaveAttribute(
      "href",
      "/login"
    );
    expect(screen.getByRole("link", { name: "Crear una cuenta" })).toHaveAttribute(
      "href",
      "/register"
    );
  });

  it("renders the three feature cards", () => {
    renderHome();

    expect(screen.getByRole("region", { name: "Ventajas de la plataforma" })).toBeInTheDocument();
    expect(screen.getByRole("heading", { name: "Planifica" })).toBeInTheDocument();
    expect(screen.getByRole("heading", { name: "Organiza" })).toBeInTheDocument();
    expect(
      screen.getByRole("heading", { name: "Comparte tu experiencia" })
    ).toBeInTheDocument();
  });

  it("renders the route steps", () => {
    renderHome();

    expect(screen.getByText("Define tus actividades")).toBeInTheDocument();
    expect(screen.getByText("Organiza las paradas")).toBeInTheDocument();
    expect(screen.getByText("Disfruta el recorrido")).toBeInTheDocument();
  });
});
