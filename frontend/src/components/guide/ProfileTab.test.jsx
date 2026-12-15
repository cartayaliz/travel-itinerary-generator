import { render, screen } from "@testing-library/react";
import { beforeEach, describe, expect, it } from "vitest";

import ProfileTab from "./ProfileTab";

beforeEach(() => {
  localStorage.clear();
});

describe("ProfileTab", () => {
  it("renders the stored guide profile", () => {
    localStorage.setItem("usuarioID", "42");
    localStorage.setItem("nombre", "Laura Gómez");

    render(<ProfileTab />);

    expect(screen.getByRole("heading", { name: "My Profile" })).toBeInTheDocument();
    expect(screen.getByText("42")).toBeInTheDocument();
    expect(screen.getByText("Laura Gómez")).toBeInTheDocument();
    expect(screen.getByText("Tour Guide")).toBeInTheDocument();
  });

  it("falls back when there is no stored profile", () => {
    render(<ProfileTab />);

    expect(screen.getByText("N/A")).toBeInTheDocument();
    expect(screen.getAllByText("Tour Guide").length).toBeGreaterThanOrEqual(1);
  });
});
