import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import ManualItineraryForm from "./ManualItineraryForm";

function renderForm(props = {}) {
  const handlers = {
    onCreate: vi.fn().mockResolvedValue(true),
    ...props,
  };

  render(<ManualItineraryForm saving={false} {...handlers} />);

  return handlers;
}

function change(label, value) {
  fireEvent.change(screen.getByLabelText(label), { target: { value } });
}

describe("ManualItineraryForm", () => {
  it("pide el nombre del itinerario", () => {
    renderForm();

    fireEvent.submit(document.querySelector("form"));

    expect(
      screen.getByText("Please enter an itinerary name.")
    ).toBeInTheDocument();
  });

  it("exige una cantidad de actividades mayor que cero", () => {
    renderForm();

    change("Itinerary Name", "Ruta");
    change("Total Activities (CantidadActividades)", "0");
    fireEvent.submit(document.querySelector("form"));

    expect(
      screen.getByText("Activity count must be greater than 0.")
    ).toBeInTheDocument();
  });

  it("rechaza proporciones negativas", () => {
    renderForm();

    change("Itinerary Name", "Ruta");
    change("Visits Proportion (ProporcionVisitas)", "-1");
    fireEvent.submit(document.querySelector("form"));

    expect(
      screen.getByText("Activity type proportions cannot be negative.")
    ).toBeInTheDocument();
  });

  it("limita la cobertura de categorías a 0..100", () => {
    renderForm();

    change("Itinerary Name", "Ruta");
    change("Category Coverage % (CoberturaCategorias)", "150");
    fireEvent.submit(document.querySelector("form"));

    expect(
      screen.getByText("Category coverage must be between 0 and 100.")
    ).toBeInTheDocument();
  });

  it("envía los valores normalizados y limpia el formulario", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn().mockResolvedValue(true);
    renderForm({ onCreate });

    await user.type(screen.getByLabelText("Itinerary Name"), "  Ruta Norte  ");
    change("Total Activities (CantidadActividades)", "4");
    change("Visits Proportion (ProporcionVisitas)", "40");
    change("Excursions Proportion (ProporcionExcursiones)", "30");
    change("Workshops Proportion (ProporcionTalleres)", "30");
    change("Category Coverage % (CoberturaCategorias)", "80");
    await user.click(screen.getByRole("button", { name: "Create Itinerary" }));

    await waitFor(() => expect(onCreate).toHaveBeenCalledTimes(1));
    expect(onCreate).toHaveBeenCalledWith({
      nombre: "Ruta Norte",
      cantidadActividades: 4,
      proporcionVisitas: 40,
      proporcionExcursiones: 30,
      proporcionTalleres: 30,
      coberturaCategorias: 80,
    });
    expect(screen.getByLabelText("Itinerary Name")).toHaveValue("");
  });

  it("deja los parámetros opcionales en null si están vacíos", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn().mockResolvedValue(true);
    renderForm({ onCreate });

    await user.type(screen.getByLabelText("Itinerary Name"), "Ruta");
    await user.click(screen.getByRole("button", { name: "Create Itinerary" }));

    await waitFor(() => expect(onCreate).toHaveBeenCalled());
    expect(onCreate).toHaveBeenCalledWith({
      nombre: "Ruta",
      cantidadActividades: null,
      proporcionVisitas: null,
      proporcionExcursiones: null,
      proporcionTalleres: null,
      coberturaCategorias: null,
    });
  });

  it("conserva los datos si la creación falla", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn().mockResolvedValue(false);
    renderForm({ onCreate });

    await user.type(screen.getByLabelText("Itinerary Name"), "Ruta");
    await user.click(screen.getByRole("button", { name: "Create Itinerary" }));

    await waitFor(() => expect(onCreate).toHaveBeenCalled());
    expect(screen.getByLabelText("Itinerary Name")).toHaveValue("Ruta");
  });

  it("deshabilita el envío mientras se guarda", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn();
    render(<ManualItineraryForm onCreate={onCreate} saving />);

    const button = screen.getByRole("button", { name: "Creating..." });
    expect(button).toBeDisabled();

    await user.click(button);
    expect(onCreate).not.toHaveBeenCalled();
  });
});
