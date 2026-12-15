import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import CategoryTab from "./CategoryTab";
import {
  obtenerCategorias,
  crearCategoria,
  eliminarCategoria,
} from "../../services/categoriasService";

vi.mock("../../services/categoriasService", () => ({
  obtenerCategorias: vi.fn(),
  crearCategoria: vi.fn(),
  eliminarCategoria: vi.fn(),
}));

const categoriasMock = [
  { categoriaID: 1, nombre: "Museos" },
  { categoriaID: 2, nombre: "Miradores" },
];

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(obtenerCategorias).mockResolvedValue(categoriasMock);
  vi.mocked(crearCategoria).mockResolvedValue({});
  vi.mocked(eliminarCategoria).mockResolvedValue({});
});

describe("CategoryTab", () => {
  it("renderiza la vista y el formulario de creación por defecto", () => {
    render(<CategoryTab />);

    expect(
      screen.getByRole("heading", { name: "Categories" })
    ).toBeInTheDocument();
    expect(screen.getByLabelText("Category Name")).toBeInTheDocument();
    expect(
      screen.getAllByRole("button", { name: "Create Category" }).length
    ).toBeGreaterThanOrEqual(1);
    expect(
      screen.getByRole("button", { name: "Delete Category" })
    ).toBeInTheDocument();
  });

  it("valida que el nombre no esté vacío al crear", async () => {
    const user = userEvent.setup();
    render(<CategoryTab />);

    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Category",
    });
    await user.click(submitBtn);

    expect(
      screen.getByText("Por favor, ingresa el nombre de la categoría.")
    ).toBeInTheDocument();
    expect(crearCategoria).not.toHaveBeenCalled();
  });

  it("crea la categoría y limpia el campo", async () => {
    const user = userEvent.setup();
    render(<CategoryTab />);

    const input = screen.getByLabelText("Category Name");
    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Category",
    });

    await user.type(input, "  Museos  ");
    await user.click(submitBtn);

    await waitFor(() =>
      expect(crearCategoria).toHaveBeenCalledWith({ Nombre: "Museos" })
    );
    expect(
      screen.getByText('Categoría "Museos" creada exitosamente.')
    ).toBeInTheDocument();
    expect(input).toHaveValue("");
  });

  it("muestra el mensaje del backend al crear cuando existe", async () => {
    const user = userEvent.setup();
    vi.mocked(crearCategoria).mockResolvedValue({ mensaje: "Listo" });

    render(<CategoryTab />);

    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Category",
    });
    await user.type(screen.getByLabelText("Category Name"), "Museos");
    await user.click(submitBtn);

    expect(await screen.findByText("Listo")).toBeInTheDocument();
  });

  it("muestra el error del backend al crear", async () => {
    const user = userEvent.setup();
    vi.mocked(crearCategoria).mockRejectedValue(new Error("Duplicada"));

    render(<CategoryTab />);

    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Category",
    });
    await user.type(screen.getByLabelText("Category Name"), "Museos");
    await user.click(submitBtn);

    expect(await screen.findByText("Duplicada")).toBeInTheDocument();
  });

  it("usa un mensaje por defecto si el error al crear no trae texto", async () => {
    const user = userEvent.setup();
    vi.mocked(crearCategoria).mockRejectedValue({});

    render(<CategoryTab />);

    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Category",
    });
    await user.type(screen.getByLabelText("Category Name"), "Museos");
    await user.click(submitBtn);

    expect(
      await screen.findByText("No se pudo crear la categoría.")
    ).toBeInTheDocument();
  });

  it("limpia el formulario con el botón Limpiar", async () => {
    const user = userEvent.setup();
    render(<CategoryTab />);

    const input = screen.getByLabelText("Category Name");
    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Category",
    });

    await user.type(input, "Museos");
    await user.click(submitBtn);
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

    render(<CategoryTab />);

    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Category",
    });
    await user.type(screen.getByLabelText("Category Name"), "Museos");
    await user.click(submitBtn);

    expect(screen.getByRole("button", { name: "Guardando..." })).toBeDisabled();
    expect(screen.getByRole("button", { name: "Limpiar" })).toBeDisabled();

    resolveCreate({});
    await waitFor(() =>
      expect(
        screen.getAllByRole("button", { name: "Create Category" })[1]
      ).toBeEnabled()
    );
  });

  it("cambia a modo eliminar, carga las categorías y elimina la seleccionada", async () => {
    const user = userEvent.setup();
    vi.mocked(obtenerCategorias)
      .mockResolvedValueOnce(categoriasMock)
      .mockResolvedValueOnce([{ categoriaID: 2, nombre: "Miradores" }]);

    render(<CategoryTab />);

    await user.click(screen.getByRole("button", { name: "Delete Category" }));

    const select = await screen.findByLabelText("Select a Category to Delete");
    await waitFor(() => expect(select).toHaveValue("1"));

    await user.selectOptions(select, "2");
    const [, deleteSubmitBtn] = screen.getAllByRole("button", {
      name: "Delete Category",
    });
    await user.click(deleteSubmitBtn);

    await waitFor(() => expect(eliminarCategoria).toHaveBeenCalledWith("2"));
    expect(
      await screen.findByText('Categoría "Miradores" eliminada correctamente.')
    ).toBeInTheDocument();
    expect(obtenerCategorias).toHaveBeenCalledTimes(2);
  });

  it("muestra error si falla cargar categorías en modo eliminar", async () => {
    const user = userEvent.setup();
    vi.mocked(obtenerCategorias).mockRejectedValueOnce(new Error("Fallo red"));

    render(<CategoryTab />);

    await user.click(screen.getByRole("button", { name: "Delete Category" }));

    expect(await screen.findByText("Fallo red")).toBeInTheDocument();
  });

  it("muestra error si falla eliminar una categoría", async () => {
    const user = userEvent.setup();
    vi.mocked(eliminarCategoria).mockRejectedValueOnce(new Error("En uso"));

    render(<CategoryTab />);

    await user.click(screen.getByRole("button", { name: "Delete Category" }));
    await screen.findByLabelText("Select a Category to Delete");

    const [, deleteSubmitBtn] = screen.getAllByRole("button", {
      name: "Delete Category",
    });
    await user.click(deleteSubmitBtn);

    expect(await screen.findByText("En uso")).toBeInTheDocument();
  });
});