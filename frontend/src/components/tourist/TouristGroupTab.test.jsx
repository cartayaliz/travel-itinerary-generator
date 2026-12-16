import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import TouristGroupTab from "./TouristGroupTab";

describe("TouristGroupTab", () => {
  it("shows the group and the other tourists who belong to it", () => {
    render(<TouristGroupTab
      loading={false}
      profile={{
        nombre: "Marta López",
        userName: "marta",
        grupoNombre: "Familia García",
        companerosDeGrupo: [
          { usuarioID: 8, nombre: "Ana García", userName: "ana" },
          { usuarioID: 9, nombre: "Luis García", userName: "luis" },
        ],
      }}
    />);
    expect(screen.getByRole("heading", { name: "Familia García" })).toBeInTheDocument();
    expect(screen.getByText("Marta López")).toBeInTheDocument();
    expect(screen.getByText("Ana García")).toBeInTheDocument();
    expect(screen.getByText("Luis García")).toBeInTheDocument();
    expect(screen.getByText("3 members")).toBeInTheDocument();
  });

  it("explains when the tourist does not belong to a group", () => {
    render(<TouristGroupTab loading={false} profile={{ grupoNombre: null, companerosDeGrupo: [] }} />);
    expect(screen.getByRole("heading", { name: "You are not in a group yet" })).toBeInTheDocument();
    expect(screen.getByText(/Your group and its members will appear here/)).toBeInTheDocument();
  });

  it("shows a loading state", () => {
    render(<TouristGroupTab loading profile={null} />);
    expect(screen.getByText("Loading your travel group...")).toBeInTheDocument();
  });
});
