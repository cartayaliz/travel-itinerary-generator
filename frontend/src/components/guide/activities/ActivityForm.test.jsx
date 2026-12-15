import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import ActivityForm from "./ActivityForm";
import { TIPO_PARADA } from "../../../hooks/guide/useGuideActivities";

const CATEGORIES = [
  { categoriaID: 1, nombre: "Cultural" },
  { categoriaID: 2, nombre: "Aventura" },
];

function renderForm(props = {}) {
  return render(
    <ActivityForm
      categories={CATEGORIES}
      onCreate={vi.fn().mockResolvedValue(true)}
      saving={false}
      {...props}
    />
  );
}

function change(element, value) {
  fireEvent.change(element, { target: { value } });
}

async function fillActivity(user) {
  await user.type(screen.getByLabelText("Activity Name"), "Tour nocturno");
  change(screen.getByLabelText("Activity Type"), "Visita");
  change(screen.getByLabelText("Effort Level"), "Bajo");
  change(screen.getByLabelText("Start Time"), "09:00");
  change(screen.getByLabelText("End Time"), "11:30");
  await user.type(screen.getByLabelText("Latitude"), "18.48");
  await user.type(screen.getByLabelText("Longitude"), "-69.93");
  change(screen.getByLabelText("Category"), "1");
}

describe("ActivityForm", () => {
  it("renders the activity variant with categories", () => {
    renderForm();

    expect(
      screen.getByRole("heading", { name: "Create New Activity" })
    ).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "Cultural" })).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "Visita (1)" })).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "High" })).toBeInTheDocument();
  });

  it("renders the attraction variant", () => {
    renderForm({ stopType: TIPO_PARADA.ATRACCION });

    expect(
      screen.getByRole("heading", { name: "Create New Attraction" })
    ).toBeInTheDocument();
    expect(screen.getByLabelText("Opening Time")).toBeInTheDocument();
    expect(screen.getByLabelText("Closing Time")).toBeInTheDocument();
    expect(screen.queryByLabelText("Activity Type")).not.toBeInTheDocument();
  });

  it.each([
    ["loading", { categoriesLoading: true }, "Loading categories..."],
    ["with an error", { categoriesError: "boom" }, "Categories unavailable"],
    ["without categories", { categories: [] }, "Select a category"],
  ])("disables the category selector when %s", (_label, props, placeholder) => {
    renderForm(props);

    expect(screen.getByLabelText("Category")).toBeDisabled();
    expect(screen.getByRole("option", { name: placeholder })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Save Activity" })).toBeDisabled();
  });

  it("shows the categories error", () => {
    renderForm({ categoriesError: "Categories failed" });

    expect(screen.getByText("Categories failed")).toBeInTheDocument();
  });

  it("creates an activity with the built payload and resets the form", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn().mockResolvedValue(true);

    renderForm({ onCreate });
    await fillActivity(user);
    await user.click(screen.getByRole("button", { name: "Save Activity" }));

    await waitFor(() =>
      expect(onCreate).toHaveBeenCalledWith({
        nombre: "Tour nocturno",
        latitud: 18.48,
        longitud: -69.93,
        categoriaId: 1,
        tipoParada: TIPO_PARADA.ACTIVIDAD,
        tipoActividad: "Visita",
        nivelEsfuerzo: "Bajo",
        horaInicio: "09:00",
        duracionMinutos: 150,
      })
    );
    expect(screen.getByLabelText("Activity Name")).toHaveValue("");
  });

  it("keeps the form when creation fails", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn().mockResolvedValue(false);

    renderForm({ onCreate });
    await fillActivity(user);
    await user.click(screen.getByRole("button", { name: "Save Activity" }));

    await waitFor(() => expect(onCreate).toHaveBeenCalled());
    expect(screen.getByLabelText("Activity Name")).toHaveValue("Tour nocturno");
  });

  it("rejects an end time before the start time", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn();

    renderForm({ onCreate });
    await fillActivity(user);
    change(screen.getByLabelText("End Time"), "08:00");
    await user.click(screen.getByRole("button", { name: "Save Activity" }));

    expect(
      await screen.findByText("End time must be later than start time.")
    ).toBeInTheDocument();
    expect(onCreate).not.toHaveBeenCalled();
  });

  it("validates attraction hours", async () => {
    const user = userEvent.setup();
    const onCreate = vi.fn();

    renderForm({ onCreate, stopType: TIPO_PARADA.ATRACCION });
    await user.type(screen.getByLabelText("Attraction Name"), "Museo");
    change(screen.getByLabelText("Opening Time"), "10:00");
    change(screen.getByLabelText("Closing Time"), "10:00");
    await user.type(screen.getByLabelText("Latitude"), "18.48");
    await user.type(screen.getByLabelText("Longitude"), "-69.93");
    change(screen.getByLabelText("Category"), "2");
    await user.click(screen.getByRole("button", { name: "Save Attraction" }));

    expect(
      await screen.findByText("Closing time must be later than opening time.")
    ).toBeInTheDocument();
    expect(onCreate).not.toHaveBeenCalled();
  });

  it("marks the save button as disabled while saving", () => {
    renderForm({ saving: true });

    expect(screen.getByRole("button", { name: "Saving..." })).toBeDisabled();
  });

  it("clears the error when the stop type changes", async () => {
    const user = userEvent.setup();
    const { rerender } = renderForm({ stopType: TIPO_PARADA.ATRACCION });

    await user.type(screen.getByLabelText("Attraction Name"), "Museo");
    change(screen.getByLabelText("Opening Time"), "10:00");
    change(screen.getByLabelText("Closing Time"), "10:00");
    await user.type(screen.getByLabelText("Latitude"), "18.48");
    await user.type(screen.getByLabelText("Longitude"), "-69.93");
    change(screen.getByLabelText("Category"), "2");
    await user.click(screen.getByRole("button", { name: "Save Attraction" }));

    expect(
      await screen.findByText("Closing time must be later than opening time.")
    ).toBeInTheDocument();

    rerender(
      <ActivityForm
        categories={CATEGORIES}
        onCreate={vi.fn()}
        saving={false}
        stopType={TIPO_PARADA.ACTIVIDAD}
      />
    );

    expect(
      screen.queryByText("Closing time must be later than opening time.")
    ).not.toBeInTheDocument();
  });
});
