import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import CategoryTab from "./CategoryTab";
import {
  obtenerCategorias,
  crearCategoria,
  eliminarCategoria,
} from "../../services/categoriasService";
import {
  obtenerTodosLosPaquetes,
  asignarCategoriasAPaquete,
} from "../../services/paqueteService";

vi.mock("./Category/CreateCategory", () => ({
  default: () => <div>create-category</div>,
}));

vi.mock("./Category/DeleteCategory", () => ({
  default: () => <div>delete-category</div>,
}));

vi.mock("./Category/AssignCategory", () => ({
  default: () => <div>assign-category</div>,
}));

vi.mock("../../services/categoriasService", () => ({
  obtenerCategorias: vi.fn(),
  crearCategoria: vi.fn(),
  eliminarCategoria: vi.fn(),
}));

vi.mock("../../services/paqueteService", () => ({
  obtenerTodosLosPaquetes: vi.fn(),
  asignarCategoriasAPaquete: vi.fn(),
}));

beforeEach(() => {
  vi.clearAllMocks();
});

describe("CategoryTab", () => {
  it("renderiza Categories y muestra CreateCategory por defecto", () => {
    render(<CategoryTab />);

    expect(
      screen.getByRole("heading", { name: "Categories" })
    ).toBeInTheDocument();
    expect(screen.getByText("create-category")).toBeInTheDocument();
    expect(screen.queryByText("delete-category")).not.toBeInTheDocument();
    expect(screen.queryByText("assign-category")).not.toBeInTheDocument();
    expect(
      screen.getByRole("button", { name: "Create Category" })
    ).toBeDisabled();
    expect(
      screen.getByRole("button", { name: "Delete Category" })
    ).toBeEnabled();
    expect(
      screen.getByRole("button", { name: "Assign Category" })
    ).toBeEnabled();
  });

  it("alterna entre Create Category, Delete Category y Assign Category", async () => {
    const user = userEvent.setup();
    render(<CategoryTab />);

    await user.click(screen.getByRole("button", { name: "Delete Category" }));
    expect(screen.getByText("delete-category")).toBeInTheDocument();
    expect(screen.queryByText("create-category")).not.toBeInTheDocument();
    expect(screen.queryByText("assign-category")).not.toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Assign Category" }));
    await waitFor(() =>
      expect(screen.getByText("assign-category")).toBeInTheDocument()
    );
    expect(screen.queryByText("delete-category")).not.toBeInTheDocument();
    expect(screen.queryByText("create-category")).not.toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Create Category" }));
    expect(screen.getByText("create-category")).toBeInTheDocument();
    expect(screen.queryByText("assign-category")).not.toBeInTheDocument();
  });
});