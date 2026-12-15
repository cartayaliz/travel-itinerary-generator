import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import PackageTab from "./PackageTab";
import {
  obtenerTodosLosPaquetes,
  crearPaquete,
  eliminarPaquete,
} from "../../services/paqueteService";

vi.mock("../../services/paqueteService", () => ({
  obtenerTodosLosPaquetes: vi.fn(),
  crearPaquete: vi.fn(),
  eliminarPaquete: vi.fn(),
}));

const paquetesMock = [
  { paqueteID: 1, nombre: "Habana Vieja", destino: "La Habana" },
  { paqueteID: 2, nombre: "Valle de Viñales", destino: "Pinar del Río" },
];

beforeEach(() => {
  vi.clearAllMocks();
  vi.spyOn(console, "error").mockImplementation(() => {});
  vi.mocked(obtenerTodosLosPaquetes).mockResolvedValue(paquetesMock);
  vi.mocked(crearPaquete).mockResolvedValue({});
  vi.mocked(eliminarPaquete).mockResolvedValue({});
});

describe("PackageTab", () => {
  it("renderiza la vista y el formulario de creación por defecto", () => {
    render(<PackageTab />);

    expect(
      screen.getByRole("heading", { name: "Packages" })
    ).toBeInTheDocument();
    expect(screen.getByLabelText("Package Name")).toBeInTheDocument();
    expect(screen.getByLabelText("Destination")).toBeInTheDocument();
    expect(
      screen.getAllByRole("button", { name: "Create Package" }).length
    ).toBeGreaterThanOrEqual(1);
    expect(
      screen.getByRole("button", { name: "Delete Package" })
    ).toBeInTheDocument();
  });

  it("valida que nombre y destino estén completos al crear", async () => {
    const user = userEvent.setup();
    render(<PackageTab />);

    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Package",
    });
    await user.click(submitBtn);

    expect(
      screen.getByText("Por favor, llena todos los campos.")
    ).toBeInTheDocument();
    expect(crearPaquete).not.toHaveBeenCalled();
  });

  it("valida que no falte destino si solo se llena el nombre", async () => {
    const user = userEvent.setup();
    render(<PackageTab />);

    await user.type(screen.getByLabelText("Package Name"), "Habana Vieja");
    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Package",
    });
    await user.click(submitBtn);

    expect(
      screen.getByText("Por favor, llena todos los campos.")
    ).toBeInTheDocument();
    expect(crearPaquete).not.toHaveBeenCalled();
  });

  it("crea el paquete y limpia el formulario", async () => {
    const user = userEvent.setup();
    render(<PackageTab />);

    const nameInput = screen.getByLabelText("Package Name");
    const destinationInput = screen.getByLabelText("Destination");
    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Package",
    });

    await user.type(nameInput, "  Habana Vieja  ");
    await user.type(destinationInput, "  La Habana  ");
    await user.click(submitBtn);

    await waitFor(() =>
      expect(crearPaquete).toHaveBeenCalledWith({
        Nombre: "Habana Vieja",
        Destino: "La Habana",
      })
    );
    expect(
      screen.getByText('Paquete "Habana Vieja" creado exitosamente.')
    ).toBeInTheDocument();
    expect(nameInput).toHaveValue("");
    expect(destinationInput).toHaveValue("");
  });

  it("muestra el mensaje del backend al crear cuando existe", async () => {
    const user = userEvent.setup();
    vi.mocked(crearPaquete).mockResolvedValue({ mensaje: "Listo" });

    render(<PackageTab />);

    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Package",
    });
    await user.type(screen.getByLabelText("Package Name"), "Habana");
    await user.type(screen.getByLabelText("Destination"), "Cuba");
    await user.click(submitBtn);

    expect(await screen.findByText("Listo")).toBeInTheDocument();
  });

  it("muestra el error del backend al crear", async () => {
    const user = userEvent.setup();
    vi.mocked(crearPaquete).mockRejectedValue(new Error("Duplicado"));

    render(<PackageTab />);

    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Package",
    });
    await user.type(screen.getByLabelText("Package Name"), "Habana");
    await user.type(screen.getByLabelText("Destination"), "Cuba");
    await user.click(submitBtn);

    expect(await screen.findByText("Duplicado")).toBeInTheDocument();
  });

  it("usa un mensaje por defecto si el error al crear no trae texto", async () => {
    const user = userEvent.setup();
    vi.mocked(crearPaquete).mockRejectedValue({});

    render(<PackageTab />);

    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Package",
    });
    await user.type(screen.getByLabelText("Package Name"), "Habana");
    await user.type(screen.getByLabelText("Destination"), "Cuba");
    await user.click(submitBtn);

    expect(
      await screen.findByText("No se pudo crear el paquete turístico.")
    ).toBeInTheDocument();
  });

  it("limpia el formulario con el botón Limpiar", async () => {
    const user = userEvent.setup();
    render(<PackageTab />);

    const nameInput = screen.getByLabelText("Package Name");
    const destinationInput = screen.getByLabelText("Destination");
    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Package",
    });

    await user.type(nameInput, "Habana");
    await user.type(destinationInput, "Cuba");
    await user.click(submitBtn);
    await screen.findByText('Paquete "Habana" creado exitosamente.');

    await user.type(nameInput, "X");
    await user.click(screen.getByRole("button", { name: "Limpiar" }));

    expect(nameInput).toHaveValue("");
    expect(destinationInput).toHaveValue("");
    expect(
      screen.queryByText('Paquete "Habana" creado exitosamente.')
    ).not.toBeInTheDocument();
  });

  it("deshabilita acciones mientras guarda", async () => {
    const user = userEvent.setup();
    let resolveCreate;
    vi.mocked(crearPaquete).mockReturnValue(
      new Promise((resolve) => {
        resolveCreate = resolve;
      })
    );

    render(<PackageTab />);

    const [, submitBtn] = screen.getAllByRole("button", {
      name: "Create Package",
    });
    await user.type(screen.getByLabelText("Package Name"), "Habana");
    await user.type(screen.getByLabelText("Destination"), "Cuba");
    await user.click(submitBtn);

    expect(screen.getByRole("button", { name: "Guardando..." })).toBeDisabled();
    expect(screen.getByRole("button", { name: "Limpiar" })).toBeDisabled();

    resolveCreate({});
    await waitFor(() =>
      expect(
        screen.getAllByRole("button", { name: "Create Package" })[1]
      ).toBeEnabled()
    );
  });

  it("cambia a modo eliminar, carga los paquetes y elimina el seleccionado", async () => {
    const user = userEvent.setup();
    vi.mocked(obtenerTodosLosPaquetes)
      .mockResolvedValueOnce(paquetesMock)
      .mockResolvedValueOnce([
        { paqueteID: 1, nombre: "Habana Vieja", destino: "La Habana" },
      ]);

    render(<PackageTab />);

    await user.click(screen.getByRole("button", { name: "Delete Package" }));

    const select = await screen.findByLabelText("Select a Package to Delete");
    await waitFor(() => expect(select).toHaveValue("1"));

    await user.selectOptions(select, "2");
    const [, deleteSubmitBtn] = screen.getAllByRole("button", {
      name: "Delete Package",
    });
    await user.click(deleteSubmitBtn);

    await waitFor(() => expect(eliminarPaquete).toHaveBeenCalledWith("2"));
    expect(
      await screen.findByText('Paquete "Valle de Viñales" eliminado correctamente.')
    ).toBeInTheDocument();
    expect(obtenerTodosLosPaquetes).toHaveBeenCalledTimes(2);
  });

  it("muestra error si falla cargar paquetes en modo eliminar", async () => {
    const user = userEvent.setup();
    vi.mocked(obtenerTodosLosPaquetes).mockRejectedValueOnce(
      new Error("Fallo red")
    );

    render(<PackageTab />);

    await user.click(screen.getByRole("button", { name: "Delete Package" }));

    expect(await screen.findByText("Fallo red")).toBeInTheDocument();
  });

  it("muestra error si falla eliminar un paquete", async () => {
    const user = userEvent.setup();
    vi.mocked(eliminarPaquete).mockRejectedValueOnce(
      new Error("Tiene itinerarios")
    );

    render(<PackageTab />);

    await user.click(screen.getByRole("button", { name: "Delete Package" }));
    await screen.findByLabelText("Select a Package to Delete");

    const [, deleteSubmitBtn] = screen.getAllByRole("button", {
      name: "Delete Package",
    });
    await user.click(deleteSubmitBtn);

    expect(await screen.findByText("Tiene itinerarios")).toBeInTheDocument();
  });
});