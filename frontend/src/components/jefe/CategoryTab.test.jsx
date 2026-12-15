import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import CreateCategoryTab from "./CreateCategoryTab";
import { crearCategoria } from "../../services/categoriasService";

vi.mock("../../services/categoriasService", () => ({
  crearCategoria: vi.fn(),
}));

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(crearCategoria).mockResolvedValue({});
});

describe("CreateCategoryTab", () => {
  it("renderiza el formulario", () => {
    render(<CreateCategoryTab />);

    expect(
      screen.getByRole("heading", { name: "Create Category" })
    ).toBeInTheDocument();
    expect(screen.getByLabelText("Category Name")).toBeInTheDocument();
  });

  it("valida que el nombre no esté vacío", async () => {
    const user = userEvent.setup();
    render(<CreateCategoryTab />);

    await user.click(screen.getByRole("button", { name: "Create Category" }));

    expect(
      screen.getByText("Por favor, ingresa el nombre de la categoría.")
    ).toBeInTheDocument();
    expect(crearCategoria).not.toHaveBeenCalled();
  });

  it("crea la categoría y limpia el campo", async () => {
    const user = userEvent.setup();
    render(<CreateCategoryTab />);

    const input = screen.getByLabelText("Category Name");
    await user.type(input, "  Museos  ");
    await user.click(screen.getByRole("button", { name: "Create Category" }));

    await waitFor(() =>
      expect(crearCategoria).toHaveBeenCalledWith({ Nombre: "Museos" })
    );
    expect(
      screen.getByText('Categoría "Museos" creada exitosamente.')
    ).toBeInTheDocument();
    expect(input).toHaveValue("");
  });

  it("muestra el mensaje del backend cuando existe", async () => {
    const user = userEvent.setup();
    vi.mocked(crearCategoria).mockResolvedValue({ mensaje: "Listo" });

    render(<CreateCategoryTab />);

    await user.type(screen.getByLabelText("Category Name"), "Museos");
    await user.click(screen.getByRole("button", { name: "Create Category" }));

    expect(await screen.findByText("Listo")).toBeInTheDocument();
  });

  it("muestra el error del backend", async () => {
    const user = userEvent.setup();
    vi.mocked(crearCategoria).mockRejectedValue(new Error("Duplicada"));

    render(<CreateCategoryTab />);

    await user.type(screen.getByLabelText("Category Name"), "Museos");
    await user.click(screen.getByRole("button", { name: "Create Category" }));

    expect(await screen.findByText("Duplicada")).toBeInTheDocument();
  });

  it("usa un mensaje por defecto si el error no trae texto", async () => {
    const user = userEvent.setup();
    vi.mocked(crearCategoria).mockRejectedValue({});

    render(<CreateCategoryTab />);

    await user.type(screen.getByLabelText("Category Name"), "Museos");
    await user.click(screen.getByRole("button", { name: "Create Category" }));

    expect(
      await screen.findByText("No se pudo crear la categoría.")
    ).toBeInTheDocument();
  });

  it("limpia el formulario con el botón Limpiar", async () => {
    const user = userEvent.setup();
    render(<CreateCategoryTab />);

    const input = screen.getByLabelText("Category Name");
    await user.type(input, "Museos");
    await user.click(screen.getByRole("button", { name: "Create Category" }));
    await screen.findByText('Categoría "Museos" creada exitosamente.');

    await user.type(input, "Otra");
    await user.click(screen.getByRole("button", { name: "Limpiar" }));

    expect(input).toHaveValue("");
    expect(
      screen.queryByText('Categoría "Museos" creada exitosamente.')
    ).not.toBeInTheDocument();
  });

  it("deshabilita acciones mientras guarda", async () => {
    const user = userEvent.setup();
    let resolveCreate;
    vi.mocked(crearCategoria).mockReturnValue(
      new Promise((resolve) => {
        resolveCreate = resolve;
      })
    );

    render(<CreateCategoryTab />);

    await user.type(screen.getByLabelText("Category Name"), "Museos");
    await user.click(screen.getByRole("button", { name: "Create Category" }));

    expect(screen.getByRole("button", { name: "Guardando..." })).toBeDisabled();
    expect(screen.getByRole("button", { name: "Limpiar" })).toBeDisabled();

    resolveCreate({});
    await waitFor(() =>
      expect(screen.getByRole("button", { name: "Create Category" })).toBeEnabled()
    );
  });
});
