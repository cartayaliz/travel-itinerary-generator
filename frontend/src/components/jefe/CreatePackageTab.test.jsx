import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import CreatePackageTab from "./CreatePackageTab";
import { crearPaquete } from "../../services/paqueteService";

vi.mock("../../services/paqueteService", () => ({
  crearPaquete: vi.fn(),
}));

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(crearPaquete).mockResolvedValue({});
});

describe("CreatePackageTab", () => {
  it("renderiza el formulario", () => {
    render(<CreatePackageTab />);

    expect(
      screen.getByRole("heading", { name: "Create Package" })
    ).toBeInTheDocument();
    expect(screen.getByLabelText("Package Name")).toBeInTheDocument();
    expect(screen.getByLabelText("Destination")).toBeInTheDocument();
  });

  it("valida que nombre y destino estén completos", async () => {
    const user = userEvent.setup();
    render(<CreatePackageTab />);

    await user.click(screen.getByRole("button", { name: "Create Package" }));

    expect(
      screen.getByText("Por favor, llena todos los campos.")
    ).toBeInTheDocument();
    expect(crearPaquete).not.toHaveBeenCalled();
  });

  it("crea el paquete y limpia el formulario", async () => {
    const user = userEvent.setup();
    render(<CreatePackageTab />);

    const nameInput = screen.getByLabelText("Package Name");
    const destinationInput = screen.getByLabelText("Destination");

    await user.type(nameInput, "  Habana Vieja  ");
    await user.type(destinationInput, "  La Habana  ");
    await user.click(screen.getByRole("button", { name: "Create Package" }));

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

  it("muestra el mensaje del backend cuando existe", async () => {
    const user = userEvent.setup();
    vi.mocked(crearPaquete).mockResolvedValue({ mensaje: "Listo" });

    render(<CreatePackageTab />);

    await user.type(screen.getByLabelText("Package Name"), "Habana");
    await user.type(screen.getByLabelText("Destination"), "Cuba");
    await user.click(screen.getByRole("button", { name: "Create Package" }));

    expect(await screen.findByText("Listo")).toBeInTheDocument();
  });

  it("muestra el error del backend", async () => {
    const user = userEvent.setup();
    vi.mocked(crearPaquete).mockRejectedValue(new Error("Duplicado"));

    render(<CreatePackageTab />);

    await user.type(screen.getByLabelText("Package Name"), "Habana");
    await user.type(screen.getByLabelText("Destination"), "Cuba");
    await user.click(screen.getByRole("button", { name: "Create Package" }));

    expect(await screen.findByText("Duplicado")).toBeInTheDocument();
  });

  it("usa un mensaje por defecto si el error no trae texto", async () => {
    const user = userEvent.setup();
    vi.mocked(crearPaquete).mockRejectedValue({});

    render(<CreatePackageTab />);

    await user.type(screen.getByLabelText("Package Name"), "Habana");
    await user.type(screen.getByLabelText("Destination"), "Cuba");
    await user.click(screen.getByRole("button", { name: "Create Package" }));

    expect(
      await screen.findByText("No se pudo crear el paquete turístico.")
    ).toBeInTheDocument();
  });

  it("limpia el formulario con el botón Limpiar", async () => {
    const user = userEvent.setup();
    render(<CreatePackageTab />);

    const nameInput = screen.getByLabelText("Package Name");
    const destinationInput = screen.getByLabelText("Destination");
    await user.type(nameInput, "Habana");
    await user.type(destinationInput, "Cuba");
    await user.click(screen.getByRole("button", { name: "Create Package" }));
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

    render(<CreatePackageTab />);

    await user.type(screen.getByLabelText("Package Name"), "Habana");
    await user.type(screen.getByLabelText("Destination"), "Cuba");
    await user.click(screen.getByRole("button", { name: "Create Package" }));

    expect(screen.getByRole("button", { name: "Guardando..." })).toBeDisabled();
    expect(screen.getByRole("button", { name: "Limpiar" })).toBeDisabled();

    resolveCreate({});
    await waitFor(() =>
      expect(screen.getByRole("button", { name: "Create Package" })).toBeEnabled()
    );
  });
});
