import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import AuthorizeGuidesTab from "./AuthorizeGuidesTab";
import {
  autorizarPaquetesAGuia,
  obtenerTodosLosGuias,
} from "../../services/guiaService";
import { obtenerTodosLosPaquetes } from "../../services/paqueteService";

vi.mock("../../services/guiaService", () => ({
  autorizarPaquetesAGuia: vi.fn(),
  obtenerTodosLosGuias: vi.fn(),
}));

vi.mock("../../services/paqueteService", () => ({
  obtenerTodosLosPaquetes: vi.fn(),
}));

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(obtenerTodosLosGuias).mockResolvedValue([
    { usuarioID: 3, nombre: "Ana" },
    { guiaID: 4, nombre: "Luis" },
  ]);
  vi.mocked(obtenerTodosLosPaquetes).mockResolvedValue([
    { paqueteID: 10, nombre: "La Habana" },
    { paqueteID: 11, nombre: "Viñales" },
  ]);
  vi.mocked(autorizarPaquetesAGuia).mockResolvedValue({});
});

describe("AuthorizeGuidesTab", () => {
  it("carga los guías y paquetes en los selectores y selecciona el primero por defecto", async () => {
    render(<AuthorizeGuidesTab />);

    expect(
      await screen.findByRole("option", { name: "Ana" })
    ).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "Luis" })).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "La Habana" })).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "Viñales" })).toBeInTheDocument();

    await waitFor(() => {
      expect(screen.getByLabelText("Select a Guide")).toHaveValue("3");
      expect(screen.getByLabelText("Select a Tour Package")).toHaveValue("10");
    });
  });

  it("exige seleccionar guía y paquete cuando no hay datos disponibles", async () => {
    vi.mocked(obtenerTodosLosGuias).mockResolvedValue([]);
    vi.mocked(obtenerTodosLosPaquetes).mockResolvedValue([]);

    render(<AuthorizeGuidesTab />);

    await waitFor(() => {
      expect(obtenerTodosLosGuias).toHaveBeenCalled();
      expect(obtenerTodosLosPaquetes).toHaveBeenCalled();
    });

    const form = screen
      .getByRole("button", { name: "Authorize Guide" })
      .closest("form");
    fireEvent.submit(form);

    expect(
      await screen.findByText("Por favor, seleccione un guía y un paquete.")
    ).toBeInTheDocument();
    expect(autorizarPaquetesAGuia).not.toHaveBeenCalled();
  });

  it("autoriza al guía con el paquete elegido", async () => {
    const user = userEvent.setup();
    render(<AuthorizeGuidesTab />);

    await screen.findByRole("option", { name: "Ana" });
    await user.selectOptions(screen.getByLabelText("Select a Guide"), "3");
    await user.selectOptions(
      screen.getByLabelText("Select a Tour Package"),
      "10"
    );
    await user.click(screen.getByRole("button", { name: "Authorize Guide" }));

    await waitFor(() =>
      expect(autorizarPaquetesAGuia).toHaveBeenCalledWith("3", ["10"])
    );
    expect(
      screen.getByText(
        "El guía Ana ha sido autorizado para el paquete La Habana."
      )
    ).toBeInTheDocument();
  });

  it("muestra el error del backend al autorizar", async () => {
    const user = userEvent.setup();
    vi.mocked(autorizarPaquetesAGuia).mockRejectedValue(
      new Error("No autorizado")
    );

    render(<AuthorizeGuidesTab />);

    await screen.findByRole("option", { name: "Ana" });
    await user.selectOptions(screen.getByLabelText("Select a Guide"), "3");
    await user.selectOptions(
      screen.getByLabelText("Select a Tour Package"),
      "10"
    );
    await user.click(screen.getByRole("button", { name: "Authorize Guide" }));

    expect(await screen.findByText("No autorizado")).toBeInTheDocument();
  });

  it("usa un mensaje por defecto si el error no trae texto", async () => {
    const user = userEvent.setup();
    vi.mocked(autorizarPaquetesAGuia).mockRejectedValue({});

    render(<AuthorizeGuidesTab />);

    await screen.findByRole("option", { name: "Ana" });
    await user.selectOptions(screen.getByLabelText("Select a Guide"), "3");
    await user.selectOptions(
      screen.getByLabelText("Select a Tour Package"),
      "10"
    );
    await user.click(screen.getByRole("button", { name: "Authorize Guide" }));

    expect(
      await screen.findByText("Error al autorizar al guía.")
    ).toBeInTheDocument();
  });

  it("avisa si falla la carga de guías o paquetes", async () => {
    vi.mocked(obtenerTodosLosPaquetes).mockRejectedValue(new Error("boom"));

    render(<AuthorizeGuidesTab />);

    expect(
      await screen.findByText("Error al cargar guías y paquetes.")
    ).toBeInTheDocument();
  });

  it("deshabilita el botón mientras autoriza", async () => {
    const user = userEvent.setup();
    let resolveAuthorize;
    vi.mocked(autorizarPaquetesAGuia).mockReturnValue(
      new Promise((resolve) => {
        resolveAuthorize = resolve;
      })
    );

    render(<AuthorizeGuidesTab />);

    await screen.findByRole("option", { name: "Ana" });
    await user.selectOptions(screen.getByLabelText("Select a Guide"), "3");
    await user.selectOptions(
      screen.getByLabelText("Select a Tour Package"),
      "10"
    );
    await user.click(screen.getByRole("button", { name: "Authorize Guide" }));

    const pendingButton = screen.getByRole("button", {
      name: "Authorizing...",
    });
    expect(pendingButton).toBeDisabled();

    resolveAuthorize({});
    await waitFor(() =>
      expect(
        screen.getByRole("button", { name: "Authorize Guide" })
      ).toBeEnabled()
    );
  });
});