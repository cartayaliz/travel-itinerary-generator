import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import ItineraryForm from "./ItineraryForm";

const STOPS = [
  { paradaID: 1, nombre: "Museo" },
  { paradaID: 2, nombre: "Parque" },
  { paradaID: 3, nombre: "Playa" },
];

const PACKAGES = [
  { paqueteID: 8, nombrePaquete: "Package North" },
];

function renderForm(props = {}) {
  return render(
    <ItineraryForm
      onCreate={vi.fn().mockResolvedValue(true)}
      onCancel={vi.fn()}
      saving={false}
      availableStops={STOPS}
      availablePackages={PACKAGES}
      {...props}
    />
  );
}

async function fillManual(user) {
  await user.type(screen.getByLabelText("Itinerary Name"), "Ruta Norte");
  fireEvent.change(screen.getByLabelText("Number of Activities"), {
    target: { value: "3" },
  });
}

describe("ItineraryForm", () => {
  it("muestra el modo manual por defecto", () => {
    renderForm();

    expect(
      screen.getByRole("heading", { name: "Create New Itinerary" })
    ).toBeInTheDocument();
    expect(
      screen.getByRole("button", { name: "Manual" })
    ).toHaveAttribute("aria-pressed", "true");
    expect(screen.getByLabelText("Itinerary Name")).toBeInTheDocument();
    expect(screen.getByText("Museo")).toBeInTheDocument();
  });

  it("cambia entre los modos manual y automático", async () => {
    const user = userEvent.setup();
    renderForm();

    await user.click(screen.getByRole("button", { name: "Automatic" }));

    expect(
      screen.getByRole("heading", { name: "Generate Automatic Itinerary" })
    ).toBeInTheDocument();
    expect(screen.getByLabelText("Total Activities")).toBeInTheDocument();
    expect(screen.queryByLabelText("Itinerary Name")).not.toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Manual" }));

    expect(screen.getByLabelText("Itinerary Name")).toBeInTheDocument();
  });

  it("avisa de los campos obligatorios y no envía", async () => {
    const onCreate = vi.fn();
    renderForm({ onCreate });

    fireEvent.submit(document.querySelector("form"));

    expect(screen.getByText("Please fill all fields.")).toBeInTheDocument();
    expect(onCreate).not.toHaveBeenCalled();
  });

  it("envía un itinerario manual con las paradas ordenadas", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn().mockResolvedValue(true);
    const onCancel = vi.fn();
    renderForm({ onCreate, onCancel });

    await fillManual(user);
    fireEvent.change(screen.getByLabelText("Visits Proportion (%)"), {
      target: { value: "40" },
    });
    fireEvent.change(screen.getByLabelText("Category Coverage (%)"), {
      target: { value: "80" },
    });
    await user.click(screen.getAllByRole("checkbox")[0]);
    await user.click(screen.getAllByRole("checkbox")[1]);
    await user.click(screen.getByRole("button", { name: "Save" }));

    await waitFor(() => expect(onCreate).toHaveBeenCalledTimes(1));
    expect(onCreate).toHaveBeenCalledWith({
      mode: "manual",
      nombre: "Ruta Norte",
      cantidadActividades: 3,
      proporcionVisitas: 40,
      proporcionExcursiones: null,
      proporcionTalleres: null,
      coberturaCategorias: 80,
      selectedStops: [
        { paradaID: 1, nombre: "Museo", orden: 1 },
        { paradaID: 2, nombre: "Parque", orden: 2 },
      ],
    });
    expect(onCancel).toHaveBeenCalledTimes(1);
  });

  it("quita una parada al desmarcarla y permite reordenar", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn().mockResolvedValue(true);
    renderForm({ onCreate });

    await fillManual(user);
    await user.click(screen.getAllByRole("checkbox")[0]);
    await user.click(screen.getAllByRole("checkbox")[1]);

    expect(screen.getByText("Itinerary Order (2 selected)")).toBeInTheDocument();

    const positionSelect = screen.getByLabelText("Order for Parque");
    fireEvent.change(positionSelect, { target: { value: "1" } });

    expect(screen.getByLabelText("Order for Parque")).toHaveValue("1");
    expect(screen.getByLabelText("Order for Museo")).toHaveValue("2");

    await user.click(screen.getAllByRole("button", { name: "Remove" })[0]);

    expect(screen.getByText("Itinerary Order (1 selected)")).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Save" }));

    await waitFor(() => expect(onCreate).toHaveBeenCalled());
    expect(onCreate.mock.calls[0][0].selectedStops).toEqual([
      { paradaID: 1, nombre: "Museo", orden: 1 },
    ]);
  });

  it("envía un itinerario automático con sus parámetros", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn().mockResolvedValue(true);
    renderForm({ onCreate });

    await user.click(screen.getByRole("button", { name: "Automatic" }));
    fireEvent.change(screen.getByLabelText("Total Activities"), {
      target: { value: "4" },
    });
    await user.click(screen.getByRole("checkbox", { name: "Package North" }));
    await user.click(screen.getByRole("checkbox", { name: "Visit" }));
    await user.click(screen.getByRole("checkbox", { name: "Workshop" }));
    await user.selectOptions(screen.getByLabelText("Maximum Effort Level"), "2");
    fireEvent.change(
      screen.getByLabelText("Minimum Category Coverage (%)"),
      { target: { value: "50" } }
    );
    fireEvent.change(screen.getByLabelText("Start Time"), {
      target: { value: "09:00" },
    });
    fireEvent.change(screen.getByLabelText("Closing Time"), {
      target: { value: "18:00" },
    });
    await user.click(screen.getByRole("button", { name: "Generate" }));

    await waitFor(() => expect(onCreate).toHaveBeenCalledTimes(1));
    expect(onCreate).toHaveBeenCalledWith({
      mode: "auto",
      cantidadTotal: 4,
      tiposActividadPermitidos: [1, 3],
      nivelEsfuerzoMaximo: 2,
      coberturaCategoriasMinima: 50,
      horaInicio: "09:00:00",
      horarioCierre: "18:00:00",
      PaquetesID: [8],
    });
  });

  it("pide al menos un tipo de actividad en modo automático", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn();
    renderForm({ onCreate });

    await user.click(screen.getByRole("button", { name: "Automatic" }));
    fireEvent.change(screen.getByLabelText("Total Activities"), {
      target: { value: "4" },
    });
    await user.click(screen.getByRole("checkbox", { name: "Package North" }));
    await user.click(screen.getByRole("button", { name: "Generate" }));

    expect(
      screen.getByText("Select at least one allowed activity type.")
    ).toBeInTheDocument();
    expect(onCreate).not.toHaveBeenCalled();
  });

  it("no envía mientras se está guardando", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn();
    renderForm({ onCreate, saving: true });

    expect(screen.getByRole("button", { name: "Saving..." })).toBeDisabled();
    expect(screen.getByRole("button", { name: "Manual" })).toBeDisabled();
    expect(screen.getByRole("button", { name: "Automatic" })).toBeDisabled();

    await user.click(screen.getByRole("button", { name: "Saving..." }));

    expect(onCreate).not.toHaveBeenCalled();
  });

  it("mantiene el formulario abierto si la creación falla", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn().mockResolvedValue(false);
    const onCancel = vi.fn();
    renderForm({ onCreate, onCancel });

    await fillManual(user);
    await user.click(screen.getByRole("button", { name: "Save" }));

    await waitFor(() => expect(onCreate).toHaveBeenCalled());
    expect(onCancel).not.toHaveBeenCalled();
    expect(screen.getByLabelText("Itinerary Name")).toHaveValue("Ruta Norte");
  });

  it("cancelar delega en el callback", async () => {
    const user = userEvent.setup();
    const onCancel = vi.fn();
    renderForm({ onCancel });

    await user.click(screen.getByRole("button", { name: "Cancel" }));

    expect(onCancel).toHaveBeenCalledTimes(1);
  });
});
