import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import ActivityList from "./ActivityList";
import { TIPO_PARADA } from "../../../hooks/guide/useGuideActivities";

const ACTIVITY = {
  paradaID: 1,
  nombre: "Tour nocturno",
  tipoParada: TIPO_PARADA.ACTIVIDAD,
  horaInicio: "09:00:00",
  duracionMinutos: 90,
  tipoActividad: "Visita",
  nivelEsfuerzo: "Bajo",
};

const ATTRACTION = {
  paradaID: 2,
  Nombre: "Museo",
  TipoParada: TIPO_PARADA.ATRACCION,
  HorarioApertura: "10:00:00",
  HorarioCierre: "18:00:00",
};

describe("ActivityList", () => {
  it("shows a loading state", () => {
    render(<ActivityList activities={[]} loading onDelete={vi.fn()} />);

    expect(screen.getByText("Loading stops...")).toBeInTheDocument();
  });

  it("shows an empty state", () => {
    render(<ActivityList activities={[]} onDelete={vi.fn()} />);

    expect(
      screen.getByText("No activities or attractions registered yet.")
    ).toBeInTheDocument();
  });

  it("renders an activity with schedule details", () => {
    render(<ActivityList activities={[ACTIVITY]} onDelete={vi.fn()} />);

    expect(screen.getByRole("heading", { name: /Tour nocturno/ })).toBeInTheDocument();
    expect(screen.getByText("(Activity)")).toBeInTheDocument();
    expect(screen.getByText(/Start: 09:00/)).toBeInTheDocument();
    expect(screen.getByText(/Duration: 90 min/)).toBeInTheDocument();
    expect(screen.getByText(/Type: Visita/)).toBeInTheDocument();
    expect(screen.getByText(/Effort: Bajo/)).toBeInTheDocument();
  });

  it("renders an attraction with its opening hours", () => {
    render(<ActivityList activities={[ATTRACTION]} onDelete={vi.fn()} />);

    expect(screen.getByRole("heading", { name: /Museo/ })).toBeInTheDocument();
    expect(screen.getByText("(Attraction)")).toBeInTheDocument();
    expect(screen.getByText(/Hours: 10:00/)).toBeInTheDocument();
    expect(screen.getByText(/18:00/)).toBeInTheDocument();
  });

  it("uses em dashes for missing schedule data", () => {
    render(
      <ActivityList
        activities={[{ paradaID: 3, nombre: "Sin datos", tipoParada: TIPO_PARADA.ACTIVIDAD }]}
        onDelete={vi.fn()}
      />
    );

    expect(screen.getByText(/Start: —/)).toBeInTheDocument();
    expect(screen.getByText(/Duration: — min/)).toBeInTheDocument();
  });

  it("deletes a stop by id after confirmation", async () => {
    const user = userEvent.setup();
    const onDelete = vi.fn();

    render(<ActivityList activities={[ACTIVITY, ATTRACTION]} onDelete={onDelete} />);
    await user.click(screen.getAllByRole("button", { name: "Delete" })[1]);

    expect(
      await screen.findByRole("heading", { name: "¿Eliminar parada?" })
    ).toBeInTheDocument();
    expect(onDelete).not.toHaveBeenCalled();

    await user.click(screen.getByRole("button", { name: "Sí, eliminar" }));

    expect(onDelete).toHaveBeenCalledWith(2);
  });

  it("cancels deletion from the confirmation modal", async () => {
    const user = userEvent.setup();
    const onDelete = vi.fn();

    render(<ActivityList activities={[ACTIVITY]} onDelete={onDelete} />);
    await user.click(screen.getByRole("button", { name: "Delete" }));
    await screen.findByRole("heading", { name: "¿Eliminar parada?" });

    await user.click(screen.getByRole("button", { name: "Cancelar" }));

    expect(
      screen.queryByRole("heading", { name: "¿Eliminar parada?" })
    ).not.toBeInTheDocument();
    expect(onDelete).not.toHaveBeenCalled();
  });

  it("disables the delete button while deleting", () => {
    render(
      <ActivityList activities={[ACTIVITY]} deletingId={1} onDelete={vi.fn()} />
    );

    expect(screen.getByRole("button", { name: "Deleting..." })).toBeDisabled();
  });
});
