import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import CreateItineraryTab from "./CreateItineraryTab";
import { obtenerTodosLosGuias } from "../../services/guiaService";
import { crearItinerarioManual } from "../../services/itinerarioService";

vi.mock("../../services/guiaService", () => ({
  obtenerTodosLosGuias: vi.fn(),
}));

vi.mock("../../services/itinerarioService", () => ({
  crearItinerarioManual: vi.fn(),
}));

vi.mock("../guide/ManualItineraryForm", () => ({
  default: ({ onCreate, saving }) => (
    <div>
      manual-itinerary-form
      <span data-testid="form-saving">{String(saving)}</span>
      <button type="button" onClick={() => onCreate({ nombre: "Ruta" })}>
        form-submit
      </button>
    </div>
  ),
}));

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(obtenerTodosLosGuias).mockResolvedValue([
    { usuarioID: 3, nombre: "Ana" },
    { usuarioID: 4, nombre: "Luis" },
  ]);
  vi.mocked(crearItinerarioManual).mockResolvedValue({});
});

describe("CreateItineraryTab", () => {
  it("carga los guías y pide seleccionar uno", async () => {
    render(<CreateItineraryTab />);

    expect(
      await screen.findByRole("option", { name: "Ana" })
    ).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "Luis" })).toBeInTheDocument();
    expect(
      screen.getByText("Please select a guide to enable the creation form.")
    ).toBeInTheDocument();

    expect(screen.queryByText("manual-itinerary-form")).not.toBeInTheDocument();
  });

  it("muestra el formulario al elegir un guía y crea con su id", async () => {
    const user = userEvent.setup();
    render(<CreateItineraryTab />);

    await screen.findByRole("option", { name: "Ana" });
    await user.selectOptions(screen.getByLabelText("Assign to Guide"), "3");

    expect(screen.getByText("manual-itinerary-form")).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "form-submit" }));

    await waitFor(() =>
      expect(crearItinerarioManual).toHaveBeenCalledWith({
        nombre: "Ruta",
        GuiaID: 3,
      })
    );
    expect(
      screen.getByText("¡Itinerario creado exitosamente para el guía!")
    ).toBeInTheDocument();
  });

  it("muestra el error del backend al crear", async () => {
    const user = userEvent.setup();
    vi.mocked(crearItinerarioManual).mockRejectedValue(
      new Error("El guía no existe")
    );

    render(<CreateItineraryTab />);

    await screen.findByRole("option", { name: "Ana" });
    await user.selectOptions(screen.getByLabelText("Assign to Guide"), "3");
    await user.click(screen.getByRole("button", { name: "form-submit" }));

    expect(
      await screen.findByText("El guía no existe")
    ).toBeInTheDocument();
  });

  it("usa un mensaje por defecto si el error no trae texto", async () => {
    const user = userEvent.setup();
    vi.mocked(crearItinerarioManual).mockRejectedValue({});

    render(<CreateItineraryTab />);

    await screen.findByRole("option", { name: "Ana" });
    await user.selectOptions(screen.getByLabelText("Assign to Guide"), "3");
    await user.click(screen.getByRole("button", { name: "form-submit" }));

    expect(
      await screen.findByText("Error al crear el itinerario.")
    ).toBeInTheDocument();
  });

  it("avisa si no se pueden cargar los guías", async () => {
    vi.mocked(obtenerTodosLosGuias).mockRejectedValue(new Error("boom"));

    render(<CreateItineraryTab />);

    expect(
      await screen.findByText("No se pudieron cargar los guías.")
    ).toBeInTheDocument();
  });

  it("pasa el estado de guardado al formulario y lo marca como guardando", async () => {
    const user = userEvent.setup();
    let resolveCreate;
    vi.mocked(crearItinerarioManual).mockReturnValue(
      new Promise((resolve) => {
        resolveCreate = resolve;
      })
    );

    render(<CreateItineraryTab />);

    await screen.findByRole("option", { name: "Ana" });
    await user.selectOptions(screen.getByLabelText("Assign to Guide"), "3");
    expect(screen.getByTestId("form-saving")).toHaveTextContent("false");

    await user.click(screen.getByRole("button", { name: "form-submit" }));

    await waitFor(() =>
      expect(screen.getByTestId("form-saving")).toHaveTextContent("true")
    );

    resolveCreate({});
    await waitFor(() =>
      expect(screen.getByTestId("form-saving")).toHaveTextContent("false")
    );
  });
});
