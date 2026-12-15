import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import ItineraryEditor from "./ItineraryEditor";
import { obtenerParadasDeItinerario } from "../../../services/itinerarioService";

vi.mock("../../../services/itinerarioService", () => ({
  obtenerParadasDeItinerario: vi.fn(),
}));

const ITINERARY = {
  itinerarioID: 5,
  nombre: "Ruta Norte",
  cantidadActividades: 3,
  proporcionVisitas: 40,
  proporcionExcursiones: 30,
  proporcionTalleres: 30,
  coberturaCategorias: 80,
};

const STOPS = [
  { paradaID: 1, nombre: "Museo" },
  { paradaID: 2, nombre: "Parque" },
];

const EXTRA_STOP = { paradaID: 3, nombre: "Playa" };

function renderEditor(props = {}) {
  const handlers = {
    onSave: vi.fn().mockResolvedValue(true),
    onCancel: vi.fn(),
    ...props,
  };

  render(
    <ItineraryEditor
      itinerary={ITINERARY}
      availableStops={[EXTRA_STOP]}
      saving={false}
      {...handlers}
    />
  );

  return handlers;
}

beforeEach(() => {
  vi.mocked(obtenerParadasDeItinerario).mockReset();
  vi.mocked(obtenerParadasDeItinerario).mockResolvedValue(STOPS);
});

describe("ItineraryEditor", () => {
  it("carga las paradas actuales del itinerario", async () => {
    renderEditor();

    expect(screen.getByText("Edit Itinerary")).toBeInTheDocument();
    expect(screen.getByLabelText("Itinerary Name")).toHaveValue("Ruta Norte");

    await waitFor(() =>
      expect(obtenerParadasDeItinerario).toHaveBeenCalledWith(5)
    );

    expect(
      await screen.findByText("Itinerary Order (2 selected)")
    ).toBeInTheDocument();
    expect(screen.getByLabelText("Order for Museo")).toHaveValue("1");
  });

  it("muestra el error si el id del itinerario no es válido", async () => {
    renderEditor({ itinerary: { nombre: "Sin id" } });

    expect(
      await screen.findByText("El identificador del itinerario no es válido.")
    ).toBeInTheDocument();
    expect(obtenerParadasDeItinerario).not.toHaveBeenCalled();
  });

  it("muestra el error si fallan las paradas", async () => {
    obtenerParadasDeItinerario.mockRejectedValue(new Error("sin red"));

    renderEditor();

    expect(await screen.findByText("sin red")).toBeInTheDocument();
  });

  it("permite añadir, reordenar y quitar paradas antes de guardar", async () => {
    const user = userEvent.setup();
    const handlers = renderEditor();

    await screen.findByText("Itinerary Order (2 selected)");

    await user.click(screen.getByRole("checkbox", { name: "Playa" }));
    expect(screen.getByText("Itinerary Order (3 selected)")).toBeInTheDocument();

    await user.selectOptions(screen.getByLabelText("Order for Playa"), "1");
    expect(screen.getByLabelText("Order for Playa")).toHaveValue("1");

    await user.click(screen.getAllByRole("button", { name: "Remove" })[2]);
    expect(screen.getByText("Itinerary Order (2 selected)")).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Save Changes" }));

    await waitFor(() => expect(handlers.onSave).toHaveBeenCalledTimes(1));
    expect(handlers.onSave).toHaveBeenCalledWith(
      ITINERARY,
      expect.objectContaining({
        mode: "manual",
        nombre: "Ruta Norte",
        cantidadActividades: 3,
      })
    );
    expect(handlers.onSave.mock.calls[0][1].selectedStops).toHaveLength(2);
    expect(handlers.onCancel).toHaveBeenCalledTimes(1);
  });

  it("permite guardar un itinerario sin paradas", async () => {
    const user = userEvent.setup();
    obtenerParadasDeItinerario.mockResolvedValue([]);
    const handlers = renderEditor();

    expect(
      await screen.findByText(
        "No stops selected. You can save an empty itinerary."
      )
    ).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Save Changes" }));

    await waitFor(() => expect(handlers.onSave).toHaveBeenCalled());
    expect(handlers.onSave.mock.calls[0][1].selectedStops).toEqual([]);
  });

  it("valida los campos antes de guardar", async () => {
    const handlers = renderEditor();
    await screen.findByText("Itinerary Order (2 selected)");

    fireEvent.change(screen.getByLabelText("Itinerary Name"), {
      target: { value: "" },
    });
    fireEvent.submit(document.querySelector("form"));

    expect(screen.getByText("Please fill all fields.")).toBeInTheDocument();
    expect(handlers.onSave).not.toHaveBeenCalled();
  });

  it("no cancela si el guardado falla", async () => {
    const user = userEvent.setup();
    const handlers = renderEditor({
      onSave: vi.fn().mockResolvedValue(false),
    });
    await screen.findByText("Itinerary Order (2 selected)");

    await user.click(screen.getByRole("button", { name: "Save Changes" }));

    await waitFor(() => expect(handlers.onSave).toHaveBeenCalled());
    expect(handlers.onCancel).not.toHaveBeenCalled();
  });

  it("deshabilita el guardado mientras se guarda y delega cancelar", async () => {
    const user = userEvent.setup();
    const handlers = renderEditor({ saving: true });
    await screen.findByText("Itinerary Order (2 selected)");

    expect(screen.getByRole("button", { name: "Saving..." })).toBeDisabled();
    expect(screen.getByRole("button", { name: "Cancel" })).toBeDisabled();

    await user.click(screen.getByRole("button", { name: "Cancel" }));

    expect(handlers.onCancel).not.toHaveBeenCalled();
  });
});
